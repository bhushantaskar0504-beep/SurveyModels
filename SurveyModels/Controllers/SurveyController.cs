using Microsoft.AspNetCore.Mvc;
using Survey.BAL.Services;
using Survey.Models;
using Survey.Web.Models;

namespace Survey.Web.Controllers
{
    public class SurveyController : Controller
    {
        private readonly SurveyService _service;

        public SurveyController(SurveyService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Surveys survey)
        {
            if (!ModelState.IsValid)
                return View(survey);

            _service.Create(survey);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            return View(_service.GetById(id));
        }

        [HttpPost]
        public IActionResult Edit(Surveys survey)
        {
            _service.Update(survey);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            return View(_service.GetById(id));
        }

        public IActionResult Delete(int id)
        {
            return View(_service.GetById(id));
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int surveyId)
        {
            _service.Delete(surveyId);
            return RedirectToAction(nameof(Index));
        }
    }
}
