using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Cw4_s30587.Models;

[Table("PCs")]
public class PC
{
    [Key] public int Id { get; set; }
    [Column(TypeName = "nvarchar(50)")] public string Name { get; set; } = null!;
    [Column(TypeName = "float(5)")] public float Weight { get; set; }
    public int Warranty { get; set; }
    [Column(TypeName = "datetime")] public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public IEnumerable<PCComponent> PCComponents { get; set; } = [];
}