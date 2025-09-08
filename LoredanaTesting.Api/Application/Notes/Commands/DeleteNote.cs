using LoredanaTesting.Api.Infrastructure.Mongo;
using MediatR;

namespace LoredanaTesting.Api.Application.Notes.Commands;

public record DeleteNote(string Id) : IRequest<bool>;

public sealed class DeleteNoteHandler(INoteRepository repo) : IRequestHandler<DeleteNote, bool>
{
    public Task<bool> Handle(DeleteNote request, CancellationToken ct) => repo.DeleteAsync(request.Id);
}