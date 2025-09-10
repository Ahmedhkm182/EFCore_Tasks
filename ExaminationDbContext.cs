using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ExaminationSystem
{
    public class ExaminationDbContext : DbContext
    {
        public ExaminationDbContext(DbContextOptions<ExaminationDbContext> options) : base(options) { }
        public ExaminationDbContext() { }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<MultipleChoiceQuestion> MultipleChoiceQuestions { get; set; }
        public DbSet<TrueFalseQuestion> TrueFalseQuestions { get; set; }
        public DbSet<EssayQuestion> EssayQuestions { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<InstructorCourse> InstructorCourses { get; set; }
        public DbSet<ExamAttempt> ExamAttempts { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=EXDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            // Composite Primary Keys
           
            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<InstructorCourse>()
                .HasKey(ic => new { ic.InstructorId, ic.CourseId });

           
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.StudentNumber)
                .IsUnique();

            modelBuilder.Entity<Instructor>()
                .HasIndex(i => i.Email)
                .IsUnique();



            // Course → Exam (منع حذف الكورس لو فيه امتحانات)
            modelBuilder.Entity<Course>()
                .HasMany(c => c.Exams)
                .WithOne(e => e.Course)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Exam → Question (حذف الأسئلة لو اتحذف الامتحان)
            modelBuilder.Entity<Exam>()
                .HasMany(e => e.Questions)
                .WithOne(q => q.Exam)
                .HasForeignKey(q => q.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            // ExamAttempt → StudentAnswer (حذف الإجابات مع محاولة الامتحان)
            modelBuilder.Entity<ExamAttempt>()
                .HasMany(ea => ea.StudentAnswers)
                .WithOne(sa => sa.ExamAttempt)
                .HasForeignKey(sa => sa.ExamAttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student → ExamAttempt (حذف محاولات الامتحان لو اتحذف الطالب)
            modelBuilder.Entity<Student>()
                .HasMany(s => s.ExamAttempts)
                .WithOne(ea => ea.Student)
                .HasForeignKey(ea => ea.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // StudentAnswer → Question (منع الـ Cascade عشان نكسر multiple cascade paths)
            modelBuilder.Entity<StudentAnswer>()
                .HasOne(sa => sa.Question)
                .WithMany(q => q.StudentAnswers)
                .HasForeignKey(sa => sa.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);



            modelBuilder.Entity<Exam>()
                .HasCheckConstraint("CK_Exam_EndDate", "[EndDate] > [StartDate]");

            modelBuilder.Entity<Question>()
                .HasCheckConstraint("CK_Question_Marks", "[Marks] > 0");

            modelBuilder.Entity<Course>()
                .HasCheckConstraint("CK_Course_MaximumDegree", "[MaximumDegree] > 0");

           
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email);

            modelBuilder.Entity<Exam>()
                .HasIndex(e => e.StartDate);

            modelBuilder.Entity<ExamAttempt>()
                .HasIndex(ea => ea.StartTime);

        }



    }
}
