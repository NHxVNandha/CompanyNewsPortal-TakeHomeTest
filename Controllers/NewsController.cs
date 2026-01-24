using CompanyNewsPortal.Models;
using CompanyNewsPortal.Services;
using Microsoft.AspNetCore.Mvc;

[Route("news")]
public class NewsController : Controller
{
    private readonly INewsService _newsService;

    public NewsController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        var news = _newsService.GetAllNews();
        return View(news);
    }

    [HttpGet("detail/{id:int}")]
    public IActionResult Detail(int id)
    {
        var news = _newsService.GetNewsById(id);
        if (news == null)
            return NotFound();

        return View(news);
    }

    [HttpGet("edit/{id:int}")]
    public IActionResult Edit(int id)
    {
        var news = _newsService.GetNewsById(id);
        if (news == null)
            return NotFound();

        return View(news);
    }

    [HttpPost("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, NewsDto newsDto)
    {
        if (!ModelState.IsValid)
            return View(newsDto);

        var success = _newsService.UpdateNews(newsDto);
        if (success)
            return RedirectToAction("Index");

        ModelState.AddModelError("", "Gagal mengupdate berita.");
        return View(newsDto);
    }
}
