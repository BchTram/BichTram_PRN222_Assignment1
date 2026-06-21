using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Models;

[Table("NewsTag")]
public class NewsTag
{
    public string NewsArticleID { get; set; } = null!;

    public int TagID { get; set; }

    public NewsArticle NewsArticle { get; set; } = null!;

    public Tag Tag { get; set; } = null!;
}
