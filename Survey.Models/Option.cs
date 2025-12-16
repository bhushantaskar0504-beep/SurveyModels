using System;
using System.Collections.Generic;
using System.Text;



namespace Survey.Models
{
    public class Option
    {
        public int OptionId { get; set; }
        public int QuestionId { get; set; }
        public string OptionText { get; set; }
    }
}
