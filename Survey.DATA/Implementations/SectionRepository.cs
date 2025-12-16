using Microsoft.Data.SqlClient;
using Survey.DATA.Data;
using Survey.DATA.Repository;
using Survey.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace Survey.DATA.Implementations
{
    public class SectionRepository : ISectionRepository
    {
        private readonly SqlDbContext _context;

        public SectionRepository(SqlDbContext context)
        {
            _context = context;
        }

        public List<Section> GetBySurvey(int surveyId)
        {
            var list = new List<Section>();

            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Section_GetBySurvey", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SurveyId", surveyId);

            con.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Section
                {
                    SectionId = Convert.ToInt32(rdr["SectionId"]),
                    SurveyId = Convert.ToInt32(rdr["SurveyId"]),
                    Title = rdr["Title"].ToString()
                });
            }

            return list;
        }

        public Section GetById(int id)
        {
            Section section = null;

            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Section_GetById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionId", id);

            con.Open();
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                section = new Section
                {
                    SectionId = Convert.ToInt32(rdr["SectionId"]),
                    SurveyId = Convert.ToInt32(rdr["SurveyId"]),
                    Title = rdr["Title"].ToString()
                };
            }

            return section;
        }

        public int Create(Section section)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Section_Create", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SurveyId", section.SurveyId);
            cmd.Parameters.AddWithValue("@Title", section.Title);

            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Section section)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Section_Update", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SectionId", section.SectionId);
            cmd.Parameters.AddWithValue("@Title", section.Title);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var con = _context.CreateConnection();
            using var cmd = new SqlCommand("sp_Section_Delete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionId", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
