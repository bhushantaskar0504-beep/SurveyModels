using Survey.DATA.Repository;
using Survey.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Survey.BAL.Services
{
    public class QuestionService
    {
        private readonly IQuestionRepository _repository;

        public QuestionService(IQuestionRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Question> GetBySection(int sectionId)
        {
            return _repository.GetBySection(sectionId);
        }

        public Question GetById(int id)
        {
            return _repository.GetById(id);
        }

        public int Create(Question question)
        {
            if (question.SectionId <= 0)
                throw new Exception("Invalid Section");

            return _repository.Create(question);
        }

        public void Update(Question question)
        {
            _repository.Update(question);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}
