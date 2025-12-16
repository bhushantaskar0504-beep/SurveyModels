using Microsoft.AspNetCore.Mvc;
using Survey.BAL.Services;
using Survey.Web.Models;

namespace Survey.Web.Controllers
{
    public class SurveyAttemptController : Controller
    {
        private readonly SurveyAttemptService _service;

        public SurveyAttemptController(SurveyAttemptService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Complete(SurveyAttemptViewModel model)
        {
            int employeeId = 1; // temporary hardcoded

            _service.Save(model.SurveyId, employeeId, model.Answers);

            return RedirectToAction("Complete");
        }

        public IActionResult Complete()
        {
            return View();
        }
    }
}
