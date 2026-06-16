using FluentValidation;
using Helpdesk.Application.Tickets.Services;
using Helpdesk.Application.Tickets.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITicketService, TicketService>();
        services.AddValidatorsFromAssemblyContaining<CreateTicketRequestValidator>();
        return services;
    }
}
