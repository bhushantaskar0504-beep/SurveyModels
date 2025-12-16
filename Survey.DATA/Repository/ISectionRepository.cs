using Survey.Models;
using System.Collections.Generic;

namespace Survey.DATA.Repository
{
    public interface ISectionRepository
    {
        List<Section> GetBySurvey(int surveyId);

        Section GetById(int id);

        int Create(Section section);

        void Update(Section section);

        void Delete(int id);
    }
}
