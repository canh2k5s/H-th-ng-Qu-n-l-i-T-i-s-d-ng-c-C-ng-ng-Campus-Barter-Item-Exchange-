using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("DanhMuc")]
public class DanhMuc
{
    [Key]
    public int DanhMucId { get; set; }

    [Required, StringLength(100)]
    public string TenDanhMuc { get; set; } = string.Empty;

    [StringLength(255)]
    public string? MoTa { get; set; }

    public bool TrangThai { get; set; } = true;

    public ICollection<MonDo> DanhSachMonDo { get; set; } = new List<MonDo>();
}