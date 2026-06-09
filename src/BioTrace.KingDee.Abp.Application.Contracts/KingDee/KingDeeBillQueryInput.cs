using System.ComponentModel.DataAnnotations;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeBillQueryInput
{
    [Required]
    public string FormId { get; set; } = string.Empty;

    [Required]
    public string FieldKeys { get; set; } = string.Empty;

    public string? FilterString { get; set; }

    public string? OrderString { get; set; }

    public int TopRowCount { get; set; }

    public int StartRow { get; set; }

    public int Limit { get; set; } = 2000;
}
