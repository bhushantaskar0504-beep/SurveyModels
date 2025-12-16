using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace Survey.Models
{
    public class Surveys
    {
        public int SurveyId { get; set; }
        public string Title { get; set; }
        public List<Section> Sections { get; set; } = new List<Section>();
    }
}
