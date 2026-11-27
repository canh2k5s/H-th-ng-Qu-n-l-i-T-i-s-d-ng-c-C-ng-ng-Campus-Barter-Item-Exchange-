using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("DeNghiTraoDoi")]
public class DeNghiTraoDoi
{
    [Key]
    public int DeNghiId { get; set; }

    public int NguoiGuiId { get; set; }
    public int NguoiNhanId { get; set; }
    public int MonDoNhanId { get; set; }

    [Required, MaxLength(20)]
    public string LoaiDeNghi { get; set; } = "TraoDoi";

    public decimal TienBuThem { get; set; } = 0;

    public string? LoiNhan { get; set; }

    [Required, MaxLength(30)]
    public string TrangThai { get; set; } = "ChoPhanHoi";

    public DateTime NgayTao { get; set; } = DateTime.Now;

    [ForeignKey("NguoiGuiId")]
    public NguoiDung? NguoiGui { get; set; }

    [ForeignKey("NguoiNhanId")]
    public NguoiDung? NguoiNhan { get; set; }

    [ForeignKey("MonDoNhanId")]
    public MonDo? MonDoNhan { get; set; }

    public ICollection<ChiTietDeNghi> DanhSachChiTiet { get; set; } = new List<ChiTietDeNghi>();
    public ICollection<LichSuTrangThai> DanhSachLichSu { get; set; } = new List<LichSuTrangThai>();
}