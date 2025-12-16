using Survey.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Survey.DATA.Repository
{
    public interface IQuestionRepository
    {
        IEnumerable<Question> GetBySection(int sectionId);
        Question GetById(int id);
        int Create(Question question);
        void Update(Question question);
        void Delete(int id);
    }
}
