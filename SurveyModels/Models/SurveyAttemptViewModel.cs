using Survey.Models;
using System.Collections.Generic;

namespace Survey.Web.Models
{
    public class SurveyAttemptViewModel
    {
        public int SurveyId { get; set; }
        public int SectionId { get; set; }
        public int CurrentQuestionIndex { get; set; }

        public Surveys Survey { get; set; }
        public Section Section { get; set; }

        public List<Question> Questions { get; set; }

        // answers: QuestionId → Answer
        public Dictionary<int, string> Answers { get; set; } = new();

        public int ProgressPercentage { get; set; }
    }
}
