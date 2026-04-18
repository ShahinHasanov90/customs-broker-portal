using System.ComponentModel.DataAnnotations;
using BrokerPortal.Core;

namespace BrokerPortal.Models;

public class CreateDeclarationViewModel
{
    [Required]
    [Display(Name = "Client importer")]
    public Guid ClientImporterId { get; set; }

    [Required]
    [StringLength(40)]
    [Display(Name = "Reference number")]
    public string ReferenceNumber { get; set; } = string.Empty;

    [Display(Name = "HS code")]
    public string? HsCode { get; set; }

    [Display(Name = "Description")]
    public string? LineDescription { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Quantity { get; set; }

    [Display(Name = "Unit of measure")]
    public string? UnitOfMeasure { get; set; }

    [Range(0, double.MaxValue)]
    [Display(Name = "Customs value")]
    public decimal CustomsValue { get; set; }

    [Display(Name = "Origin country")]
    public string? OriginCountry { get; set; }

    public List<ClientImporter> AvailableClients { get; set; } = new();
}
