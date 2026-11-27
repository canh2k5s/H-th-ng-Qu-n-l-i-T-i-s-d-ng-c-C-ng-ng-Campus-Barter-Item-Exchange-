using CampusBarter.Data;
using CampusBarter.Filters;
using CampusBarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace CampusBarter.Controllers;

public class TaiKhoanController : Controller
{
    private readonly CampusBarterContext _context;

    public TaiKhoanController(CampusBarterContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult DangNhap()
    {
        var vaiTroId = HttpContext.Session.GetInt32("VaiTroId");
        if (vaiTroId == 1) return RedirectToAction("Index", "Admin");
        if (vaiTroId == 2) return RedirectToAction("Index", "MonDo");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> DangNhap(string email, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
        {
            ViewBag.Loi = "Vui lòng nhập đầy đủ email và mật khẩu.";
            return View();
        }

        var nguoiDung = await _context.NguoiDung
            .Include(u => u.VaiTro)
            .FirstOrDefaultAsync(u => u.Email == email.Trim() && u.MatKhau == matKhau);

        if (nguoiDung == null)
        {
            ViewBag.Loi = "Email hoặc mật khẩu không chính xác.";
            return View();
        }

        if (!nguoiDung.TrangThai)
        {
            ViewBag.Loi = "Tài khoản của bạn đã bị khóa.";
            return View();
        }

        HttpContext.Session.SetInt32("UserId", nguoiDung.UserId);
        HttpContext.Session.SetString("HoTen", nguoiDung.HoTen);
        HttpContext.Session.SetInt32("VaiTroId", nguoiDung.VaiTroId);
        HttpContext.Session.SetString("TenVaiTro", nguoiDung.VaiTro?.TenVaiTro ?? "User");

        if (nguoiDung.VaiTroId == 1)
        {
            return RedirectToAction("Index", "Admin");
        }

        return RedirectToAction("Index", "MonDo");
    }

    [HttpGet]
    public IActionResult DangKy()
    {
        var vaiTroId = HttpContext.Session.GetInt32("VaiTroId");
        if (vaiTroId == 1) return RedirectToAction("Index", "Admin");
        if (vaiTroId == 2) return RedirectToAction("Index", "MonDo");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> DangKy(string hoTen, string email, string matKhau, string? soDienThoai, string? khuVuc)
    {
        if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
        {
            ViewBag.Loi = "Vui lòng nhập đầy đủ họ tên, email và mật khẩu.";
            return View();
        }

        var emailChuan = email.Trim().ToLower();
        if (!Regex.IsMatch(emailChuan, @"^\d+@vinhuni\.edu\.vn$"))
        {
            ViewBag.Loi = "Vui lòng nhập email đúng định dạng msv@vinhuni.edu.vn.";
            return View();
        }

        if (matKhau.Length < 6)
        {
            ViewBag.Loi = "Mật khẩu phải có tối thiểu 6 ký tự.";
            return View();
        }

        var daTonTai = await _context.NguoiDung.AnyAsync(u => u.Email == emailChuan);
        if (daTonTai)
        {
            ViewBag.Loi = "Email này đã được sử dụng.";
            return View();
        }

        var taiKhoanMoi = new NguoiDung
        {
            HoTen = hoTen.Trim(),
            Email = emailChuan,
            MatKhau = matKhau,
            SoDienThoai = soDienThoai?.Trim(),
            KhuVuc = khuVuc?.Trim(),
            VaiTroId = 2,
            TrangThai = true
        };

        _context.NguoiDung.Add(taiKhoanMoi);
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Đăng ký thành công! Vui lòng đăng nhập.";
        return RedirectToAction(nameof(DangNhap));
    }

    // Xem trang uy tín công khai của một sinh viên bất kỳ
    [PhanQuyen(0)]
    [HttpGet]
    public async Task<IActionResult> ThongTin(int id)
    {
        var nguoiDung = await _context.NguoiDung
            .FirstOrDefaultAsync(u => u.UserId == id && u.VaiTroId == 2);

        if (nguoiDung == null) return NotFound();

        var danhGias = await _context.DanhGia
            .Include(g => g.NguoiDanhGia)
            .Where(g => g.NguoiDuocDanhGiaId == id)
            .OrderByDescending(g => g.NgayTao)
            .ToListAsync();

        var monDangHienThi = await _context.MonDo
            .Include(m => m.DanhMuc)
            .Where(m => m.UserId == id && m.TrangThai == "DangHienThi")
            .OrderByDescending(m => m.MonDoId)
            .ToListAsync();

        ViewBag.DanhSachDanhGia = danhGias;
        ViewBag.DiemTrungBinh = danhGias.Count > 0 ? Math.Round(danhGias.Average(g => g.SoSao), 1) : 0;
        ViewBag.SoGiaoDichHoanTat = await _context.DeNghiTraoDoi
            .CountAsync(d => (d.NguoiGuiId == id || d.NguoiNhanId == id) && d.TrangThai == "HoanTat");
        ViewBag.MonDangHienThi = monDangHienThi;

        return View(nguoiDung);
    }

    [PhanQuyen(0)]
    [HttpGet]
    public async Task<IActionResult> HoSo()
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var nguoiDung = await _context.NguoiDung
            .Include(u => u.VaiTro)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (nguoiDung == null) return NotFound();

        var danhGias = await _context.DanhGia
            .Include(g => g.NguoiDanhGia)
            .Where(g => g.NguoiDuocDanhGiaId == userId)
            .OrderByDescending(g => g.NgayTao)
            .ToListAsync();

        ViewBag.DanhSachDanhGia = danhGias;
        ViewBag.DiemTrungBinh = danhGias.Count > 0 ? Math.Round(danhGias.Average(g => g.SoSao), 1) : 0;
        ViewBag.SoGiaoDichHoanTat = await _context.DeNghiTraoDoi
            .CountAsync(d => (d.NguoiGuiId == userId || d.NguoiNhanId == userId) && d.TrangThai == "HoanTat");

        return View(nguoiDung);
    }

    [PhanQuyen(0)]
    [HttpPost]
    public async Task<IActionResult> CapNhatHoSo(string hoTen, string? soDienThoai, string? khuVuc)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var nguoiDung = await _context.NguoiDung.FindAsync(userId);
        if (nguoiDung == null) return NotFound();

        if (string.IsNullOrWhiteSpace(hoTen))
        {
            TempData["Loi"] = "Họ tên không được để trống.";
            return RedirectToAction(nameof(HoSo));
        }

        nguoiDung.HoTen = hoTen.Trim();
        nguoiDung.SoDienThoai = soDienThoai?.Trim();
        nguoiDung.KhuVuc = khuVuc?.Trim();

        await _context.SaveChangesAsync();
        HttpContext.Session.SetString("HoTen", nguoiDung.HoTen);

        TempData["ThongBao"] = "Cập nhật thông tin cá nhân thành công.";
        return RedirectToAction(nameof(HoSo));
    }

    [PhanQuyen(0)]
    [HttpPost]
    public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var nguoiDung = await _context.NguoiDung.FindAsync(userId);
        if (nguoiDung == null) return NotFound();

        if (nguoiDung.MatKhau != matKhauCu)
        {
            TempData["Loi"] = "Mật khẩu hiện tại không chính xác.";
            return RedirectToAction(nameof(HoSo));
        }

        if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
        {
            TempData["Loi"] = "Mật khẩu mới phải có tối thiểu 6 ký tự.";
            return RedirectToAction(nameof(HoSo));
        }

        if (matKhauMoi != xacNhanMatKhau)
        {
            TempData["Loi"] = "Xác nhận mật khẩu mới không khớp.";
            return RedirectToAction(nameof(HoSo));
        }

        nguoiDung.MatKhau = matKhauMoi;
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Đổi mật khẩu thành công.";
        return RedirectToAction(nameof(HoSo));
    }

    public IActionResult DangXuat()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(DangNhap));
    }
}