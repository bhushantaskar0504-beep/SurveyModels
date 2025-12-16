using Microsoft.Data.SqlClient;
using Survey.DATA.Data;
using System.Collections.Generic;

namespace Survey.BAL.Services
{
    public class SurveyAttemptService
    {
        private readonly SqlDbContext _db;

        public SurveyAttemptService(SqlDbContext db)
        {
            _db = db;
        }

        public void Save(int surveyId, int employeeId, Dictionary<int, string> answers)
        {
            using var con = _db.CreateConnection();
            con.Open();

            using var tran = con.BeginTransaction();

            try
            {
                foreach (var ans in answers)
                {
                    var cmd = new SqlCommand(@"
                        INSERT INTO SurveyAnswers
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
