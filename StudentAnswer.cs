using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ExaminationSystem
{
    public class StudentAnswer
    {
        public int Id { get; set; }


        [MaxLength(2000)]
        public string AnswerText { get; set; }


        [MaxLength(1)]
        public string SelectedOption { get; set; }


        public bool? BooleanAnswer { get; set; }


        [Column(TypeName = "decimal(7,2)")]
        public decimal? MarksObtained { get; set; }


        public DateTime SubmittedAt { get; set; }


        // FKs
        public int ExamAttemptId { get; set; }
        public ExamAttempt ExamAttempt { get; set; }


        public int QuestionId { get; set; }
        public Question Question { get; set; }
    }
}
