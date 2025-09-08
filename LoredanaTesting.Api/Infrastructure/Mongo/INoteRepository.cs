using LoredanaTesting.Api.Application.Notes.Models;

namespace LoredanaTesting.Api.Infrastructure.Mongo;

public interface INoteRepository
{
    Task<(IReadOnlyList<Note> Items, int Total)> GetPageAsync(int page, int pageSize, string? search);
    Task<Note> InsertAsync(string title, string? content);
    Task<Note?> UpdateTitleAsync(string id, string title);
    Task<Note?> UpdateDoneAsync(string id, bool done);
    Task<bool> DeleteAsync(string id);
}