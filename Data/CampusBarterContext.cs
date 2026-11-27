using CampusBarter.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Data;

public class CampusBarterContext : DbContext
{
    public CampusBarterContext(DbContextOptions<CampusBarterContext> options) : base(options)
    {
    }

    public DbSet<VaiTro> VaiTro { get; set; }
    public DbSet<NguoiDung> NguoiDung { get; set; }
    public DbSet<DanhMuc> DanhMuc { get; set; }
    public DbSet<MonDo> MonDo { get; set; }
    public DbSet<DeNghiTraoDoi> DeNghiTraoDoi { get; set; }
    public DbSet<ChiTietDeNghi> ChiTietDeNghi { get; set; }
    public DbSet<LichSuTrangThai> LichSuTrangThai { get; set; }
    public DbSet<DanhGia> DanhGia { get; set; }
    public DbSet<BaoCaoViPham> BaoCaoViPham { get; set; }
    public DbSet<TinNhan> TinNhan { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<DeNghiTraoDoi>()
            .ToTable("DeNghiTraoDoi", tb => tb.HasTrigger("trg_DeNghiTraoDoi_Validate"));

        modelBuilder.Entity<ChiTietDeNghi>()
            .ToTable("ChiTietDeNghi", tb => tb.HasTrigger("trg_ChiTietDeNghi_Validate"));

        modelBuilder.Entity<DeNghiTraoDoi>()
            .HasOne(d => d.NguoiGui)
            .WithMany()
            .HasForeignKey(d => d.NguoiGuiId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeNghiTraoDoi>()
            .HasOne(d => d.NguoiNhan)
            .WithMany()
            .HasForeignKey(d => d.NguoiNhanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeNghiTraoDoi>()
            .HasOne(d => d.MonDoNhan)
            .WithMany()
            .HasForeignKey(d => d.MonDoNhanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChiTietDeNghi>()
            .HasOne(c => c.MonDo)
            .WithMany()
            .HasForeignKey(c => c.MonDoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LichSuTrangThai>()
            .HasOne(l => l.NguoiThucHien)
            .WithMany()
            .HasForeignKey(l => l.NguoiThucHienId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DanhGia>()
            .HasOne(g => g.DeNghiTraoDoi)
            .WithMany()
            .HasForeignKey(g => g.DeNghiId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DanhGia>()
            .HasOne(g => g.NguoiDanhGia)
            .WithMany()
            .HasForeignKey(g => g.NguoiDanhGiaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DanhGia>()
            .HasOne(g => g.NguoiDuocDanhGia)
            .WithMany()
            .HasForeignKey(g => g.NguoiDuocDanhGiaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BaoCaoViPham>()
            .HasOne(b => b.NguoiBaoCao)
            .WithMany()
            .HasForeignKey(b => b.NguoiBaoCaoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BaoCaoViPham>()
            .HasOne(b => b.NguoiBiBaoCao)
            .WithMany()
            .HasForeignKey(b => b.NguoiBiBaoCaoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TinNhan>()
            .HasOne(t => t.NguoiGui)
            .WithMany()
            .HasForeignKey(t => t.NguoiGuiId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}