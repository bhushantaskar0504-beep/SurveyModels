using Survey.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Survey.DATA.Repository
{
    public interface IOptionRepository
    {
        IEnumerable<Option> GetByQuestion(int questionId);
        Option GetById(int id);
        int Create(Option option);
        void Update(Option option);
        void Delete(int id);
    }
}
