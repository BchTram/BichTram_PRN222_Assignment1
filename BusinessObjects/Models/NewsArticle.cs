using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Models;

[Table("NewsArticle")]
public class NewsArticle
{
    [Key]
    [StringLength(20)]
    public string NewsArticleID { get; set; } = null!;

    [StringLength(400)]
    public string? NewsTitle { get; set; }

    [Required]
    [StringLength(150)]
    public string Headline { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    [StringLength(4000)]
    public string? NewsContent { get; set; }

    [StringLength(400)]
    public string? NewsSource { get; set; }

    public short? CategoryID { get; set; }

    public bool? NewsStatus { get; set; }

    public short? CreatedByID { get; set; }

    public short? UpdatedByID { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public Category? Category { get; set; }

    [ForeignKey(nameof(CreatedByID))]
    public SystemAccount? CreatedBy { get; set; }

    public ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
}


