using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ExaminationSystem
{
    public class ExamAttempt
    {
        public int Id { get; set; }


        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }


        [Column(TypeName = "decimal(9,2)")]
        public decimal? TotalScore { get; set; }


        public bool IsSubmitted { get; set; } = false;
        public bool IsGraded { get; set; } = false;


        // FKs
        public int StudentId { get; set; }
        public Student Student { get; set; }


        public int ExamId { get; set; }
        public Exam Exam { get; set; }


        // Navigation
        public ICollection<StudentAnswer> StudentAnswers { get; set; }
    }
}
