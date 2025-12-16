using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace Survey.DATA.Repository
{
    public interface ISurveyAttemptRepository
    {
        void SaveSurveyResponse(
            int surveyId,
            int employeeId,
            Dictionary<int, string> answers);
    }
}
