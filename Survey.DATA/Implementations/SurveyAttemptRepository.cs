using Survey.DATA.Repository;
using Survey.DATA.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace Survey.DATA.Implementations
{
    public class SurveyAttemptRepository : ISurveyAttemptRepository
    {
        private readonly SqlDbContext _context;

        public SurveyAttemptRepository(SqlDbContext context)
        {
            _context = context;
        }

        public void SaveSurveyResponse(
            int surveyId,
            int employeeId,
            Dictionary<int, string> answers)
        {
            using var con = _context.CreateConnection();
            con.Open();

            using var tran = con.BeginTransaction();
            try
            {
                foreach (var ans in answers)
                {
                    var cmd = new SqlCommand(
                        @"INSERT INTO SurveyAnswers
                          (SurveyId, QuestionId, AnswerText, EmployeeId)
                          VALUES
                          (@SurveyId, @QuestionId, @AnswerText, @EmployeeId)",
                        con, tran);

                    cmd.Parameters.AddWithValue("@SurveyId", surveyId);
                    cmd.Parameters.AddWithValue("@QuestionId", ans.Key);
                    cmd.Parameters.AddWithValue("@AnswerText", ans.Value ?? "");
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
