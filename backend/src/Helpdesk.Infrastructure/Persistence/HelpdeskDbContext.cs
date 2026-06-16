using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Helpdesk.Infrastructure.Persistence;

public sealed class HelpdeskDbContext : DbContext
{
    public HelpdeskDbContext(DbContextOptions<HelpdeskDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(b =>
        {
            b.HasKey(t => t.Id);
            b.Property(t => t.Title).HasMaxLength(120).IsRequired();
            b.Property(t => t.Description).HasMaxLength(2000).IsRequired();
            b.Property(t => t.CreatedBy).HasMaxLength(256).IsRequired();
            b.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);
            b.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

            var comments = b.Metadata.FindNavigation(nameof(Ticket.Comments))!;
            comments.SetPropertyAccessMode(PropertyAccessMode.Field);

            b.HasMany(t => t.Comments)
                .WithOne()
                .HasForeignKey(c => c.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(t => t.Status);
            b.HasIndex(t => t.Priority);
            b.HasIndex(t => t.CreatedAt);
        });

        modelBuilder.Entity<Comment>(b =>
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.Text).HasMaxLength(1000).IsRequired();
            b.Property(c => c.CreatedBy).HasMaxLength(256).IsRequired();
            b.HasIndex(c => c.TicketId);
        });
    }
}
