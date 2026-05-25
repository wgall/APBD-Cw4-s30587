using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Cw4_s30587.Models;

[Table("Components")]
public class Component
{
    [Key] [Column(TypeName = "char(10)")] public string Code { get; set; } = null!;

    [Column(TypeName = "nvarchar(300)")] public string Name { get; set; } = null!;

    [Column(TypeName = "nvarchar(max)")] public string? Description { get; set; }

    [ForeignKey(nameof(ComponentManufacturer))]
    public int ComponentManufacturersId { get; set; }

    [ForeignKey(nameof(ComponentType))] public int ComponentTypesId { get; set; }

    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;

    public ComponentType ComponentType { get; set; } = null!;

    public IEnumerable<PCComponent> PCComponents { get; set; } = [];
}