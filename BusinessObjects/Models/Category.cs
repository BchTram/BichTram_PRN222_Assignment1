using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Models;

[Table("Category")]
public class Category
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public short CategoryID { get; set; }

    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = null!;

    [Required]
    [StringLength(250)]
    public string CategoryDesciption { get; set; } = null!;

    public short? ParentCategoryID { get; set; }

    public bool? IsActive { get; set; }

    [ForeignKey(nameof(ParentCategoryID))]
    public Category? ParentCategory { get; set; }

    public ICollection<Category> ChildCategories { get; set; } = new List<Category>();

    public ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
}

