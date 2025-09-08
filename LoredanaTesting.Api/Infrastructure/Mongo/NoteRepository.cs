using LoredanaTesting.Api.Application.Notes.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LoredanaTesting.Api.Infrastructure.Mongo;

public sealed class NoteRepository(IMongoCollection<Note> col) : INoteRepository
{
    public async Task<(IReadOnlyList<Note> Items, int Total)> GetPageAsync(int page, int pageSize, string? search)
    {
        var filter = string.IsNullOrWhiteSpace(search)
            ? Builders<Note>.Filter.Empty
            : Builders<Note>.Filter.Regex(x => x.Title, new BsonRegularExpression(search, "i"));
        var total = (int)await col.CountDocumentsAsync(filter);
        var items = await col.Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
        return (items, total);
    }

    public async Task<Note> InsertAsync(string title, string? content)
    {
        var n = new Note { Title = title, Content = content ?? "" };
        await col.InsertOneAsync(n);
        return n;
    }

    public async Task<Note?> UpdateTitleAsync(string id, string title) =>
        await col.FindOneAndUpdateAsync(
            Builders<Note>.Filter.Eq(x => x.Id, id),
            Builders<Note>.Update.Set(x => x.Title, title),
            new FindOneAndUpdateOptions<Note> { ReturnDocument = ReturnDocument.After });

    public async Task<Note?> UpdateDoneAsync(string id, bool done) =>
        await col.FindOneAndUpdateAsync(
            Builders<Note>.Filter.Eq(x => x.Id, id),
            Builders<Note>.Update.Set(x => x.Done, done),
            new FindOneAndUpdateOptions<Note> { ReturnDocument = ReturnDocument.After });

    public async Task<bool> DeleteAsync(string id)
    {
        var res = await col.DeleteOneAsync(Builders<Note>.Filter.Eq(x => x.Id, id));
        return res.DeletedCount > 0;
    }
}