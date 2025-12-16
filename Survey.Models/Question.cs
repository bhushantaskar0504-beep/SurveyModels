using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Survey.Models
{
    public class Question
    {
        public int QuestionId { get; set; }
        public int SectionId { get; set; }
        public string QuestionText { get; set; }
        public QuestionType QuestionType { get; set; }
        public bool IsMandatory { get; set; }
        public int DisplayOrder { get; set; }
        public List<Option> Options { get; set; }
    }
}
