using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("TinNhan")]
public class TinNhan
{
    [Key]
    public int TinNhanId { get; set; }

    public int DeNghiId { get; set; }
    public int NguoiGuiId { get; set; }

    [Required, MaxLength(1000)]
    public string NoiDung { get; set; } = string.Empty;

    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public bool DaDoc { get; set; } = false;

    [ForeignKey("DeNghiId")]
    public DeNghiTraoDoi? DeNghiTraoDoi { get; set; }

    [ForeignKey("NguoiGuiId")]
    public NguoiDung? NguoiGui { get; set; }
}