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
    public class OptionRepository : IOptionRepository
    {
        private readonly SqlDbContext _context;

        public OptionRepository(SqlDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Option> GetByQuestion(int questionId)
        {
            var list = new List<Option>();

            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Option_GetByQuestion", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@QuestionId", questionId);

            con.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Option
                {
                    OptionId = (int)rdr["OptionId"],
                    QuestionId = (int)rdr["QuestionId"],
                    OptionText = rdr["OptionText"].ToString()
                });
            }
            return list;
        }

        public Option GetById(int id)
        {
            Option option = null;

            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Option_GetById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OptionId", id);

            con.Open();
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                option = new Option
                {
                    OptionId = (int)rdr["OptionId"],
                    QuestionId = (int)rdr["QuestionId"],
                    OptionText = rdr["OptionText"].ToString()
                };
            }
            return option;
        }

        public int Create(Option option)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Option_Create", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@QuestionId", option.QuestionId);
            cmd.Parameters.AddWithValue("@OptionText", option.OptionText);

            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Option option)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Option_Update", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@OptionId", option.OptionId);
            cmd.Parameters.AddWithValue("@OptionText", option.OptionText);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Option_Delete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OptionId", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
