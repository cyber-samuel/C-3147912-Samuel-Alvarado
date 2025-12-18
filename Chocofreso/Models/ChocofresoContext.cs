using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Chocofreso.Models;

public partial class ChocofresoContext : IdentityDbContext
{
    public ChocofresoContext()
    {
    }

    public ChocofresoContext(DbContextOptions<ChocofresoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Empleado> Empleados { get; set; }
    public virtual DbSet<Cliente> Clientes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Config desde appsettings.json
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // RELACIÓN Cliente → IdentityUser
        // SetNull permite que al eliminar el Cliente, el UserId se ponga en null
        // pero NO elimina el usuario automáticamente (eso se hace manualmente en el controller)
        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        // RELACIÓN Empleado → IdentityUser
        // SetNull permite que al eliminar el Empleado, el UserId se ponga en null
        // pero NO elimina el usuario automáticamente (eso se hace manualmente en el controller)
        modelBuilder.Entity<Empleado>()
            .HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Configuración de Empleado
        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.EmpleadoId);
            entity.HasIndex(e => e.Cedula).IsUnique();
            entity.Property(e => e.Salario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.FechaContratacion)
                .HasDefaultValueSql("(getdate())");
        });

        // Configuración de Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.ClienteId);
            entity.HasIndex(e => e.Cedula).IsUnique();
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}