using CampusBarter.Data;
using CampusBarter.Filters;
using CampusBarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

[PhanQuyen(1)]
public class DanhMucController : Controller
{
    private readonly CampusBarterContext _context;

    public DanhMucController(CampusBarterContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var danhSach = await _context.DanhMuc
            .Include(d => d.DanhSachMonDo)
            .OrderBy(d => d.DanhMucId)
            .ToListAsync();
        return View(danhSach);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new DanhMuc { TrangThai = true });
    }

    [HttpPost]
    public async Task<IActionResult> Create(DanhMuc model)
    {
        if (string.IsNullOrWhiteSpace(model.TenDanhMuc))
        {
            ViewBag.Loi = "Tên danh mục không được để trống.";
            return View(model);
        }

        var tenChuan = model.TenDanhMuc.Trim();
        if (await _context.DanhMuc.AnyAsync(d => d.TenDanhMuc == tenChuan))
        {
            ViewBag.Loi = "Tên danh mục này đã tồn tại.";
            return View(model);
        }

        model.TenDanhMuc = tenChuan;
        model.MoTa = model.MoTa?.Trim();

        _context.DanhMuc.Add(model);
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Thêm danh mục thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var dm = await _context.DanhMuc.FindAsync(id);
        if (dm == null) return NotFound();
        return View(dm);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, DanhMuc model)
    {
        var dm = await _context.DanhMuc.FindAsync(id);
        if (dm == null) return NotFound();

        if (string.IsNullOrWhiteSpace(model.TenDanhMuc))
        {
            ViewBag.Loi = "Tên danh mục không được để trống.";
            return View(model);
        }

        var tenChuan = model.TenDanhMuc.Trim();
        if (await _context.DanhMuc.AnyAsync(d => d.TenDanhMuc == tenChuan && d.DanhMucId != id))
        {
            ViewBag.Loi = "Tên danh mục này đã tồn tại.";
            return View(model);
        }

        dm.TenDanhMuc = tenChuan;
        dm.MoTa = model.MoTa?.Trim();
        dm.TrangThai = model.TrangThai;

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Cập nhật danh mục thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var dm = await _context.DanhMuc
            .Include(d => d.DanhSachMonDo)
            .FirstOrDefaultAsync(d => d.DanhMucId == id);
        if (dm == null) return NotFound();
        return View(dm);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dm = await _context.DanhMuc
            .Include(d => d.DanhSachMonDo)
            .FirstOrDefaultAsync(d => d.DanhMucId == id);

        if (dm == null) return NotFound();

        if (dm.DanhSachMonDo.Any())
        {
            TempData["Loi"] = "Không thể xóa danh mục đang có món đồ sử dụng. Hãy chuyển sang Tạm ẩn.";
            return RedirectToAction(nameof(Index));
        }

        _context.DanhMuc.Remove(dm);
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Đã xóa danh mục.";
        return RedirectToAction(nameof(Index));
    }
}