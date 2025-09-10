using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ExaminationSystem
{
    public class Exam
    {
        public int Id { get; set; }


        [Required, MaxLength(200)]
        public string Title { get; set; }


        [MaxLength(500)]
        public string Description { get; set; }


        [Column(TypeName = "decimal(9,2)")]
        public decimal TotalMarks { get; set; }


        public TimeSpan Duration { get; set; }


        public DateTime StartDate { get; set; }


        public DateTime EndDate { get; set; }


        public bool IsActive { get; set; } = true;


        // FKs
        public int CourseId { get; set; }
        public Course Course { get; set; }


        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }


        // Navigation
        public ICollection<Question> Questions { get; set; }
        public ICollection<ExamAttempt> ExamAttempts { get; set; }
    }
}
