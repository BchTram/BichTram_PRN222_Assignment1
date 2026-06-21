using BusinessObjects.Models;
using System.ComponentModel.DataAnnotations;

namespace PhamNgoBichTramMVC.Models;
public class NewsArticleEditViewModel
{
    [Required]
    [StringLength(20)]
    public string NewsArticleID { get; set; } = "";

    [StringLength(400)]
    public string? NewsTitle { get; set; }

    [Required]
    [StringLength(150)]
    public string Headline { get; set; } = "";

    [StringLength(4000)]
    public string? NewsContent { get; set; }

    [StringLength(400)]
    public string? NewsSource { get; set; }

    public short? CategoryID { get; set; }

    public bool? NewsStatus { get; set; } = true;

    public List<int> SelectedTagIDs { get; set; } = new();

    public static NewsArticleEditViewModel FromEntity(NewsArticle a) => new()
    {
        NewsArticleID = a.NewsArticleID,
        NewsTitle = a.NewsTitle,
        Headline = a.Headline,
        NewsContent = a.NewsContent,
        NewsSource = a.NewsSource,
        CategoryID = a.CategoryID,
        NewsStatus = a.NewsStatus,
        SelectedTagIDs = a.NewsTags.Select(nt => nt.TagID).ToList()
    };
}


