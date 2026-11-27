using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("MonDo")]
public class MonDo
{
    [Key]
    public int MonDoId { get; set; }

    public int UserId { get; set; }
    public int DanhMucId { get; set; }

    [Required, MaxLength(200)]
    public string TenMonDo { get; set; } = string.Empty;

    public string? MoTa { get; set; }

    [MaxLength(100)]
    public string? TinhTrang { get; set; }

    public int PhanTramDoMoi { get; set; } = 90;

    [MaxLength(255)]
    public string? HinhAnh { get; set; }

    [MaxLength(200)]
    public string? KhuVucGiaoNhan { get; set; }

    public double? ViDo { get; set; }
    public double? KinhDo { get; set; }

    [Required, MaxLength(20)]
    public string HinhThuc { get; set; } = "TraoDoi";

    [Required, MaxLength(30)]
    public string TrangThai { get; set; } = "ChoDuyet";

    [ForeignKey("UserId")]
    public NguoiDung? NguoiDung { get; set; }

    [ForeignKey("DanhMucId")]
    public DanhMuc? DanhMuc { get; set; }
}