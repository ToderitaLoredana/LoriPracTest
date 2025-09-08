using FluentValidation;

namespace LoredanaTesting.Api.Application.Notes.Commands;

public sealed class CreateNoteValidator : AbstractValidator<CreateNote>
{
    public CreateNoteValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
    }
}