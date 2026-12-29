using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using MealPlan.Domain.AppDbContextModels;
using MealPlan.Domain.Security;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

internal static class Migration
{
    public static void PasswordTests()
    {
        const string password = "CompatibilityTest!123";
        var salt = RandomNumberGenerator.GetBytes(16);
        var legacyPbkdf = Convert.ToBase64String(salt) + "." + Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32));
        var hashes = new[] { BCrypt.Net.BCrypt.HashPassword(password), legacyPbkdf,
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password))), AccountSecurity.Hash(password) };
        foreach (var hash in hashes)
        {
            if (!AccountSecurity.Verify(password, hash) || AccountSecurity.Verify("wrong", hash)) throw new Exception("Credential compatibility test failed.");
        }
        foreach (var malformed in new[] { "", "$2bad", "invalid.hash", "not-a-hash" })
            if (AccountSecurity.Verify(password, malformed)) throw new Exception("Malformed credential accepted.");
        Console.WriteLine("PASS: BCrypt, legacy PBKDF2, SHA256, Identity, wrong-password and malformed-hash compatibility.");
    }

    // Copy into a new database only. Never truncate, drop, overwrite, or edit a source.
    public static async Task CloneAsync(string sourceConfig, string targetName)
    {
        if (!Regex.IsMatch(targetName, "^MealsCombined(Rehearsal|Import)_[A-Za-z0-9_]+$"))
            throw new ArgumentException("Use a new MealsCombinedRehearsal_<name> or MealsCombinedImport_<name> database.");
        using var config = JsonDocument.Parse(await File.ReadAllTextAsync(sourceConfig));
        var source = new SqlConnectionStringBuilder(config.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection").GetString()!);
        var target = new SqlConnectionStringBuilder(source.ConnectionString) { InitialCatalog = targetName };
        await using var master = new SqlConnection(new SqlConnectionStringBuilder(source.ConnectionString) { InitialCatalog = "master" }.ConnectionString);
        await master.OpenAsync();
        await using (var exists = new SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name=@name", master))
        {
            exists.Parameters.AddWithValue("@name", targetName);
            if (Convert.ToInt32(await exists.ExecuteScalarAsync()) != 0) throw new InvalidOperationException("Target already exists. Choose a new name; no database was modified.");
        }
        await using var sourceDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(source.ConnectionString).Options);
        var roles = await sourceDb.TblUsers.Select(u => u.Role).Distinct().ToListAsync();
        if (roles.Any(r => AccountSecurity.NormalizeRole(r) is not ("ADMIN" or "KITCHEN" or "EMPLOYEE" or "CUSTOMER")))
            throw new InvalidOperationException("Unknown roles require an explicit mapping before import.");
        await using var targetDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(target.ConnectionString).Options);
        await targetDb.Database.EnsureCreatedAsync();
        await using var destination = new SqlConnection(target.ConnectionString);
        await destination.OpenAsync();
        await using var transaction = (SqlTransaction)await destination.BeginTransactionAsync();
        string Quote(string value) => "[" + value.Replace("]", "]]") + "]";
        var tables = new[] { "TblUsers", "TblPreferences", "TblFoods", "TblDailyMenus", "TblDailyMenuItems", "TblFoodAllergens", "TblOrders", "TblUserPreferences", "TblMealFeedbacks", "TblQrCheckinLogs" };
        foreach (var table in tables)
        {
            var entity = sourceDb.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
            var columns = string.Join(",", entity.GetProperties().Select(p => Quote(p.GetColumnName())));
            var identity = entity.GetProperties().Any(p => p.FindAnnotation("SqlServer:ValueGenerationStrategy")?.Value?.ToString() == "IdentityColumn");
            var tableName = Quote(table);
            var sourceTable = Quote(source.InitialCatalog) + ".[dbo]." + tableName;
            var sql = (identity ? $"SET IDENTITY_INSERT {tableName} ON;" : "")
                + $"INSERT INTO {tableName} ({columns}) SELECT {columns} FROM {sourceTable};"
                + (identity ? $"SET IDENTITY_INSERT {tableName} OFF;" : "")
                + $"IF EXISTS (SELECT {columns} FROM {sourceTable} EXCEPT SELECT {columns} FROM {tableName}) OR EXISTS (SELECT {columns} FROM {tableName} EXCEPT SELECT {columns} FROM {sourceTable}) THROW 50001, 'Copy verification failed', 1;";
            await using var command = new SqlCommand(sql, destination, transaction) { CommandTimeout = 120 };
            await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Verified exact copy: {table}");
        }
        await transaction.CommitAsync();
        Console.WriteLine($"Created and verified {targetName}. Source and credentials are unchanged. Keep application writers stopped during a final copy; normalization and traffic switching are separate steps.");
    }
}
