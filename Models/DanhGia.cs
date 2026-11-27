using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("DanhGia")]
public class DanhGia
{
    [Key]
    public int DanhGiaId { get; set; }

    public int DeNghiId { get; set; }
    public int NguoiDanhGiaId { get; set; }
    public int NguoiDuocDanhGiaId { get; set; }
    public int SoSao { get; set; }

    [StringLength(500)]
    public string? NhanXet { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;

    [ForeignKey(nameof(DeNghiId))]
    public DeNghiTraoDoi? DeNghiTraoDoi { get; set; }

    [ForeignKey(nameof(NguoiDanhGiaId))]
    public NguoiDung? NguoiDanhGia { get; set; }

    [ForeignKey(nameof(NguoiDuocDanhGiaId))]
    public NguoiDung? NguoiDuocDanhGia { get; set; }
}