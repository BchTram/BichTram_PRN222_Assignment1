using BusinessObjects.Models;
using System.ComponentModel.DataAnnotations;

namespace PhamNgoBichTramMVC.Models;

public class CategoryEditViewModel
{
    public short CategoryID { get; set; }

    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = "";

    [Required]
    [StringLength(250)]
    public string CategoryDesciption { get; set; } = "";

    public short? ParentCategoryID { get; set; }

    public bool? IsActive { get; set; } = true;

    public static CategoryEditViewModel FromEntity(Category c) => new()
    {
        CategoryID = c.CategoryID,
        CategoryName = c.CategoryName,
        CategoryDesciption = c.CategoryDesciption,
        ParentCategoryID = c.ParentCategoryID,
        IsActive = c.IsActive
    };

    public Category ToEntity() => new()
    {
        CategoryID = CategoryID,
        CategoryName = CategoryName,
        CategoryDesciption = CategoryDesciption,
        ParentCategoryID = ParentCategoryID,
        IsActive = IsActive
    };
}


