using CompanyNewsPortal.Models;

namespace CompanyNewsPortal.Services
{
    public interface INewsService
    {
        IEnumerable<NewsDto> GetAllNews();
        NewsDto? GetNewsById(int id);
        bool UpdateNews(NewsDto newsDto);
    }
}
