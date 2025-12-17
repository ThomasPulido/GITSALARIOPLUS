using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SalarioPlus.Models;

public partial class BdSalarioplusContext : DbContext
{
    public BdSalarioplusContext(DbContextOptions<BdSalarioplusContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EmpresaResetToken> EmpresaResetTokens { get; set; } = null!;

    public virtual DbSet<Desprendible> Desprendibles { get; set; }
    public virtual DbSet<DetalleDesprendible> DetalleDesprendibles { get; set; }
    public virtual DbSet<Empleado> Empleados { get; set; }
    public virtual DbSet<EmpleadoHaber> EmpleadoHabers { get; set; }
    public virtual DbSet<Empresa> Empresas { get; set; }
    public virtual DbSet<Haber> Habers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmpresaResetToken>(entity =>
        {
            entity.ToTable("EmpresaResetTokens");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.TokenHash)
                .IsRequired()
                .HasMaxLength(128);

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime");
            entity.Property(e => e.UsedAt).HasColumnType("datetime");

            entity.HasIndex(e => e.TokenHash).IsUnique();

            entity.HasOne(e => e.IdEmpresaNavigation)
                .WithMany() // no necesitas colección en Empresa
                .HasForeignKey(e => e.IdEmpresa)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.Idempleado);
            entity.ToTable("Empleado");

            entity.HasIndex(e => e.Documento).IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Documento).HasMaxLength(20);
            entity.Property(e => e.Contrasena).HasMaxLength(255);
            entity.Property(e => e.TipoContrato).HasMaxLength(50);

            entity.Property(e => e.Correo).HasMaxLength(200);

            // ✅ CAMPOS DE RECUPERACIÓN (YA EXISTEN EN TU BD)
            entity.Property(e => e.ResetToken).HasMaxLength(128);
            entity.Property(e => e.ResetTokenExpira).HasColumnType("datetime");
            entity.Property(e => e.ResetTokenUsado);

            entity.HasOne(e => e.IdempresaNavigation)
                .WithMany(p => p.Empleados)
                .HasForeignKey(e => e.Idempresa);
        });

        modelBuilder.Entity<Desprendible>(entity =>
        {
            entity.HasKey(e => e.Iddesprendible).HasName("PK__Desprend__14F9B7CE46922D24");

            entity.ToTable("Desprendible");

            entity.Property(e => e.Iddesprendible).HasColumnName("IDDesprendible");
            entity.Property(e => e.Idempleado).HasColumnName("IDEmpleado");
            entity.Property(e => e.Periodo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SalarioBase).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.SalarioTotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.FechaEnvio)
    .HasColumnType("datetime")
    .HasDefaultValueSql("GETDATE()");


            entity.HasOne(d => d.IdempleadoNavigation).WithMany(p => p.Desprendibles)
                .HasForeignKey(d => d.Idempleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Desprendi__IDEmp__5629CD9C");
        });

        modelBuilder.Entity<DetalleDesprendible>(entity =>
        {
            entity.HasKey(e => e.Iddetalle).HasName("PK__DetalleD__32EB9E47CF3C1F46");

            entity.ToTable("DetalleDesprendible");

            entity.Property(e => e.Iddetalle).HasColumnName("IDDetalle");
            entity.Property(e => e.Iddesprendible).HasColumnName("IDDesprendible");
            entity.Property(e => e.Idhaber).HasColumnName("IDHaber");
            entity.Property(e => e.Monto).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.IddesprendibleNavigation).WithMany(p => p.DetalleDesprendibles)
                .HasForeignKey(d => d.Iddesprendible)
                .HasConstraintName("FK__DetalleDe__IDDes__59063A47");

            entity.HasOne(d => d.IdhaberNavigation).WithMany(p => p.DetalleDesprendibles)
                .HasForeignKey(d => d.Idhaber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleDe__IDHab__59FA5E80");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {

            entity.HasKey(e => e.Idempleado).HasName("PK__Empleado__50621DCD499D130F");

            entity.ToTable("Empleado");

            entity.HasIndex(e => e.Documento, "UQ__Empleado__AF73706DD5BB3078").IsUnique();

            entity.Property(e => e.Idempleado).HasColumnName("IDEmpleado");
            entity.Property(e => e.Contrasena).HasMaxLength(255);
            entity.Property(e => e.Documento)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Idempresa).HasColumnName("IDEmpresa");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.TipoContrato)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdempresaNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.Idempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Empleado__IDEmpr__4D94879B");
        });

        modelBuilder.Entity<EmpleadoHaber>(entity =>
        {
            entity.HasKey(e => e.IdempleadoHaber).HasName("PK__Empleado__9CD234056F54F6F1");

            entity.ToTable("EmpleadoHaber");

            entity.Property(e => e.IdempleadoHaber).HasColumnName("IDEmpleadoHaber");
            entity.Property(e => e.Idempleado).HasColumnName("IDEmpleado");
            entity.Property(e => e.Idhaber).HasColumnName("IDHaber");
            entity.Property(e => e.MontoHaber).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.IdempleadoNavigation).WithMany(p => p.EmpleadoHabers)
                .HasForeignKey(d => d.Idempleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmpleadoH__IDEmp__52593CB8");

            entity.HasOne(d => d.IdhaberNavigation).WithMany(p => p.EmpleadoHabers)
                .HasForeignKey(d => d.Idhaber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EmpleadoH__IDHab__534D60F1");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.Idempresa).HasName("PK__Empresa__ED09F0D5CC5F4ADB");

            entity.ToTable("Empresa");

            entity.HasIndex(e => e.Nit, "UQ__Empresa__C7DEC3C28D281990").IsUnique();

            entity.Property(e => e.Idempresa).HasColumnName("IDEmpresa");
            entity.Property(e => e.ContrasenaEmpresa)
                  .HasColumnType("varbinary(32)"); 

            entity.Property(e => e.Nit)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NIT");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Haber>(entity =>
        {
            entity.Property(e => e.TipoConcepto).HasConversion<int>();
            entity.HasKey(e => e.Idhaber).HasName("PK__Haber__DF53CC21BA7239F2");

            entity.ToTable("Haber");

            entity.Property(e => e.Idhaber).HasColumnName("IDHaber");
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
