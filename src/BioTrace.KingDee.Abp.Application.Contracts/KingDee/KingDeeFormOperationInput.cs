using System.ComponentModel.DataAnnotations;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeFormOperationInput
{
    [Required]
    public string FormId { get; set; } = string.Empty;

    [Required]
    public string Data { get; set; } = "{}";
}
