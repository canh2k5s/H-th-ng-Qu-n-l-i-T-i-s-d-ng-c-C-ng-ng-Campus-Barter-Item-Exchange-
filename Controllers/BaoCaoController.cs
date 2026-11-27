using CampusBarter.Data;
using CampusBarter.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

[PhanQuyen(1)]
public class BaoCaoController : Controller
{
    private readonly CampusBarterContext _context;

    public BaoCaoController(CampusBarterContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? trangThai)
    {
        var query = _context.BaoCaoViPham
            .Include(b => b.NguoiBaoCao)
            .Include(b => b.NguoiBiBaoCao)
            .Include(b => b.MonDo)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            query = query.Where(b => b.TrangThai == trangThai);
        }

        ViewBag.TrangThai = trangThai;
        var danhSach = await query.OrderByDescending(b => b.NgayTao).ToListAsync();
        return View(danhSach);
    }

    [HttpPost]
    public async Task<IActionResult> XuLy(int id, string trangThai, bool khoaTaiKhoan = false, bool anMonDo = false)
    {
        var baoCao = await _context.BaoCaoViPham
            .Include(b => b.MonDo)
            .Include(b => b.NguoiBiBaoCao)
            .FirstOrDefaultAsync(b => b.BaoCaoId == id);

        if (baoCao != null && (trangThai == "DaXuLy" || trangThai == "TuChoi"))
        {
            baoCao.TrangThai = trangThai;

            if (trangThai == "DaXuLy" && khoaTaiKhoan && baoCao.NguoiBiBaoCao != null && baoCao.NguoiBiBaoCao.VaiTroId == 2)
            {
                baoCao.NguoiBiBaoCao.TrangThai = false;
            }

            if (trangThai == "DaXuLy" && anMonDo && baoCao.MonDo != null)
            {
                baoCao.MonDo.TrangThai = "An";
            }

            await _context.SaveChangesAsync();
            TempData["ThongBao"] = khoaTaiKhoan && trangThai == "DaXuLy"
                ? "Đã xử lý báo cáo và KHÓA tài khoản người dùng vi phạm."
                : "Đã cập nhật trạng thái báo cáo vi phạm.";
        }

        return RedirectToAction(nameof(Index));
    }
}