using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ExaminationSystem
{
    public class InstructorCourse
    {
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }


        public int CourseId { get; set; }
        public Course Course { get; set; }


        public DateTime AssignedDate { get; set; }


        public bool IsActive { get; set; } = true;
    }
}
