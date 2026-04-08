using EFCoreProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace EFCoreProject.Core
{
    internal class AppDbContext:DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<CourseSession> CourseSessions { get; set; }
        public DbSet<CourseStudent> CourseStudents { get; set; }
        public DbSet<CourseSessionAttendance> CourseSessionAttendances { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string conction = "Server=.\\SQLEXPRESS;Database=EFProject;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";
            optionsBuilder.UseSqlServer(conction);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //department

            modelBuilder.Entity<Department>()
          .HasKey(d => d.DepartmentId);

            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            //instructor

            modelBuilder.Entity<Instructor>()
           .HasOne(i => i.Department)
           .WithMany(d => d.Instructors)
           .HasForeignKey(i => i.DepartmentId)
           .OnDelete(DeleteBehavior.Restrict); 

            //Course

            modelBuilder.Entity<Course>()
            .HasOne(c => c.Department)
            .WithMany(d => d.Courses)
            .HasForeignKey(c => c.DepartmentId)
             .OnDelete(DeleteBehavior.Restrict); ;

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                 .OnDelete(DeleteBehavior.Restrict); 

            //courseSession

            modelBuilder.Entity<CourseSession>()
           .HasOne(cs => cs.Course)
           .WithMany(c => c.Sessions)
           .HasForeignKey(cs => cs.CourseId);

            modelBuilder.Entity<CourseSession>()
                .HasOne(cs => cs.Instructor)
                .WithMany(i => i.Sessions)
                .HasForeignKey(cs => cs.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            //cousre Student
            modelBuilder.Entity<CourseStudent>()
             .HasKey(cs => new { cs.CourseId, cs.StudentId });

            modelBuilder.Entity<CourseStudent>()
                .HasOne(cs => cs.Course)
                .WithMany(c => c.CourseStudents)
                .HasForeignKey(cs => cs.CourseId);

            modelBuilder.Entity<CourseStudent>()
                .HasOne(cs => cs.Student)
                .WithMany(s => s.CourseStudents)
                .HasForeignKey(cs => cs.StudentId);

            //CousreSessionAttendance

            modelBuilder.Entity<CourseSessionAttendance>()
          .HasOne(a => a.CourseSession)
          .WithMany(cs => cs.Attendances)
          .HasForeignKey(a => a.CourseSessionId);

            modelBuilder.Entity<CourseSessionAttendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId);

        }
    }
}
