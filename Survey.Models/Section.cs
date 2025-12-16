using System;
using System.Collections.Generic;
using System.Text;

namespace Survey.Models
{
    public class Section
    {
        public int SectionId { get; set; }
        public int SurveyId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsSinglePage { get; set; }
        public List<Question> Questions { get; set; }
    }
}
