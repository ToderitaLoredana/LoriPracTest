using System.Net.Http.Json;

namespace LoredanaTesting.Services;

public record NoteDto(string Id, string Title, DateTime CreatedAt, bool Done, string Content);
public record PagedResult<T>(IReadOnlyList<T> Items, int Total);

public sealed class ApiNotesService(HttpClient http)
{
    public async Task<PagedResult<NoteDto>> GetPageAsync(int page, int pageSize, string? search)
    {
        var s = string.IsNullOrWhiteSpace(search) ? "" : Uri.EscapeDataString(search);
        var url = $"api/notes?page={page}&pageSize={pageSize}&search={s}";
        return await http.GetFromJsonAsync<PagedResult<NoteDto>>(url)
               ?? new PagedResult<NoteDto>(Array.Empty<NoteDto>(), 0);
    }

    public async Task<NoteDto> CreateAsync(string title, string? content = null)
    {
        var res = await http.PostAsJsonAsync("api/notes", new { title, content });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<NoteDto>())!;
    }

    public async Task<NoteDto?> UpdateTitleAsync(string id, string title)
    {
        var req = new HttpRequestMessage(HttpMethod.Patch, $"api/notes/{id}/title")
            { Content = JsonContent.Create(new { title }) };
        var res = await http.SendAsync(req);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<NoteDto>();
    }

    public async Task<NoteDto?> ToggleDoneAsync(string id, bool done)
    {
        var req = new HttpRequestMessage(HttpMethod.Patch, $"api/notes/{id}/done")
            { Content = JsonContent.Create(new { done }) };
        var res = await http.SendAsync(req);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<NoteDto>();
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var res = await http.DeleteAsync($"api/notes/{id}");
        return res.IsSuccessStatusCode;
    }
}