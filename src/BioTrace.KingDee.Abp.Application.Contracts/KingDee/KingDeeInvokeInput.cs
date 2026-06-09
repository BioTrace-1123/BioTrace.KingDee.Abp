using System.ComponentModel.DataAnnotations;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeInvokeInput
{
    [Required]
    public string ServicePath { get; set; } = string.Empty;

    public object[]? Parameters { get; set; }
}
