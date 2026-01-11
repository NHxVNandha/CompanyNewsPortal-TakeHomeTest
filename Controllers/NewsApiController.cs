using CompanyNewsPortal.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/news")]
public class NewsApiController : ControllerBase
{
    private readonly INewsService _newsService;

    public NewsApiController(INewsService newsService)
    {
        _newsService = newsService;
    }

    // GET: /api/news
    [HttpGet]
    public IActionResult GetAll()
    {
        var news = _newsService.GetAllNews();
        return Ok(news);
    }

    // GET: /api/news/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var news = _newsService.GetNewsById(id);

        if (news == null)
            return NotFound();

        return Ok(news);
    }
}
