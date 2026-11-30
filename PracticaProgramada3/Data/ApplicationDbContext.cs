using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<TipoServicio> TiposServicio => Set<TipoServicio>();
    public DbSet<Orden> Ordenes => Set<Orden>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // identity primero
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes");
            entity.Property(c => c.Cedula).HasMaxLength(10);
            entity.Property(c => c.Telefono).HasMaxLength(8);
            entity.HasIndex(c => c.Cedula).IsUnique();
        });

        // datos iniciales, no tiene crud
        modelBuilder.Entity<TipoServicio>(entity =>
        {
            entity.ToTable("TiposServicio");
            entity.HasData(
                new TipoServicio { Id = 1, Nombre = "Diagnóstico" },
                new TipoServicio { Id = 2, Nombre = "Reparación de hardware" },
                new TipoServicio { Id = 3, Nombre = "Reparación de software" },
                new TipoServicio { Id = 4, Nombre = "Mantenimiento preventivo" },
                new TipoServicio { Id = 5, Nombre = "Cambio de pantalla" });
        });

        modelBuilder.Entity<Orden>(entity =>
        {
            entity.ToTable("Ordenes", t =>
            {
                t.HasCheckConstraint("CK_Ordenes_CostoEstimado", "[CostoEstimado] > 0");
                t.HasCheckConstraint("CK_Ordenes_Estado", "[Estado] IN (1, 2, 3, 4)");
            });

            entity.Property(o => o.CostoEstimado).HasPrecision(18, 2);
            entity.HasIndex(o => o.Estado);

            // no se puede borrar un cliente con ordenes
            entity.HasOne(o => o.Cliente)
                  .WithMany(c => c.Ordenes)
                  .HasForeignKey(o => o.ClienteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.TipoServicio)
                  .WithMany(t => t.Ordenes)
                  .HasForeignKey(o => o.TipoServicioId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
