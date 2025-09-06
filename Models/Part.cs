
using System.ComponentModel.DataAnnotations;

namespace InventoryPartMastery.Models;

public class Part
{
    [Key]
    [Required, StringLength(50)]
    public string PartNo { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string PartName { get; set; } = string.Empty;

    [StringLength(10)]
    public string? PartLocation { get; set; }

    [StringLength(5)]
    public string? PartBin { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }
}
