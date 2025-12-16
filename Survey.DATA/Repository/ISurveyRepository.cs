using System.Collections.Generic;
using Survey.Models;

namespace Survey.DATA.Repository
{
    public interface ISurveyRepository
    {
        Surveys GetById(int id);
        IEnumerable<Surveys> GetAll();

        int Create(Surveys survey);
        void Update(Surveys survey);
        void Delete(int id);
    }
}
