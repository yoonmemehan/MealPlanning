using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MealPlanning.Web.Services;

public class ApiClientService
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiClientService(HttpClient http, IHttpContextAccessor httpContextAccessor)
    {
        _http = http;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AttachJwtToken()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
        _http.DefaultRequestHeaders.Authorization = !string.IsNullOrEmpty(token)
            ? new AuthenticationHeaderValue("Bearer", token)
            : null;
    }

    public async Task<(bool Success, T? Data, string ErrorMessage)> GetAsync<T>(string endpoint)
    {
        AttachJwtToken();
        var response = await _http.GetAsync(endpoint);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return (false, default, ExtractMessage(body, "ဒေတာဆွဲယူ၍ မရပါ။"));

        var data = JsonSerializer.Deserialize<T>(body, _jsonOptions);
        return (true, data, string.Empty);
    }

    public async Task<(bool Success, TResponse? Data, string Message)> PostAsync<TRequest, TResponse>(
        string endpoint, TRequest payload)
    {
        AttachJwtToken();
        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _http.PostAsync(endpoint, content);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return (false, default, ExtractMessage(body, "လုပ်ဆောင်ချက် မအောင်မြင်ပါ။"));

        var data = JsonSerializer.Deserialize<TResponse>(body, _jsonOptions);
        return (true, data, ExtractMessage(body, "အောင်မြင်ပါသည်။"));
    }

    public async Task<(bool Success, string Message)> PutAsync<TRequest>(string endpoint, TRequest payload)
    {
        AttachJwtToken();
        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _http.PutAsync(endpoint, content);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return (false, ExtractMessage(body, "ပြင်ဆင်ခြင်း မအောင်မြင်ပါ။"));

        return (true, ExtractMessage(body, "သိမ်းဆည်းပြီးပါပြီ။"));
    }

    public async Task<(bool Success, string Message)> DeleteAsync(string endpoint)
    {
        AttachJwtToken();
        var response = await _http.DeleteAsync(endpoint);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return (false, ExtractMessage(body, "Cancel လုပ်ခြင်း မအောင်မြင်ပါ။"));

        return (true, ExtractMessage(body, "Cancel လုပ်ပြီးပါပြီ။"));
    }

    private static string ExtractMessage(string body, string fallback)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("message", out var msg))
                return msg.GetString() ?? fallback;
        }
        catch { }
        return fallback;
    }
}