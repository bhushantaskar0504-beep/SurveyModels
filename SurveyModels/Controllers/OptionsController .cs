using Microsoft.AspNetCore.Mvc;
using Survey.BAL.Services;
using Survey.Models;

public class OptionsController : Controller
{
    private readonly OptionService _service;

    public OptionsController(OptionService service)
    {
        _service = service;
    }

    public IActionResult Index(int questionId)
    {
        ViewBag.QuestionId = questionId;
        return View(_service.GetByQuestion(questionId));
    }

    public IActionResult Create(int questionId)
    {
        return View(new Option { QuestionId = questionId });
    }

    [HttpPost]
    public IActionResult Create(Option option)
    {
        _service.Create(option);
        return RedirectToAction("Index", new { questionId = option.QuestionId });
    }

    public IActionResult Edit(int id)
    {
        return View(_service.GetById(id));
    }

    [HttpPost]
    public IActionResult Edit(Option option)
    {
        _service.Update(option);
        return RedirectToAction("Index", new { questionId = option.QuestionId });
    }

    public IActionResult Delete(int id)
    {
        return View(_service.GetById(id));
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int optionId, int questionId)
    {
        _service.Delete(optionId);
        return RedirectToAction("Index", new { questionId });
    }
}
