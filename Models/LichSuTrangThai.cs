using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("LichSuTrangThai")]
public class LichSuTrangThai
{
    [Key]
    public int LichSuId { get; set; }

    public int DeNghiId { get; set; }

    [StringLength(50)]
    public string? TrangThaiCu { get; set; }

    [Required, StringLength(50)]
    public string TrangThaiMoi { get; set; } = string.Empty;

    public int NguoiThucHienId { get; set; }

    [StringLength(255)]
    public string? GhiChu { get; set; }

    public DateTime ThoiGian { get; set; } = DateTime.Now;

    [ForeignKey(nameof(DeNghiId))]
    public DeNghiTraoDoi? DeNghiTraoDoi { get; set; }

    [ForeignKey(nameof(NguoiThucHienId))]
    public NguoiDung? NguoiThucHien { get; set; }
}