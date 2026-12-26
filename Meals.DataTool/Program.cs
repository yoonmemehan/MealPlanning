using System.Text.Json;
using MealPlan.Domain.AppDbContextModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

if (args.Length > 0 && args[0] == "self-test") { Migration.PasswordTests(); return; }
if (args.Length == 3 && args[0] == "clone") { await Migration.CloneAsync(args[1], args[2]); return; }
if (args.Length == 3 && args[0] == "schema")
{
    using var settings = JsonDocument.Parse(await File.ReadAllTextAsync(args[1]));
    var connectionString = settings.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection").GetString()!;
    await using var context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connectionString).Options);
    await File.WriteAllTextAsync(args[2], "-- Current combined EF schema. Run only in a new, empty database.\n-- Generated from MealPlan.Domain; does not contain account or business data.\nSET QUOTED_IDENTIFIER ON;\nSET ANSI_NULLS ON;\nSET ANSI_PADDING ON;\nSET ANSI_WARNINGS ON;\nSET CONCAT_NULL_YIELDS_NULL ON;\nSET ARITHABORT ON;\nSET NUMERIC_ROUNDABORT OFF;\nGO\n" + context.Database.GenerateCreateScript());
    Console.WriteLine("Saved the current database schema without changing any database.");
    return;
}
if (args.Length < 2) throw new ArgumentException("Usage: inventory <appsettings.json> [...] | init-demo <appsettings.json>");
if (args[0] is not ("inventory" or "init-demo")) throw new ArgumentException("Unknown command.");
foreach (var configPath in args.Skip(1))
{
    var configuration = JsonDocument.Parse(await File.ReadAllTextAsync(configPath));
    var connectionString = configuration.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection").GetString()!;
    var connection = new SqlConnectionStringBuilder(connectionString) { ConnectTimeout = 5 };
    Console.WriteLine($"Source: {Path.GetDirectoryName(configPath)}; server: {connection.DataSource}; database: {connection.InitialCatalog}");
    try
    {
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection.ConnectionString).Options);
        if (args[0] == "init-demo")
        {
            if (connection.InitialCatalog != "MealsCombinedDevelopment") throw new InvalidOperationException("Demo initialization is restricted to MealsCombinedDevelopment.");
            await db.Database.EnsureCreatedAsync();
            if (!await db.TblUsers.AnyAsync())
            {
                var codes = new[] { ("ALLERGY", "PEANUT"), ("ALLERGY", "SEAFOOD"), ("ALLERGY", "EGG"), ("ALLERGY", "MILK"),
                    ("ALLERGY", "SOY"), ("DIETARY", "NO_BEEF"), ("DIETARY", "NO_PORK"), ("DIETARY", "VEGETARIAN"),
                    ("DIETARY", "HALAL"), ("WELLNESS", "LOW_SUGAR"), ("WELLNESS", "LOW_SALT"), ("WELLNESS", "LOW_OIL") };
                foreach (var (type, code) in codes)
                    if (!await db.TblPreferences.AnyAsync(p => p.Code == code)) db.TblPreferences.Add(new TblPreference { Type = type, Code = code, Name = code.Replace('_', ' '), Priority = (byte)(type == "ALLERGY" ? 1 : 2) });
                await db.SaveChangesAsync();
                await new MealPlanning.Domain.Services.AuthService(db).SeedDemoDataAsync();
                Console.WriteLine("Created isolated development database and demo data. Existing databases were not modified.");
            }
        }
        var counts = new Dictionary<string, int>();
        foreach (var entity in db.Model.GetEntityTypes())
        {
            await using var command = db.Database.GetDbConnection().CreateCommand();
            if (command.Connection!.State != System.Data.ConnectionState.Open) await command.Connection.OpenAsync();
            var table = entity.GetTableName()!.Replace("]", "]]");
            command.CommandText = $"SELECT COUNT(*) FROM [{table}]";
            counts[table] = Convert.ToInt32(await command.ExecuteScalarAsync());
        }
        var users = await db.TblUsers.AsNoTracking().Select(u => new { u.Role, u.PasswordHash }).ToListAsync();
        Console.WriteLine(JsonSerializer.Serialize(new {
            counts,
            roles = users.GroupBy(u => u.Role).ToDictionary(g => g.Key, g => g.Count()),
            passwordFormats = users.GroupBy(u => u.PasswordHash.StartsWith("$2") ? "BCrypt" : u.PasswordHash.Contains('.') ? "LegacyPBKDF2" : u.PasswordHash.Length == 64 ? "SHA256" : "IdentityOrUnknown").ToDictionary(g => g.Key, g => g.Count()),
            orderStates = await db.TblOrders.GroupBy(o => o.OrderStatus).Select(g => new { state = g.Key, count = g.Count() }).ToListAsync()
        }, new JsonSerializerOptions { WriteIndented = true }));
    }
    catch (Exception ex) { Console.WriteLine($"Inventory unavailable ({ex.GetType().Name}, SQL error {(ex is SqlException sql ? sql.Number : 0)}). No data changed."); Environment.ExitCode = 1; }
}
