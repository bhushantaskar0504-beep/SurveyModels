using Microsoft.AspNetCore.Mvc;
using Survey.BAL.Services;
using Survey.Models;

namespace Survey.Web.Controllers
{
    public class QuestionController : Controller
    {
        private readonly QuestionService _service;

        public QuestionController(QuestionService service)
        {
            _service = service;
        }

        public IActionResult Index(int sectionId)
        {
            ViewBag.SectionId = sectionId;
            return View(_service.GetBySection(sectionId));
        }

        public IActionResult Create(int sectionId)
        {
            return View(new Question { SectionId = sectionId });
        }

        [HttpPost]
        public IActionResult Create(Question question)
        {
            _service.Create(question);
            return RedirectToAction("Index", new { sectionId = question.SectionId });
        }

        public IActionResult Edit(int id)
        {
            return View(_service.GetById(id));
        }

        [HttpPost]
        public IActionResult Edit(Question question)
        {
            _service.Update(question);
            return RedirectToAction("Index", new { sectionId = question.SectionId });
        }

        public IActionResult Delete(int id)
        {
            return View(_service.GetById(id));
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int questionId, int sectionId)
        {
            _service.Delete(questionId);
            return RedirectToAction("Index", new { sectionId });
        }
    }
}
