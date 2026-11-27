using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBarter.Models;

[Table("ChiTietDeNghi")]
public class ChiTietDeNghi
{
    [Key]
    public int ChiTietId { get; set; }

    public int DeNghiId { get; set; }
    public int MonDoId { get; set; }

    [ForeignKey(nameof(DeNghiId))]
    public DeNghiTraoDoi? DeNghiTraoDoi { get; set; }

    [ForeignKey(nameof(MonDoId))]
    public MonDo? MonDo { get; set; }
}