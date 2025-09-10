using System;

namespace EF_ExaminationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var _context =new ExaminationDbContext();

            var math = new Course { Title = "Mathematics", Description = "Math basics", MaximumDegree = 100, CreatedDate = DateTime.Now, IsActive = true };
            var cs = new Course { Title = "Computer Science", Description = "Programming and algorithms", MaximumDegree = 100, CreatedDate = DateTime.Now, IsActive = true };
            var history = new Course { Title = "History", Description = "World history", MaximumDegree = 100, CreatedDate = DateTime.Now, IsActive = true };

            _context.Courses.AddRange(math, cs, history);


            var inst1 = new Instructor { Name = "Dr. Ahmed Ali", Email = "ahmed.ali@example.com", Specialization = "Mathematics", HireDate = DateTime.Now.AddYears(-5), IsActive = true };
            var inst2 = new Instructor { Name = "Dr. Mona Hassan", Email = "mona.hassan@example.com", Specialization = "Computer Science", HireDate = DateTime.Now.AddYears(-3), IsActive = true };

            _context.Instructors.AddRange(inst1, inst2);

            _context.Students.AddRange(
                new Student { Name = "Omar Khaled", Email = "omar.khaled@example.com", StudentNumber = "STU001", EnrollmentDate = DateTime.Now.AddYears(-1), IsActive = true },
                new Student { Name = "Sara Adel", Email = "sara.adel@example.com", StudentNumber = "STU002", EnrollmentDate = DateTime.Now.AddYears(-1), IsActive = true },
                new Student { Name = "Mahmoud Tarek", Email = "mahmoud.tarek@example.com", StudentNumber = "STU003", EnrollmentDate = DateTime.Now.AddYears(-2), IsActive = true },
                new Student { Name = "Nour Ahmed", Email = "nour.ahmed@example.com", StudentNumber = "STU004", EnrollmentDate = DateTime.Now.AddYears(-2), IsActive = true },
                new Student { Name = "Hana Mohamed", Email = "hana.mohamed@example.com", StudentNumber = "STU005", EnrollmentDate = DateTime.Now.AddYears(-3), IsActive = true }
            );
            var exam1 = new Exam
            {
                Title = "Math Midterm",
                Description = "Midterm exam for Math",
                TotalMarks = 50,
                Duration = TimeSpan.FromMinutes(90),
                StartDate = DateTime.Now.AddDays(7),
                EndDate = DateTime.Now.AddDays(7).AddHours(2),
                Course = math,
                Instructor = inst1,
                IsActive = true
            };

            var exam2 = new Exam
            {
                Title = "CS Final",
                Description = "Final exam for Computer Science",
                TotalMarks = 100,
                Duration = TimeSpan.FromMinutes(120),
                StartDate = DateTime.Now.AddDays(14),
                EndDate = DateTime.Now.AddDays(14).AddHours(3),
                Course = cs,
                Instructor = inst2,
                IsActive = true
            };

            _context.Exams.AddRange(exam1, exam2);
            _context.SaveChanges();

            Console.WriteLine("Data inserted successfully!");
        }
    }
}
