using Survey.Models;

namespace Survey.Web.Models
{
    public class SurveyViewModel
    {
        public Surveys Survey { get; set; }
        public int CurrentSectionIndex { get; set; }
        public int Progress { get; set; }
    }
}
