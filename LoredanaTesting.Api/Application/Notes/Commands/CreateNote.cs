using LoredanaTesting.Api.Application.Notes.Models;
using LoredanaTesting.Api.Infrastructure.Mongo;
using MediatR;

namespace LoredanaTesting.Api.Application.Notes.Commands;

public record CreateNote(string Title, string? Content) : IRequest<NoteDto>;

public sealed class CreateNoteHandler(INoteRepository repo) : IRequestHandler<CreateNote, NoteDto>
{
    public async Task<NoteDto> Handle(CreateNote request, CancellationToken ct)
    {
        var n = await repo.InsertAsync(request.Title, request.Content);
        return new NoteDto(n.Id, n.Title, n.CreatedAt, n.Done, n.Content);
    }
}