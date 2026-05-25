using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Cw4_s30587.Models;

[Table("ComponentManufacturers")]
public class ComponentManufacturer
{
    [Key] public int Id { get; set; }

    [Column(TypeName = "nvarchar(30)")] public string Abbreviation { get; set; } = null!;

    [Column(TypeName = "nvarchar(300)")] public string FullName { get; set; } = null!;

    [Column(TypeName = "date")] public DateTime FoundationDate { get; set; }

    public IEnumerable<Component> Components { get; set; } = [];
}