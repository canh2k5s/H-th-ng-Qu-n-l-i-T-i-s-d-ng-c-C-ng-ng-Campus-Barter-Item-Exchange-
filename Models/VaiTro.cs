using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("VaiTro")]
public class VaiTro
{
    [Key]
    public int VaiTroId { get; set; }

    [Required, StringLength(50)]
    public string TenVaiTro { get; set; } = string.Empty;

    [StringLength(255)]
    public string? MoTa { get; set; }

    public ICollection<NguoiDung> DanhSachNguoiDung { get; set; } = new List<NguoiDung>();
}