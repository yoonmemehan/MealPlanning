using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SmartCateenManagement.Web.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ApiClient(HttpClient http, IHttpContextAccessor httpContextAccessor)
    {
        _http = http;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AttachToken()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(token)
            ? null
            : new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<T?> GetAsync<T>(string url)
    {
        AttachToken();
        var response = await _http.GetAsync(url);
        return await ReadResponseAsync<T>(response);
    }

    public async Task<T?> PostAsync<T>(string url, object body)
    {
        AttachToken();
        var response = await _http.PostAsJsonAsync(url, body);
        return await ReadResponseAsync<T>(response);
    }

    public async Task<T?> PutAsync<T>(string url, object body)
    {
        AttachToken();
        var response = await _http.PutAsJsonAsync(url, body);
        return await ReadResponseAsync<T>(response);
    }

    public async Task<T?> PatchAsync<T>(string url, object body)
    {
        AttachToken();
        var response = await _http.PatchAsJsonAsync(url, body);
        return await ReadResponseAsync<T>(response);
    }

    public async Task<byte[]> GetBytesAsync(string url)
    {
        AttachToken();
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync();
    }

    private static async Task<T?> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(content))
            return default;

        try { return JsonSerializer.Deserialize<T>(content, JsonOptions); }
        catch (JsonException) { return default; }
    }
}
