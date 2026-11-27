using CampusBarter.Data;
using CampusBarter.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

[PhanQuyen(1)]
public class AdminMonDoController : Controller
{
    private readonly CampusBarterContext _context;

    public AdminMonDoController(CampusBarterContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? danhMucId, string? trangThai, string? tuKhoa)
    {
        var query = _context.MonDo
            .Include(m => m.DanhMuc)
            .Include(m => m.NguoiDung)
            .AsQueryable();

        if (danhMucId.HasValue && danhMucId.Value > 0)
            query = query.Where(m => m.DanhMucId == danhMucId.Value);

        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(m => m.TrangThai == trangThai);

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var kw = tuKhoa.Trim();
            query = query.Where(m => m.TenMonDo.Contains(kw) || (m.NguoiDung != null && m.NguoiDung.HoTen.Contains(kw)));
        }

        ViewBag.DanhSachDanhMuc = await _context.DanhMuc.OrderBy(d => d.TenDanhMuc).ToListAsync();
        ViewBag.DanhMucId = danhMucId;
        ViewBag.TrangThai = trangThai;
        ViewBag.TuKhoa = tuKhoa;

        var danhSach = await query.OrderByDescending(m => m.MonDoId).ToListAsync();
        return View(danhSach);
    }

    [HttpPost]
    public async Task<IActionResult> DoiTrangThai(int id, string trangThai)
    {
        var trangThaiHopLe = new[] { "ChoDuyet", "DangHienThi", "TuChoi", "An" };
        var monDo = await _context.MonDo.FindAsync(id);

        if (monDo != null && trangThaiHopLe.Contains(trangThai))
        {
            if (monDo.TrangThai == "DangGiaoDich" || monDo.TrangThai == "DaTraoDoi" || monDo.TrangThai == "DaTang")
            {
                TempData["Loi"] = "Món đồ đang giao dịch hoặc đã hoàn tất nên không thể đổi trạng thái.";
                return RedirectToAction(nameof(Index));
            }

            monDo.TrangThai = trangThai;
            await _context.SaveChangesAsync();
            TempData["ThongBao"] = $"Đã chuyển món '{monDo.TenMonDo}' sang trạng thái {trangThai}.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var monDo = await _context.MonDo.FindAsync(id);
        if (monDo == null) return NotFound();

        try
        {
            _context.MonDo.Remove(monDo);
            await _context.SaveChangesAsync();
            TempData["ThongBao"] = "Đã xóa món đồ khỏi hệ thống.";
        }
        catch
        {
            TempData["Loi"] = "Món đồ đã phát sinh giao dịch hoặc báo cáo nên không thể xóa cứng. Hãy chuyển sang trạng thái Ẩn.";
        }

        return RedirectToAction(nameof(Index));
    }
}