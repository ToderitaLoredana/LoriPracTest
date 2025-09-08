using LoredanaTesting.Api.Application.Notes.Models;
using LoredanaTesting.Api.Infrastructure.Mongo;
using MediatR;

namespace LoredanaTesting.Api.Application.Notes.Commands;

public record UpdateTitle(string Id, string Title) : IRequest<NoteDto?>;

public sealed class UpdateTitleHandler(INoteRepository repo) : IRequestHandler<UpdateTitle, NoteDto?>
{
    public async Task<NoteDto?> Handle(UpdateTitle request, CancellationToken ct)
    {
        var n = await repo.UpdateTitleAsync(request.Id, request.Title);
        return n is null ? null : new NoteDto(n.Id, n.Title, n.CreatedAt, n.Done, n.Content);
    }
}