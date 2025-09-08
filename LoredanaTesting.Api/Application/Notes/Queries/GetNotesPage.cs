using LoredanaTesting.Api.Application.Common;
using LoredanaTesting.Api.Application.Notes.Models;
using LoredanaTesting.Api.Infrastructure.Mongo;
using MediatR;

namespace LoredanaTesting.Api.Application.Notes.Queries;

public record GetNotesPage(int Page, int PageSize, string? Search) : IRequest<PagedResult<NoteDto>>;

public sealed class GetNotesPageHandler(INoteRepository repo) : IRequestHandler<GetNotesPage, PagedResult<NoteDto>>
{
    public async Task<PagedResult<NoteDto>> Handle(GetNotesPage request, CancellationToken ct)
    {
        var (items, total) = await repo.GetPageAsync(request.Page, request.PageSize, request.Search);
        var dtos = items.Select(n => new NoteDto(n.Id, n.Title, n.CreatedAt, n.Done, n.Content)).ToList();
        return new PagedResult<NoteDto> { Items = dtos, Total = total };
    }
}