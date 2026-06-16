using Helpdesk.Application.Abstractions;
using Helpdesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var provider = config["Database:Provider"] ?? "InMemory";

        services.AddDbContext<HelpdeskDbContext>(opt =>
        {
            if (string.Equals(provider, "SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                var cs = config.GetConnectionString("Default")
                    ?? throw new InvalidOperationException("ConnectionStrings:Default no esta configurada.");
                opt.UseSqlServer(cs, sql => sql.MigrationsAssembly(typeof(HelpdeskDbContext).Assembly.FullName));
            }
            else
            {
                opt.UseInMemoryDatabase("helpdesk");
            }
        });

        services.AddScoped<ITicketRepository, TicketRepository>();
        return services;
    }
}
