using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("NguoiDung")]
public class NguoiDung
{
    [Key]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string HoTen { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string MatKhau { get; set; } = string.Empty;

    [StringLength(20)]
    public string? SoDienThoai { get; set; }

    [StringLength(100)]
    public string? KhuVuc { get; set; }

    public int VaiTroId { get; set; }
    public bool TrangThai { get; set; } = true;

    [ForeignKey(nameof(VaiTroId))]
    public VaiTro? VaiTro { get; set; }

    public ICollection<MonDo> DanhSachMonDo { get; set; } = new List<MonDo>();
}