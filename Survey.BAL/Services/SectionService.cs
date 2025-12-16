using Survey.DATA.Repository;
using Survey.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Survey.BAL.Services
{
    public class SectionService
    {
        private readonly ISectionRepository _repository;

        public SectionService(ISectionRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Section> GetBySurvey(int surveyId)
        {
            return _repository.GetBySurvey(surveyId);
        }

        public Section GetById(int id)
        {
            return _repository.GetById(id);
        }

        public int Create(Section section)
        {
            if (section.SurveyId <= 0)
                throw new Exception("Invalid Survey");

            return _repository.Create(section);
        }

        public void Update(Section section)
        {
            _repository.Update(section);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}
