using CampusBarter.Data;
using CampusBarter.Filters;
using CampusBarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

[PhanQuyen(1)]
public class NguoiDungController : Controller
{
    private readonly CampusBarterContext _context;

    public NguoiDungController(CampusBarterContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? tuKhoa)
    {
        var query = _context.NguoiDung
            .Include(u => u.VaiTro)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var kw = tuKhoa.Trim();
            query = query.Where(u => u.HoTen.Contains(kw) || u.Email.Contains(kw));
        }

        ViewBag.TuKhoa = tuKhoa;
        var danhSach = await query.OrderBy(u => u.UserId).ToListAsync();
        return View(danhSach);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.DanhSachVaiTro = await _context.VaiTro.ToListAsync();
        return View(new NguoiDung { VaiTroId = 2, TrangThai = true });
    }

    [HttpPost]
    public async Task<IActionResult> Create(NguoiDung model)
    {
        if (string.IsNullOrWhiteSpace(model.HoTen) || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.MatKhau))
        {
            ViewBag.Loi = "Vui lòng nhập đầy đủ họ tên, email và mật khẩu.";
            ViewBag.DanhSachVaiTro = await _context.VaiTro.ToListAsync();
            return View(model);
        }

        var emailChuan = model.Email.Trim().ToLower();
        if (await _context.NguoiDung.AnyAsync(u => u.Email == emailChuan))
        {
            ViewBag.Loi = "Email này đã tồn tại.";
            ViewBag.DanhSachVaiTro = await _context.VaiTro.ToListAsync();
            return View(model);
        }

        model.HoTen = model.HoTen.Trim();
        model.Email = emailChuan;
        model.SoDienThoai = model.SoDienThoai?.Trim();
        model.KhuVuc = model.KhuVuc?.Trim();

        _context.NguoiDung.Add(model);
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Thêm người dùng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _context.NguoiDung.FindAsync(id);
        if (user == null) return NotFound();

        ViewBag.DanhSachVaiTro = await _context.VaiTro.ToListAsync();
        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, NguoiDung model)
    {
        var user = await _context.NguoiDung.FindAsync(id);
        if (user == null) return NotFound();

        if (string.IsNullOrWhiteSpace(model.HoTen) || string.IsNullOrWhiteSpace(model.Email))
        {
            ViewBag.Loi = "Họ tên và Email không được để trống.";
            ViewBag.DanhSachVaiTro = await _context.VaiTro.ToListAsync();
            return View(model);
        }

        var emailChuan = model.Email.Trim().ToLower();
        if (await _context.NguoiDung.AnyAsync(u => u.Email == emailChuan && u.UserId != id))
        {
            ViewBag.Loi = "Email này đã được tài khoản khác sử dụng.";
            ViewBag.DanhSachVaiTro = await _context.VaiTro.ToListAsync();
            return View(model);
        }

        user.HoTen = model.HoTen.Trim();
        user.Email = emailChuan;
        if (!string.IsNullOrWhiteSpace(model.MatKhau))
        {
            user.MatKhau = model.MatKhau;
        }
        user.SoDienThoai = model.SoDienThoai?.Trim();
        user.KhuVuc = model.KhuVuc?.Trim();
        user.VaiTroId = model.VaiTroId;
        user.TrangThai = model.TrangThai;

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Cập nhật thông tin người dùng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.NguoiDung
            .Include(u => u.VaiTro)
            .FirstOrDefaultAsync(u => u.UserId == id);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var currentUserId = HttpContext.Session.GetInt32("UserId");
        if (currentUserId == id)
        {
            TempData["Loi"] = "Không thể xóa tài khoản Admin đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _context.NguoiDung.FindAsync(id);
        if (user == null) return NotFound();

        try
        {
            _context.NguoiDung.Remove(user);
            await _context.SaveChangesAsync();
            TempData["ThongBao"] = "Đã xóa tài khoản người dùng.";
        }
        catch
        {
            TempData["Loi"] = "Tài khoản này đã phát sinh món đồ/giao dịch nên không thể xóa cứng. Hãy chuyển sang Khóa tài khoản ở mục Sửa.";
        }

        return RedirectToAction(nameof(Index));
    }
}