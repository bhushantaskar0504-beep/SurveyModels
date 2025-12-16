using Microsoft.Data.SqlClient;
//using Microsoft.EntityFrameworkCore;
using Survey.DATA.Data;
using Survey.DATA.Repository;
using Survey.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Survey.DATA.Implementations
{
    public class SurveyRepository : ISurveyRepository
    {
        private readonly SqlDbContext _context;

        public SurveyRepository(SqlDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Surveys> GetAll()
        {
            List<Surveys> list = new();

            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Survey_GetAll", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Surveys
                {
                    SurveyId = Convert.ToInt32(rdr["SurveyId"]),
                    Title = rdr["Title"].ToString()
                });
            }
            return list;
        }

        public Surveys GetById(int id)
        {
            Surveys survey = null;

            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Survey_GetById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SurveyId", id);

            con.Open();
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                survey = new Surveys
                {
                    SurveyId = Convert.ToInt32(rdr["SurveyId"]),
                    Title = rdr["Title"].ToString()
                };
            }
            return survey;
        }

        public int Create(Surveys survey)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Survey_Create", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Title", survey.Title);

            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Surveys survey)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Survey_Update", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SurveyId", survey.SurveyId);
            cmd.Parameters.AddWithValue("@Title", survey.Title);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Survey_Delete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SurveyId", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
