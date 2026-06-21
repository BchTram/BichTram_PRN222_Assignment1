using BusinessObjects.Models;
using System.ComponentModel.DataAnnotations;

namespace PhamNgoBichTramMVC.Models;
public class SystemAccountEditViewModel
{
    public short AccountID { get; set; }

    [StringLength(100)]
    public string? AccountName { get; set; }

    [EmailAddress]
    [StringLength(70)]
    public string? AccountEmail { get; set; }

    public int? AccountRole { get; set; }

    [StringLength(70)]
    [DataType(DataType.Password)]
    public string? AccountPassword { get; set; }

    public static SystemAccountEditViewModel FromEntity(SystemAccount a) => new()
    {
        AccountID = a.AccountID,
        AccountName = a.AccountName,
        AccountEmail = a.AccountEmail,
        AccountRole = a.AccountRole,
        AccountPassword = a.AccountPassword
    };

    public SystemAccount ToEntity() => new()
    {
        AccountID = AccountID,
        AccountName = AccountName,
        AccountEmail = AccountEmail,
        AccountRole = AccountRole,
        AccountPassword = AccountPassword
    };
}

