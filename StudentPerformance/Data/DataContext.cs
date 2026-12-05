using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentPerformance.Infrastructure;
using StudentPerformance.Models;

namespace StudentPerformance.Data;

public sealed class DataContext : DbContext
{
    private readonly ILoggerFactory? loggerFactory;

    public DataContext()
    {
    }

    public DataContext(ILoggerFactory loggerFactory)
    {
        this.loggerFactory = loggerFactory;
    }

    public DbSet<Deanery> Deaneries => Set<Deanery>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<StudyStream> StudyStreams => Set<StudyStream>();

    public DbSet<StudentGroup> StudentGroups => Set<StudentGroup>();

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Subject> Subjects => Set<Subject>();

    public DbSet<Teacher> Teachers => Set<Teacher>();

    public DbSet<TeachingAssignment> TeachingAssignments => Set<TeachingAssignment>();

    public DbSet<Grade> Grades => Set<Grade>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(AppConfiguration.ConnectionString);

        if (loggerFactory is not null)
        {
            optionsBuilder.UseLoggerFactory(loggerFactory);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>()
            .HasOne(department => department.Deanery)
            .WithMany()
            .HasForeignKey(department => department.DeaneryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudyStream>()
            .HasOne(stream => stream.Department)
            .WithMany()
            .HasForeignKey(stream => stream.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentGroup>()
            .HasOne(group => group.StudyStream)
            .WithMany()
            .HasForeignKey(group => group.StudyStreamId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Student>()
            .HasOne(student => student.Group)
            .WithMany()
            .HasForeignKey(student => student.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TeachingAssignment>(entity =>
        {
            entity.HasKey(assignment => new { assignment.TeacherId, assignment.DepartmentId, assignment.SubjectId });

            entity.HasOne(assignment => assignment.Teacher)
                .WithMany(teacher => teacher.TeachingAssignments)
                .HasForeignKey(assignment => assignment.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(assignment => assignment.Department)
                .WithMany(department => department.TeachingAssignments)
                .HasForeignKey(assignment => assignment.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(assignment => assignment.Subject)
                .WithMany(subject => subject.TeachingAssignments)
                .HasForeignKey(assignment => assignment.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasOne(grade => grade.Student)
                .WithMany()
                .HasForeignKey(grade => grade.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(grade => grade.Teacher)
                .WithMany()
                .HasForeignKey(grade => grade.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(grade => grade.Department)
                .WithMany()
                .HasForeignKey(grade => grade.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(grade => grade.Subject)
                .WithMany()
                .HasForeignKey(grade => grade.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(grade => new { grade.StudentId, grade.SubjectId, grade.Semester })
                .IsUnique();
        });
    }
}
