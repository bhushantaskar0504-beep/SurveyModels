using Survey.DATA.Repository;
using Survey.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Survey.BAL.Services
{
    public class SurveyService
    {
        private readonly ISurveyRepository _repository;


        public SurveyService(ISurveyRepository repository)
        {
            _repository = repository;
        }


        public IEnumerable<Surveys> GetAll()
        {
            return _repository.GetAll();
        }

        public Surveys GetById(int id)
        {
            return _repository.GetById(id);
        }

        public int Create(Surveys survey)
        {
            if (string.IsNullOrWhiteSpace(survey.Title))
                throw new Exception("Survey title is required");

            return _repository.Create(survey);
        }

        public void Update(Surveys survey)
        {
            if (survey.SurveyId <= 0)
                throw new Exception("Invalid Survey");

            _repository.Update(survey);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}
