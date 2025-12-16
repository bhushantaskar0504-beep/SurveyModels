using Survey.DATA.Repository;
using Survey.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Survey.BAL.Services
{
    public class OptionService
    {
        private readonly IOptionRepository _repository;

        public OptionService(IOptionRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Option> GetByQuestion(int questionId)
        {
            return _repository.GetByQuestion(questionId);
        }

        public Option GetById(int id)
        {
            return _repository.GetById(id);
        }

        public int Create(Option option)
        {
            if (option.QuestionId <= 0)
                throw new Exception("Invalid Question");

            return _repository.Create(option);
        }

        public void Update(Option option)
        {
            _repository.Update(option);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}
