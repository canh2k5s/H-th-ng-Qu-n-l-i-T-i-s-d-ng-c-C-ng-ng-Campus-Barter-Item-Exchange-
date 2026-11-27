using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("BaoCaoViPham")]
public class BaoCaoViPham
{
    [Key]
    public int BaoCaoId { get; set; }

    public int NguoiBaoCaoId { get; set; }
    public int? NguoiBiBaoCaoId { get; set; }
    public int? MonDoId { get; set; }

    [Required, MaxLength(500)]
    public string LyDo { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? AnhBangChung { get; set; }

    [Required, MaxLength(30)]
    public string TrangThai { get; set; } = "ChoXuLy";

    public DateTime NgayTao { get; set; } = DateTime.Now;

    [ForeignKey("NguoiBaoCaoId")]
    public NguoiDung? NguoiBaoCao { get; set; }

    [ForeignKey("NguoiBiBaoCaoId")]
    public NguoiDung? NguoiBiBaoCao { get; set; }

    [ForeignKey("MonDoId")]
    public MonDo? MonDo { get; set; }
}