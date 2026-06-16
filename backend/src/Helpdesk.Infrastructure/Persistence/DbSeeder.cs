using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Infrastructure.Persistence;

public static class DbSeeder
{
    public static void Seed(HelpdeskDbContext db)
    {
        if (db.Tickets.Any()) return;

        var t1 = new Ticket("No carga el dashboard de reportes",
            "Al ingresar a Reportes la pantalla queda en blanco tras el spinner.", TicketPriority.High, "carlos.gimenez@empresa.cl");
        t1.AddComment("Reproducido en Chrome y Edge.", "carlos.gimenez@empresa.cl");
        t1.ChangeStatus(TicketStatus.InProgress);

        var t2 = new Ticket("Error 500 al exportar a Excel",
            "El endpoint /export devuelve 500 cuando hay mas de 1000 filas.", TicketPriority.Critical, "luis@empresa.cl");

        var t3 = new Ticket("Mejorar mensaje de validacion en login",
            "El mensaje generico no indica si es usuario o contrasena.", TicketPriority.Low, "carlos.gimenez@empresa.cl");

        db.Tickets.AddRange(t1, t2, t3);
        db.SaveChanges();
    }
}
