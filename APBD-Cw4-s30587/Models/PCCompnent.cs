using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APBD_Cw4_s30587.Models;

[Table("PCComponents"), PrimaryKey(nameof(PCId), nameof(ComponentCode))]
public class PCComponent
{
    [ForeignKey(nameof(PC))] public int PCId { get; set; }

    [Column(TypeName = "char(10)")]
    [ForeignKey(nameof(Component))]
    public string ComponentCode { get; set; } = null!;

    public int Amount { get; set; }
    public PC PC { get; set; } = null!;
    public Component Component { get; set; } = null!;
}