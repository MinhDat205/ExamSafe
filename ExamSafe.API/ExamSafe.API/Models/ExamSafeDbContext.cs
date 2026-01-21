using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace ExamSafe.API.Models;

public partial class ExamSafeDbContext : DbContext
{
    public ExamSafeDbContext()
    {
    }

    public ExamSafeDbContext(DbContextOptions<ExamSafeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<Examattempt> Examattempts { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Studentanswer> Studentanswers { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=ExamSafeDB;user=root;password=12345", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.44-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PRIMARY");

            entity.ToTable("exams");

            entity.HasIndex(e => e.ExamCode, "ExamCode").IsUnique();

            entity.HasIndex(e => e.TeacherId, "FK_Exam_Teacher");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.ExamCode)
                .HasMaxLength(6)
                .IsFixedLength();
            entity.Property(e => e.ExamPassword).HasMaxLength(50);
            entity.Property(e => e.IsScoreVisible).HasDefaultValueSql("'0'");
            entity.Property(e => e.IsTabTrackingEnabled).HasDefaultValueSql("'0'");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.Teacher).WithMany(p => p.Exams)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK_Exam_Teacher");
        });

        modelBuilder.Entity<Examattempt>(entity =>
        {
            entity.HasKey(e => e.AttemptId).HasName("PRIMARY");

            entity.ToTable("examattempts");

            entity.HasIndex(e => e.ExamId, "FK_Attempt_Exam");

            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Mssv)
                .HasMaxLength(50)
                .HasColumnName("MSSV");
            entity.Property(e => e.StartedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'DOING'")
                .HasColumnType("enum('DOING','SUBMITTED','AUTO_SUBMITTED')");
            entity.Property(e => e.SubmittedAt).HasColumnType("datetime");
            entity.Property(e => e.TotalScore)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.ViolationCount).HasDefaultValueSql("'0'");

            entity.HasOne(d => d.Exam).WithMany(p => p.Examattempts)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("FK_Attempt_Exam");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PRIMARY");

            entity.ToTable("questions");

            entity.HasIndex(e => e.ExamId, "FK_Question_Exam");

            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.CorrectOption).HasColumnType("enum('A','B','C','D')");
            entity.Property(e => e.OptionA).HasColumnType("text");
            entity.Property(e => e.OptionB).HasColumnType("text");
            entity.Property(e => e.OptionC).HasColumnType("text");
            entity.Property(e => e.OptionD).HasColumnType("text");

            entity.HasOne(d => d.Exam).WithMany(p => p.Questions)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("FK_Question_Exam");
        });

        modelBuilder.Entity<Studentanswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("PRIMARY");

            entity.ToTable("studentanswers");

            entity.HasIndex(e => e.QuestionId, "FK_Answer_Question");

            entity.HasIndex(e => new { e.AttemptId, e.QuestionId }, "UQ_Attempt_Question").IsUnique();

            entity.Property(e => e.SelectedOption).HasColumnType("enum('A','B','C','D')");

            entity.HasOne(d => d.Attempt).WithMany(p => p.Studentanswers)
                .HasForeignKey(d => d.AttemptId)
                .HasConstraintName("FK_Answer_Attempt");

            entity.HasOne(d => d.Question).WithMany(p => p.Studentanswers)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK_Answer_Question");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PRIMARY");

            entity.ToTable("teachers");

            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
