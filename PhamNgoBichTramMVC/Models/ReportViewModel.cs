using BusinessObjects.Models;

namespace PhamNgoBichTramMVC.Models;
public class ReportViewModel
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<NewsArticle> Items { get; set; } = new();
}


