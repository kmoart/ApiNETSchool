using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ApiNETSchool.Models;

public partial class ApiSchoolDbContext : DbContext
{
    public ApiSchoolDbContext(DbContextOptions<ApiSchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Estudiante> Estudiantes { get; set; }

    public virtual DbSet<Notum> Nota { get; set; }

    public virtual DbSet<Profesor> Profesors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Estudian__3214EC07CF0306B1");

            entity.ToTable("Estudiante");

            entity.Property(e => e.AltImg)
                .HasMaxLength(500)
                .HasColumnName("alt_img");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Notum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Nota__3214EC07E6C279A9");

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Valor).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.IdEstudianteNavigation).WithMany(p => p.Nota)
                .HasForeignKey(d => d.IdEstudiante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Nota_Estudiante");

            entity.HasOne(d => d.IdProfesorNavigation).WithMany(p => p.Nota)
                .HasForeignKey(d => d.IdProfesor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Nota_Profesor");
        });

        modelBuilder.Entity<Profesor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Profesor__3214EC0744E7785D");

            entity.ToTable("Profesor");

            entity.Property(e => e.AltImg)
                .HasMaxLength(500)
                .HasColumnName("alt_img");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
