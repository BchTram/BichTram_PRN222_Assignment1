using BusinessObjects.Models;
using System.ComponentModel.DataAnnotations;

namespace PhamNgoBichTramMVC.Models;
public class ProfileEditViewModel
{
    public short AccountID { get; set; }

    [StringLength(100)]
    public string? AccountName { get; set; }

    [EmailAddress]
    [StringLength(70)]
    public string? AccountEmail { get; set; }

    [StringLength(70)]
    [DataType(DataType.Password)]
    public string? AccountPassword { get; set; }

    public static ProfileEditViewModel FromEntity(SystemAccount a) => new()
    {
        AccountID = a.AccountID,
        AccountName = a.AccountName,
        AccountEmail = a.AccountEmail,
        AccountPassword = a.AccountPassword
    };
}


