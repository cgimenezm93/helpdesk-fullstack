using FluentValidation;
using Helpdesk.Application.Tickets.Dtos;

namespace Helpdesk.Application.Tickets.Validation;

public sealed class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequest>
{
    public CreateTicketRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().Length(5, 120);
        RuleFor(x => x.Description).NotEmpty().Length(10, 2000);
        RuleFor(x => x.Priority).IsInEnum();
    }
}

public sealed class UpdateTicketRequestValidator : AbstractValidator<UpdateTicketRequest>
{
    public UpdateTicketRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().Length(5, 120);
        RuleFor(x => x.Description).NotEmpty().Length(10, 2000);
        RuleFor(x => x.Priority).IsInEnum();
    }
}

public sealed class ChangeStatusRequestValidator : AbstractValidator<ChangeStatusRequest>
{
    public ChangeStatusRequestValidator() => RuleFor(x => x.Status).IsInEnum();
}

public sealed class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentRequestValidator() => RuleFor(x => x.Text).NotEmpty().Length(2, 1000);
}
