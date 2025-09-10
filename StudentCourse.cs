using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ExaminationSystem
{
    public class StudentCourse
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }


        public int CourseId { get; set; }
        public Course Course { get; set; }


        public DateTime EnrollmentDate { get; set; }


        [Column(TypeName = "decimal(7,2)")]
        public decimal? Grade { get; set; }


        public bool IsCompleted { get; set; } = false;
    }
}
