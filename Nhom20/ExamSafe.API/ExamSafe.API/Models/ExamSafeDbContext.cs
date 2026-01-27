using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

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
    public virtual DbSet<Teacher> Teachers { get; set; }
    public virtual DbSet<StudentAnswer> StudentAnswers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PRIMARY");
            entity.ToTable("exams");
            entity.HasIndex(e => e.ExamCode, "ExamCode").IsUnique();
            entity.HasIndex(e => e.TeacherId, "FK_Exam_Teacher");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnType("datetime");
            entity.Property(e => e.ExamCode).HasMaxLength(6).IsFixedLength();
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
            entity.Property(e => e.Mssv).HasMaxLength(50).HasColumnName("MSSV");
            entity.Property(e => e.Status).HasDefaultValueSql("'DOING'");
            entity.Property(e => e.TotalScore).HasPrecision(5, 2).HasDefaultValueSql("'0.00'");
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
            entity.HasOne(d => d.Exam).WithMany(p => p.Questions)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("FK_Question_Exam");
        });

        // --- CẤU HÌNH QUAN TRỌNG CHO STUDENT ANSWER ---
        modelBuilder.Entity<StudentAnswer>(entity =>
        {
            entity.HasKey(e => e.AnswerId).HasName("PRIMARY");
            entity.ToTable("studentanswers");

            entity.HasIndex(e => e.AttemptId, "FK_Answer_Attempt");
            entity.HasIndex(e => e.QuestionId, "FK_Answer_Question");

            entity.Property(e => e.SelectedOption).HasColumnType("enum('A','B','C','D')");

            // Quan trọng: .WithMany() để trống nghĩa là bên Attempt và Question KHÔNG ĐƯỢC có List<StudentAnswer>
            entity.HasOne(d => d.Attempt).WithMany()
                .HasForeignKey(d => d.AttemptId)
                .HasConstraintName("FK_Answer_Attempt");

            entity.HasOne(d => d.Question).WithMany()
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK_Answer_Question");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PRIMARY");
            entity.ToTable("teachers");
            entity.HasIndex(e => e.Email, "Email").IsUnique();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}