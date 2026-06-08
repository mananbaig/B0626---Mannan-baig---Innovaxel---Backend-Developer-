using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace B0626_Mannan_Baig_Innovaxel_Backend_Developer.Models;

public partial class EventRegistrationSystemContext : DbContext
{
    public EventRegistrationSystemContext()
    {
    }

    public EventRegistrationSystemContext(DbContextOptions<EventRegistrationSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<Registration> Registrations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EventRegistrationSystem;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Event__3214EC07EBAE5596");

            entity.ToTable("Event");

            entity.HasIndex(e => e.Name, "UQ__Event__737584F6D97E7093").IsUnique();

            entity.Property(e => e.EventDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Registration>(entity =>
        {
            entity.HasKey(e => e.RegId).HasName("PK__Registra__2C6822F823FE30A5");

            entity.ToTable("Registration");

            entity.HasIndex(e => new { e.UserName, e.EventId }, "UQ_User_Event").IsUnique();

            entity.Property(e => e.RegisteredAt).HasColumnType("datetime");
            entity.Property(e => e.UserName)
                .HasMaxLength(10)
                .IsFixedLength();

            entity.HasOne(d => d.Event).WithMany(p => p.Registrations)
                .HasForeignKey(d => d.EventId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Registrat__Event__4E88ABD4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
