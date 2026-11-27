using CampusBarter.Data;
using CampusBarter.Filters;
using CampusBarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

[PhanQuyen(1)]
public class AdminGiaoDichController : Controller
{
    private readonly CampusBarterContext _context;

    public AdminGiaoDichController(CampusBarterContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? trangThai)
    {
        var query = _context.DeNghiTraoDoi
            .Include(d => d.NguoiGui)
            .Include(d => d.NguoiNhan)
            .Include(d => d.MonDoNhan)
            .Include(d => d.DanhSachChiTiet)
                .ThenInclude(ct => ct.MonDo)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(d => d.TrangThai == trangThai);

        ViewBag.TrangThai = trangThai;
        var danhSach = await query.OrderByDescending(d => d.NgayTao).ToListAsync();
        return View(danhSach);
    }

    // Admin hủy cưỡng chế giao dịch đang bị treo và mở khóa lại món đồ về DangHienThi
    [HttpPost]
    public async Task<IActionResult> HuyGiaoDichTreo(int id, string? ghiChu)
    {
        var adminId = HttpContext.Session.GetInt32("UserId")!.Value;

        var deNghi = await _context.DeNghiTraoDoi
            .Include(d => d.MonDoNhan)
            .Include(d => d.DanhSachChiTiet)
                .ThenInclude(ct => ct.MonDo)
            .FirstOrDefaultAsync(d => d.DeNghiId == id);

        if (deNghi == null || deNghi.TrangThai == "HoanTat" || deNghi.TrangThai == "DaHuy" || deNghi.TrangThai == "TuChoi")
        {
            TempData["Loi"] = "Giao dịch này đã kết thúc nên không thể hủy.";
            return RedirectToAction(nameof(Index));
        }

        var trangThaiCu = deNghi.TrangThai;
        deNghi.TrangThai = "DaHuy";

        if (deNghi.MonDoNhan != null && deNghi.MonDoNhan.TrangThai == "DangGiaoDich")
            deNghi.MonDoNhan.TrangThai = "DangHienThi";

        foreach (var ct in deNghi.DanhSachChiTiet)
        {
            if (ct.MonDo != null && ct.MonDo.TrangThai == "DangGiaoDich")
                ct.MonDo.TrangThai = "DangHienThi";
        }

        _context.LichSuTrangThai.Add(new LichSuTrangThai
        {
            DeNghiId = deNghi.DeNghiId,
            TrangThaiCu = trangThaiCu,
            TrangThaiMoi = "DaHuy",
            NguoiThucHienId = adminId,
            GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? "Quản trị viên hủy giao dịch treo và mở khóa món đồ" : ghiChu.Trim(),
            ThoiGian = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = $"Đã hủy đề nghị #{id} và mở khóa các món đồ liên quan.";
        return RedirectToAction(nameof(Index));
    }
}