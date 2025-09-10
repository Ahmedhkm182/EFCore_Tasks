using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ExaminationSystem
{
    public class Course
    {
        public int Id { get; set; }


        [Required, MaxLength(200)]
        public string Title { get; set; }


        [MaxLength(1000)]
        public string Description { get; set; }


        [Column(TypeName = "decimal(9,2)")]
        public decimal MaximumDegree { get; set; }


        public DateTime CreatedDate { get; set; }


        public bool IsActive { get; set; } = true;


        // Navigation
        public ICollection<Exam> Exams { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; }
        public ICollection<InstructorCourse> InstructorCourses { get; set; }
    }
}
