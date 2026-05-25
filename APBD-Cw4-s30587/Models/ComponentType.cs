using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Cw4_s30587.Models;

[Table("ComponentTypes")]
public class ComponentType
{
    [Key] public int Id { get; set; }

    [Column(TypeName = "nvarchar(50)")] public string Abbreviation { get; set; } = null!;

    [Column(TypeName = "nvarchar(150)")] public string Name { get; set; } = null!;

    public IEnumerable<Component> Components { get; set; } = [];
}