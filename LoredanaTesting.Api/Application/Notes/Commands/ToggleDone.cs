using LoredanaTesting.Api.Application.Notes.Models;
using LoredanaTesting.Api.Infrastructure.Mongo;
using MediatR;

namespace LoredanaTesting.Api.Application.Notes.Commands;

public record ToggleDone(string Id, bool Done) : IRequest<NoteDto?>;

public sealed class ToggleDoneHandler(INoteRepository repo) : IRequestHandler<ToggleDone, NoteDto?>
{
    public async Task<NoteDto?> Handle(ToggleDone request, CancellationToken ct)
    {
        var n = await repo.UpdateDoneAsync(request.Id, request.Done);
        return n is null ? null : new NoteDto(n.Id, n.Title, n.CreatedAt, n.Done, n.Content);
    }
}