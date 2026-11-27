using CampusBarter.Data;
using CampusBarter.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CampusBarter.Controllers;

[PhanQuyen(1)]
public class AdminController : Controller
{
    private readonly CampusBarterContext _context;

    public AdminController(CampusBarterContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TongNguoiDung = await _context.NguoiDung.CountAsync(u => u.VaiTroId == 2);
        ViewBag.TongMonDo = await _context.MonDo.CountAsync();
        ViewBag.MonChoDuyet = await _context.MonDo.CountAsync(m => m.TrangThai == "ChoDuyet");
        ViewBag.BaoCaoChoXuLy = await _context.BaoCaoViPham.CountAsync(b => b.TrangThai == "ChoXuLy");
        ViewBag.GiaoDichHoanTat = await _context.DeNghiTraoDoi.CountAsync(d => d.TrangThai == "HoanTat");

        var thongKeDanhMuc = await _context.DanhMuc
            .Select(d => new
            {
                Ten = d.TenDanhMuc,
                SoLuong = d.DanhSachMonDo.Count
            })
            .ToListAsync();

        ViewBag.LabelsDanhMucJson = JsonSerializer.Serialize(thongKeDanhMuc.Select(x => x.Ten));
        ViewBag.DataDanhMucJson = JsonSerializer.Serialize(thongKeDanhMuc.Select(x => x.SoLuong));

        var soTraoDoi = await _context.MonDo.CountAsync(m => m.HinhThuc == "TraoDoi");
        var soChoTang = await _context.MonDo.CountAsync(m => m.HinhThuc == "ChoTang");
        ViewBag.DataHinhThucJson = JsonSerializer.Serialize(new[] { soTraoDoi, soChoTang });

        var danhSachChoDuyet = await _context.MonDo
            .Include(m => m.NguoiDung)
            .Include(m => m.DanhMuc)
            .Where(m => m.TrangThai == "ChoDuyet")
            .OrderByDescending(m => m.MonDoId)
            .ToListAsync();

        return View(danhSachChoDuyet);
    }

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
}