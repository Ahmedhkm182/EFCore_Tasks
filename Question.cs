using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ExaminationSystem
{
    public abstract class Question
    {
        public int Id { get; set; }


        [Required, MaxLength(1000)]
        public string QuestionText { get; set; }


        [Column(TypeName = "decimal(7,2)")]
        public decimal Marks { get; set; }


        public QuestionType QuestionType { get; set; }


        public DateTime CreatedDate { get; set; }


        // FK
        public int ExamId { get; set; }
        public Exam Exam { get; set; }


        // Navigation
        public ICollection<StudentAnswer> StudentAnswers { get; set; }
    }
}
