using Microsoft.EntityFrameworkCore;
using SchoolApp.Models;
using SchoolApp.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Data
{
    public class AppDbContext : DbContext
    {
        private readonly string _connectionString;
        public AppDbContext()
        {
            _connectionString = Environment.GetEnvironmentVariable("SCHOOLAPP_CONNECTION_STRING")
                ?? throw new InvalidOperationException(
                    "Set SCHOOLAPP_CONNECTION_STRING before starting the application.");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClassRoom>().ToTable("ClassRooms");
            modelBuilder.Entity<TeacherAssignment>().ToTable("Teachers");
            modelBuilder.Entity<Grade>().ToTable("Grades");

            // one to many relationships
            modelBuilder.Entity<Student>().HasOne(s => s.ClassRoom)
                .WithMany(c => c.Students)
                .HasForeignKey(c => c.ClassRoomId);
            modelBuilder.Entity<Grade>().HasOne(g => g.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.StudentId);
            modelBuilder.Entity<Grade>().HasOne(g => g.Subject)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.SubjectId);
            modelBuilder.Entity<Grade>().HasOne(g => g.Teacher)
                .WithMany()
                .HasForeignKey(g => g.TeacherId);

            modelBuilder.Entity<ClassSubject>()
                     .HasIndex(cs => new { cs.ClassRoomId, cs.SubjectId }).IsUnique();
            
            modelBuilder.Entity<ResultSheet>().HasIndex(r => new { r.ClassRoomId, r.SubjectId, r.StudentName }).IsUnique();

            // many to many relationships
            modelBuilder.Entity<TeacherAssignment>().HasOne(t => t.Teacher)
                .WithMany().
                 HasForeignKey(t => t.TeacherId);

            modelBuilder.Entity<TeacherAssignment>().HasOne(c => c.ClassRoom)
                .WithMany(c => c.TeacherAssignments)
                .HasForeignKey(c => c.ClassRoomId);
            modelBuilder.Entity<TeacherAssignment>().HasOne(s => s.Subject)
                .WithMany(t => t.TeacherAssignments)
                .HasForeignKey(s => s.SubjectId);
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ClassRoom> ClassRooms { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<TeacherAssignment> TeacherAssignments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<ClassSubject> ClassSubjects { get; set; }
        public DbSet<ResultSheet> ResultSheets { get; set; }

    }
}
