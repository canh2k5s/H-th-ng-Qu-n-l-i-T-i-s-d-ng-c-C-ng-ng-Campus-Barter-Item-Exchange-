using CampusBarter.Data;
using CampusBarter.Filters;
using CampusBarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

[PhanQuyen(2)]
public class TinNhanController : Controller
{
    private readonly CampusBarterContext _context;

    public TinNhanController(CampusBarterContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> PhongChat(int deNghiId)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var deNghi = await _context.DeNghiTraoDoi
            .Include(d => d.NguoiGui)
            .Include(d => d.NguoiNhan)
            .Include(d => d.MonDoNhan)
            .FirstOrDefaultAsync(d => d.DeNghiId == deNghiId && (d.NguoiGuiId == userId || d.NguoiNhanId == userId));

        if (deNghi == null) return NotFound();

        ViewBag.UserId = userId;
        return View(deNghi);
    }

    [HttpGet]
    public async Task<IActionResult> LayTinNhan(int deNghiId)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var hopLe = await _context.DeNghiTraoDoi
            .AnyAsync(d => d.DeNghiId == deNghiId && (d.NguoiGuiId == userId || d.NguoiNhanId == userId));
        if (!hopLe) return Forbid();

        var tinNhans = await _context.TinNhan
            .Include(t => t.NguoiGui)
            .Where(t => t.DeNghiId == deNghiId)
            .OrderBy(t => t.ThoiGian)
            .Select(t => new
            {
                t.TinNhanId,
                t.NoiDung,
                ThoiGian = t.ThoiGian.ToString("HH:mm dd/MM"),
                TenNguoiGui = t.NguoiGui != null ? t.NguoiGui.HoTen : "",
                LaCuaToi = t.NguoiGuiId == userId
            })
            .ToListAsync();

        return Json(tinNhans);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> GuiTinNhan(int deNghiId, string noiDung)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        if (string.IsNullOrWhiteSpace(noiDung)) return BadRequest();

        var hopLe = await _context.DeNghiTraoDoi
            .AnyAsync(d => d.DeNghiId == deNghiId && (d.NguoiGuiId == userId || d.NguoiNhanId == userId));
        if (!hopLe) return Forbid();

        _context.TinNhan.Add(new TinNhan
        {
            DeNghiId = deNghiId,
            NguoiGuiId = userId,
            NoiDung = noiDung.Trim(),
            ThoiGian = DateTime.Now
        });

        await _context.SaveChangesAsync();
        return Ok();
    }
}