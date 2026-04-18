using System.ComponentModel.DataAnnotations;
using BrokerPortal.Core;

namespace BrokerPortal.Models;

public record ClientRow(ClientImporter Client, bool HasActivePoa);

public class ClientListViewModel
{
    public string BrokerName { get; set; } = string.Empty;
    public IReadOnlyList<ClientRow> Rows { get; set; } = Array.Empty<ClientRow>();
}

public class CreateClientViewModel
{
    [Required]
    [StringLength(200)]
    [Display(Name = "Company name")]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    [Display(Name = "Tax ID")]
    public string TaxId { get; set; } = string.Empty;

    [Display(Name = "Create initial Power of Attorney")]
    public bool CreatePoa { get; set; } = true;

    [Display(Name = "PoA document reference")]
    public string? PoaReference { get; set; }
}
