using CompanyNewsPortal.Models;
using CompanyNewsPortal.Services;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;

public class NewsService : INewsService
{
    private readonly IPublishedContentQuery _contentQuery;

    public NewsService(IPublishedContentQuery contentQuery)
    {
        _contentQuery = contentQuery;
    }

    public IEnumerable<NewsDto> GetAllNews()
    {
        var newsItems = _contentQuery
            .ContentAtRoot()
            .SelectMany(x => x.DescendantsOfType("news"))
            .Where(x => x.IsVisible());

        return newsItems.Select(x => new NewsDto
        {
            Id = x.Id,
            Title = x.Value<string>("title"),
            Summary = x.Value<string>("summary"),
            PublishDate = x.Value<DateTime>("publishDate")
        })
        .OrderByDescending(x => x.PublishDate);
    }

    public NewsDto? GetNewsById(int id)
    {
        var content = _contentQuery.Content(id);

        if (content == null || content.ContentType.Alias != "news")
            return null;

        return new NewsDto
        {
            Id = content.Id,
            Title = content.Value<string>("title"),
            Summary = content.Value<string>("summary"),
            PublishDate = content.Value<DateTime>("publishDate")
        };
    }
}
