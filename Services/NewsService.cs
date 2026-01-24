using CompanyNewsPortal.Models;
using CompanyNewsPortal.Services;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;

public class NewsService : INewsService
{
    private readonly IPublishedContentQuery _contentQuery;
    private readonly IContentService _contentService;

    public NewsService(IPublishedContentQuery contentQuery, IContentService contentService)
    {
        _contentQuery = contentQuery;
        _contentService = contentService;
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
            PublishDate = x.Value<DateTime>("publishDate"),
            Content = x.Value<string>("content")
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
            PublishDate = content.Value<DateTime>("publishDate"),
            Content = content.Value<string>("content")
        };
    }

    public bool UpdateNews(NewsDto newsDto)
    {
        var content = _contentService.GetById(newsDto.Id);
        if (content == null || content.ContentType.Alias != "news")
            return false;

        content.SetValue("title", newsDto.Title);
        content.SetValue("summary", newsDto.Summary);
        content.SetValue("publishDate", newsDto.PublishDate);
        content.SetValue("content", newsDto.Content);

        var result = _contentService.SaveAndPublish(content);
        return result.Success;
    }
}