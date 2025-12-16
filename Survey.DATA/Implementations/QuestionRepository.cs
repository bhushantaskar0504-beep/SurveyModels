using Microsoft.Data.SqlClient;
using Survey.DATA.Data;
using Survey.DATA.Repository;
using Survey.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Survey.DATA.Implementations
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly SqlDbContext _context;

        public QuestionRepository(SqlDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Question> GetBySection(int sectionId)
        {
            var list = new List<Question>();

            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Question_GetBySection", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionId", sectionId);

            con.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Question
                {
                    QuestionId = (int)rdr["QuestionId"],
                    SectionId = (int)rdr["SectionId"],
                    QuestionText = rdr["QuestionText"].ToString(),
                    QuestionType = (QuestionType)Convert.ToInt32(rdr["QuestionType"]),
                    IsMandatory = (bool)rdr["IsMandatory"],
                    DisplayOrder = (int)rdr["DisplayOrder"]
                });
            }
            return list;
        }

        public Question GetById(int id)
        {
            Question question = null;

            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Question_GetById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@QuestionId", id);

            con.Open();
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                question = new Question
                {
                    QuestionId = (int)rdr["QuestionId"],
                    SectionId = (int)rdr["SectionId"],
                    QuestionText = rdr["QuestionText"].ToString(),
                    QuestionType = (QuestionType)Convert.ToInt32(rdr["QuestionType"]),
                    IsMandatory = (bool)rdr["IsMandatory"],
                    DisplayOrder = (int)rdr["DisplayOrder"]
                };
            }
            return question;
        }

        public int Create(Question question)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Question_Create", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SectionId", question.SectionId);
            cmd.Parameters.AddWithValue("@QuestionText", question.QuestionText);
            cmd.Parameters.AddWithValue("@QuestionType", question.QuestionType);
            cmd.Parameters.AddWithValue("@IsMandatory", question.IsMandatory);
            cmd.Parameters.AddWithValue("@DisplayOrder", question.DisplayOrder);

            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Question question)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Question_Update", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@QuestionId", question.QuestionId);
            cmd.Parameters.AddWithValue("@QuestionText", question.QuestionText);
            cmd.Parameters.AddWithValue("@QuestionType", question.QuestionType);
            cmd.Parameters.AddWithValue("@IsMandatory", question.IsMandatory);
            cmd.Parameters.AddWithValue("@DisplayOrder", question.DisplayOrder);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Question_Delete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@QuestionId", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
