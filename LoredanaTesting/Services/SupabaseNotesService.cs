using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace LoredanaTesting.Services;

public record Note(Guid Id, string Title, DateTime Created_At, bool Done, string Content);

public sealed class Paged<T>
{
    public List<T> Items { get; init; } = new();
    public int Total { get; init; }
}

public class SupabaseNotesService
{
    private readonly HttpClient _http;

    public SupabaseNotesService(HttpClient http, string baseUrl, string apiKey)
    {
        _http = http;
        _http.BaseAddress = new Uri($"{baseUrl.TrimEnd('/')}/rest/v1/");
        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("apikey", apiKey);
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<Paged<Note>> GetNotesPageAsync(int page = 1, int pageSize = 20, string? search = null)
    {
        var from = (page - 1) * pageSize;
        var to   = from + pageSize - 1;

        var url = new StringBuilder("notes?select=*&order=created_at.desc");
        if (!string.IsNullOrWhiteSpace(search))
            url.Append($"&title=ilike.%25{Uri.EscapeDataString(search)}%25");

        var req = new HttpRequestMessage(HttpMethod.Get, url.ToString());
        req.Headers.TryAddWithoutValidation("Range-Unit", "items");
        req.Headers.TryAddWithoutValidation("Range", $"{from}-{to}");
        req.Headers.TryAddWithoutValidation("Prefer", "count=exact");

        var resp = await _http.SendAsync(req);
        var body = await resp.Content.ReadAsStringAsync();

        if ((int)resp.StatusCode == 416) // page beyond last
            return new Paged<Note> { Items = new(), Total = 0 };

        if (!resp.IsSuccessStatusCode)
            throw new Exception($"GET /notes failed: {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}");

        var total = 0;
        if (resp.Headers.TryGetValues("Content-Range", out var vals))
        {
            var cr = vals.FirstOrDefault(); // e.g., "0-19/37"
            var slash = cr?.LastIndexOf('/') ?? -1;
            if (slash >= 0 && int.TryParse(cr![(slash + 1)..], out var t)) total = t;
        }

        var items = JsonSerializer.Deserialize<List<Note>>(body,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

        return new Paged<Note> { Items = items, Total = total };
    }

    public async Task<Note> AddNoteAsync(string title, string content = "")
    {
        var body = JsonSerializer.Serialize(new { title, content });
        var req  = new HttpRequestMessage(HttpMethod.Post, "notes")
        { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        req.Headers.TryAddWithoutValidation("Prefer", "return=representation");

        var resp = await _http.SendAsync(req);
        var txt  = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode) throw new Exception(txt);

        return JsonSerializer.Deserialize<List<Note>>(txt,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!.First();
    }

    public async Task<Note> UpdateTitleAsync(Guid id, string title)
    {
        var body = JsonSerializer.Serialize(new { title });
        var req  = new HttpRequestMessage(HttpMethod.Patch, $"notes?id=eq.{id}")
        { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        req.Headers.TryAddWithoutValidation("Prefer", "return=representation");

        var resp = await _http.SendAsync(req);
        var txt  = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode) throw new Exception(txt);

        return JsonSerializer.Deserialize<List<Note>>(txt,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!.First();
    }

    public async Task<Note> UpdateDoneAsync(Guid id, bool done)
    {
        var body = JsonSerializer.Serialize(new { done });
        var req  = new HttpRequestMessage(HttpMethod.Patch, $"notes?id=eq.{id}")
        { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        req.Headers.TryAddWithoutValidation("Prefer", "return=representation");

        var resp = await _http.SendAsync(req);
        var txt  = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode) throw new Exception(txt);

        return JsonSerializer.Deserialize<List<Note>>(txt,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!.First();
    }

    public async Task DeleteNoteAsync(Guid id)
    {
        var resp = await _http.DeleteAsync($"notes?id=eq.{id}");
        var txt  = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode) throw new Exception(txt);
    }
}
