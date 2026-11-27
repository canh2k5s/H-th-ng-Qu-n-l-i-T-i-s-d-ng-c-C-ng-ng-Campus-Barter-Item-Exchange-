using CampusBarter.Data;
using CampusBarter.Filters;
using CampusBarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

[PhanQuyen(1)] // Chỉ Admin (VaiTroId = 1)
public class QuanTriController : Controller
{
    private readonly CampusBarterContext _context;

    public QuanTriController(CampusBarterContext context)
    {
        _context = context;
    }

    // 1. Bảng điều khiển + Danh sách món đồ chờ duyệt
    public async Task<IActionResult> Index()
    {
        ViewBag.TongNguoiDung = await _context.NguoiDung.CountAsync(u => u.VaiTroId == 2);
        ViewBag.TongMonDo = await _context.MonDo.CountAsync();
        ViewBag.MonChoDuyet = await _context.MonDo.CountAsync(m => m.TrangThai == "ChoDuyet");
        ViewBag.BaoCaoChoXuLy = await _context.BaoCaoViPham.CountAsync(b => b.TrangThai == "ChoXuLy");
        ViewBag.GiaoDichHoanTat = await _context.DeNghiTraoDoi.CountAsync(d => d.TrangThai == "HoanTat");

        var danhSachChoDuyet = await _context.MonDo
            .Include(m => m.NguoiDung)
            .Include(m => m.DanhMuc)
            .Where(m => m.TrangThai == "ChoDuyet")
            .OrderByDescending(m => m.MonDoId)
            .ToListAsync();

        return View(danhSachChoDuyet);
    }

    // 2. Duyệt hoặc từ chối món đồ
    [HttpPost]
    public async Task<IActionResult> XuLyDuyet(int id, string trangThai)
    {
        var monDo = await _context.MonDo.FindAsync(id);
        if (monDo != null && (trangThai == "DangHienThi" || trangThai == "TuChoi"))
        {
            monDo.TrangThai = trangThai;
            await _context.SaveChangesAsync();
            TempData["ThongBao"] = $"Đã cập nhật món '{monDo.TenMonDo}' sang trạng thái {trangThai}.";
        }
        return RedirectToAction(nameof(Index));
    }

    // 3. Quản lý danh mục
    public async Task<IActionResult> DanhMuc()
    {
        var danhMucs = await _context.DanhMuc
            .Include(d => d.DanhSachMonDo)
            .OrderBy(d => d.DanhMucId)
            .ToListAsync();
        return View(danhMucs);
    }

    [HttpPost]
    public async Task<IActionResult> ThemDanhMuc(string tenDanhMuc, string? moTa)
    {
        if (string.IsNullOrWhiteSpace(tenDanhMuc))
        {
            TempData["Loi"] = "Tên danh mục không được để trống.";
            return RedirectToAction(nameof(DanhMuc));
        }

        var tenChuan = tenDanhMuc.Trim();
        var daTonTai = await _context.DanhMuc.AnyAsync(d => d.TenDanhMuc == tenChuan);
        if (daTonTai)
        {
            TempData["Loi"] = "Tên danh mục này đã tồn tại.";
            return RedirectToAction(nameof(DanhMuc));
        }

        _context.DanhMuc.Add(new DanhMuc
        {
            TenDanhMuc = tenChuan,
            MoTa = moTa?.Trim(),
            TrangThai = true
        });
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Đã thêm danh mục mới.";
        return RedirectToAction(nameof(DanhMuc));
    }

    [HttpPost]
    public async Task<IActionResult> DoiTrangThaiDanhMuc(int id)
    {
        var dm = await _context.DanhMuc.FindAsync(id);
        if (dm != null)
        {
            dm.TrangThai = !dm.TrangThai;
            await _context.SaveChangesAsync();
            TempData["ThongBao"] = $"Đã cập nhật trạng thái danh mục '{dm.TenDanhMuc}'.";
        }
        return RedirectToAction(nameof(DanhMuc));
    }

    // 4. Quản lý người dùng (Khóa / Mở khóa tài khoản sinh viên)
    public async Task<IActionResult> NguoiDung()
    {
        var users = await _context.NguoiDung
            .Include(u => u.VaiTro)
            .Where(u => u.VaiTroId == 2)
            .OrderBy(u => u.UserId)
            .ToListAsync();
        return View(users);
    }

    [HttpPost]
    public async Task<IActionResult> KhoaMoTaiKhoan(int id)
    {
        var user = await _context.NguoiDung.FirstOrDefaultAsync(u => u.UserId == id && u.VaiTroId == 2);
        if (user != null)
        {
            user.TrangThai = !user.TrangThai;
            await _context.SaveChangesAsync();
            TempData["ThongBao"] = $"Đã cập nhật trạng thái tài khoản {user.HoTen}.";
        }
        return RedirectToAction(nameof(NguoiDung));
    }

    // 5. Quản lý báo cáo vi phạm
    public async Task<IActionResult> BaoCao()
    {
        var baoCaos = await _context.BaoCaoViPham
            .Include(b => b.NguoiBaoCao)
            .Include(b => b.MonDo)
            .OrderByDescending(b => b.BaoCaoId)
            .ToListAsync();
        return View(baoCaos);
    }

    [HttpPost]
    public async Task<IActionResult> XuLyBaoCao(int id, string trangThai, bool anMonDo = false)
    {
        var baoCao = await _context.BaoCaoViPham
            .Include(b => b.MonDo)
            .FirstOrDefaultAsync(b => b.BaoCaoId == id);

        if (baoCao != null && (trangThai == "DaXuLy" || trangThai == "TuChoi"))
        {
            baoCao.TrangThai = trangThai;

            // Nếu Admin chọn ẩn luôn món đồ vi phạm
            if (trangThai == "DaXuLy" && anMonDo && baoCao.MonDo != null)
            {
                baoCao.MonDo.TrangThai = "An";
            }

            await _context.SaveChangesAsync();
            TempData["ThongBao"] = "Đã cập nhật trạng thái báo cáo vi phạm.";
        }
        return RedirectToAction(nameof(BaoCao));
    }
}