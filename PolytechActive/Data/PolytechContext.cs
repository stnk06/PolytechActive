using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PolytechActive.Models;

namespace PolytechActive.Data;

public partial class PolytechContext : DbContext
{
    public PolytechContext()
    {
    }

    public PolytechContext(DbContextOptions<PolytechContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<EventParticipation> EventParticipations { get; set; }

    public virtual DbSet<EventType> EventTypes { get; set; }

    public virtual DbSet<ParticipationRole> ParticipationRoles { get; set; }

    public virtual DbSet<Specialty> Specialties { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentGroup> StudentGroups { get; set; }

    public virtual DbSet<ViewEvent> ViewEvents { get; set; }

    public virtual DbSet<ViewParticipation> ViewParticipations { get; set; }

    public virtual DbSet<ViewStudent> ViewStudents { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PolytechActiveDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.EventId).HasName("PK__Events__7944C870ADD909D5");

            entity.Property(e => e.EventId).HasColumnName("EventID");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EventDate).HasColumnType("datetime");
            entity.Property(e => e.EventName).HasMaxLength(150);
            entity.Property(e => e.EventTypeId).HasColumnName("EventTypeID");
            entity.Property(e => e.Location).HasMaxLength(100);

            entity.HasOne(d => d.EventType).WithMany(p => p.Events)
                .HasForeignKey(d => d.EventTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Events__EventTyp__300424B4");
        });

        modelBuilder.Entity<EventParticipation>(entity =>
        {
            entity.HasKey(e => e.ParticipationId).HasName("PK__EventPar__4EA27080A7B81842");

            entity.Property(e => e.ParticipationId).HasColumnName("ParticipationID");
            entity.Property(e => e.EventId).HasColumnName("EventID");
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Event).WithMany(p => p.EventParticipations)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("FK__EventPart__Event__33D4B598");

            entity.HasOne(d => d.Role).WithMany(p => p.EventParticipations)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EventPart__RoleI__34C8D9D1");

            entity.HasOne(d => d.Student).WithMany(p => p.EventParticipations)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__EventPart__Stude__32E0915F");
        });

        modelBuilder.Entity<EventType>(entity =>
        {
            entity.HasKey(e => e.EventTypeId).HasName("PK__EventTyp__A9216B1FB566C557");

            entity.Property(e => e.EventTypeId).HasColumnName("EventTypeID");
            entity.Property(e => e.EventTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<ParticipationRole>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Particip__8AFACE3A1378E27B");

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Specialty>(entity =>
        {
            entity.HasKey(e => e.SpecialtyId).HasName("PK__Specialt__D768F648D55F8029");

            entity.Property(e => e.SpecialtyId).HasColumnName("SpecialtyID");
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.SpecialtyName).HasMaxLength(100);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Students__32C52A790FC52081");

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.GroupId).HasColumnName("GroupID");
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MiddleName).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);

            entity.HasOne(d => d.Group).WithMany(p => p.Students)
                .HasForeignKey(d => d.GroupId)
                .HasConstraintName("FK__Students__GroupI__2D27B809");
        });

        modelBuilder.Entity<StudentGroup>(entity =>
        {
            entity.HasKey(e => e.GroupId).HasName("PK__StudentG__149AF30A98E457E5");

            entity.Property(e => e.GroupId).HasColumnName("GroupID");
            entity.Property(e => e.GroupName).HasMaxLength(20);
            entity.Property(e => e.SpecialtyId).HasColumnName("SpecialtyID");

            entity.HasOne(d => d.Specialty).WithMany(p => p.StudentGroups)
                .HasForeignKey(d => d.SpecialtyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentGr__Speci__267ABA7A");
        });

        modelBuilder.Entity<ViewEvent>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_Events");

            entity.Property(e => e.EventId).HasColumnName("EventID");
            entity.Property(e => e.ДатаПроведения)
                .HasColumnType("datetime")
                .HasColumnName("Дата проведения");
            entity.Property(e => e.МестоПроведения)
                .HasMaxLength(100)
                .HasColumnName("Место проведения");
            entity.Property(e => e.НазваниеМероприятия)
                .HasMaxLength(150)
                .HasColumnName("Название мероприятия");
            entity.Property(e => e.Описание).HasMaxLength(500);
            entity.Property(e => e.ТипМероприятия)
                .HasMaxLength(50)
                .HasColumnName("Тип мероприятия");
        });

        modelBuilder.Entity<ViewParticipation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_Participations");

            entity.Property(e => e.ParticipationId).HasColumnName("ParticipationID");
            entity.Property(e => e.Группа).HasMaxLength(20);
            entity.Property(e => e.Дата).HasColumnType("datetime");
            entity.Property(e => e.Мероприятие).HasMaxLength(150);
            entity.Property(e => e.РольРезультат)
                .HasMaxLength(50)
                .HasColumnName("Роль/Результат");
            entity.Property(e => e.Студент).HasMaxLength(53);
        });

        modelBuilder.Entity<ViewStudent>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_Students");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.Группа).HasMaxLength(20);
            entity.Property(e => e.ДатаРождения).HasColumnName("Дата рождения");
            entity.Property(e => e.Имя).HasMaxLength(50);
            entity.Property(e => e.Отчество).HasMaxLength(50);
            entity.Property(e => e.Специальность).HasMaxLength(100);
            entity.Property(e => e.Телефон).HasMaxLength(20);
            entity.Property(e => e.Фамилия).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
