using CampusBarter.Data;
using CampusBarter.Filters;
using CampusBarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

public class MonDoController : Controller
{
    private readonly CampusBarterContext _context;
    private readonly IWebHostEnvironment _env;

    public MonDoController(CampusBarterContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [PhanQuyen(0)]
    public async Task<IActionResult> Index(int? danhMucId, string? hinhThuc, string? tuKhoa)
    {
        var truyVan = _context.MonDo
            .Include(m => m.DanhMuc)
            .Include(m => m.NguoiDung)
            .Where(m => m.TrangThai == "DangHienThi");

        if (danhMucId.HasValue && danhMucId.Value > 0)
            truyVan = truyVan.Where(m => m.DanhMucId == danhMucId.Value);

        if (!string.IsNullOrWhiteSpace(hinhThuc))
            truyVan = truyVan.Where(m => m.HinhThuc == hinhThuc);

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var kw = tuKhoa.Trim();
            truyVan = truyVan.Where(m => m.TenMonDo.Contains(kw) || (m.MoTa != null && m.MoTa.Contains(kw)));
        }

        ViewBag.DanhSachDanhMuc = await _context.DanhMuc.Where(d => d.TrangThai).OrderBy(d => d.TenDanhMuc).ToListAsync();
        ViewBag.DanhMucId = danhMucId;
        ViewBag.HinhThuc = hinhThuc;
        ViewBag.TuKhoa = tuKhoa;

        return View(await truyVan.OrderByDescending(m => m.MonDoId).ToListAsync());
    }

    [PhanQuyen(0)]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var monDo = await _context.MonDo
            .Include(m => m.DanhMuc)
            .Include(m => m.NguoiDung)
            .FirstOrDefaultAsync(m => m.MonDoId == id);

        if (monDo == null) return NotFound();

        var userId = HttpContext.Session.GetInt32("UserId");
        var vaiTroId = HttpContext.Session.GetInt32("VaiTroId");
        ViewBag.UserId = userId;
        ViewBag.VaiTroId = vaiTroId;

        if (userId != null && vaiTroId == 2 && userId != monDo.UserId)
        {
            ViewBag.MonDoCuaToi = await _context.MonDo
                .Where(m => m.UserId == userId && m.TrangThai == "DangHienThi")
                .OrderByDescending(m => m.MonDoId)
                .ToListAsync();
        }

        var danhGias = await _context.DanhGia.Where(d => d.NguoiDuocDanhGiaId == monDo.UserId).ToListAsync();
        ViewBag.SoDanhGia = danhGias.Count;
        ViewBag.DiemTrungBinh = danhGias.Count > 0 ? Math.Round(danhGias.Average(d => d.SoSao), 1) : 0;

        return View(monDo);
    }

    [PhanQuyen(2)]
    public async Task<IActionResult> CuaToi()
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var monCuaToi = await _context.MonDo
            .Include(m => m.DanhMuc)
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.MonDoId)
            .ToListAsync();

        return View(monCuaToi);
    }

    [PhanQuyen(2)]
    [HttpGet]
    public IActionResult TaoMoi()
    {
        return RedirectToAction(nameof(Create));
    }

    [PhanQuyen(2)]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.DanhSachDanhMuc = await _context.DanhMuc.Where(d => d.TrangThai).OrderBy(d => d.TenDanhMuc).ToListAsync();
        return View(new MonDo { PhanTramDoMoi = 90, HinhThuc = "TraoDoi", ViDo = 18.6590, KinhDo = 105.6956 });
    }

    [PhanQuyen(2)]
    [HttpPost]
    public async Task<IActionResult> Create(MonDo model, IFormFile? fileAnh)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        if (string.IsNullOrWhiteSpace(model.TenMonDo) || model.DanhMucId <= 0)
        {
            ViewBag.Loi = "Vui lòng nhập tên món đồ và chọn danh mục.";
            ViewBag.DanhSachDanhMuc = await _context.DanhMuc.Where(d => d.TrangThai).ToListAsync();
            return View(model);
        }

        string duongDanAnh = "/images/items/default.jpg";
        if (fileAnh != null && fileAnh.Length > 0)
        {
            var thuMuc = Path.Combine(_env.WebRootPath, "images", "items");
            Directory.CreateDirectory(thuMuc);
            var tenFile = $"{Guid.NewGuid():N}{Path.GetExtension(fileAnh.FileName)}";
            using var stream = new FileStream(Path.Combine(thuMuc, tenFile), FileMode.Create);
            await fileAnh.CopyToAsync(stream);
            duongDanAnh = $"/images/items/{tenFile}";
        }

        model.UserId = userId;
        model.HinhAnh = duongDanAnh;
        model.TrangThai = "ChoDuyet";

        _context.MonDo.Add(model);
        await _context.SaveChangesAsync();

        TempData["ThongBao"] = "Đăng món đồ thành công! Tin đăng đang chờ Quản trị viên duyệt.";
        return RedirectToAction(nameof(CuaToi));
    }

    [PhanQuyen(2)]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var monDo = await _context.MonDo.FirstOrDefaultAsync(m => m.MonDoId == id && m.UserId == userId);
        if (monDo == null) return NotFound();

        ViewBag.DanhSachDanhMuc = await _context.DanhMuc.Where(d => d.TrangThai).OrderBy(d => d.TenDanhMuc).ToListAsync();
        return View(monDo);
    }

    [PhanQuyen(2)]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, MonDo model, IFormFile? fileAnh)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var monDo = await _context.MonDo.FirstOrDefaultAsync(m => m.MonDoId == id && m.UserId == userId);
        if (monDo == null) return NotFound();

        if (monDo.TrangThai == "DangGiaoDich" || monDo.TrangThai == "DaTraoDoi" || monDo.TrangThai == "DaTang")
        {
            TempData["Loi"] = "Món đồ đang giao dịch hoặc đã hoàn tất nên không thể chỉnh sửa.";
            return RedirectToAction(nameof(CuaToi));
        }

        monDo.TenMonDo = model.TenMonDo.Trim();
        monDo.DanhMucId = model.DanhMucId;
        monDo.MoTa = model.MoTa?.Trim();
        monDo.TinhTrang = model.TinhTrang?.Trim();
        monDo.PhanTramDoMoi = model.PhanTramDoMoi;
        monDo.KhuVucGiaoNhan = model.KhuVucGiaoNhan?.Trim();
        monDo.ViDo = model.ViDo;
        monDo.KinhDo = model.KinhDo;
        monDo.HinhThuc = model.HinhThuc;

        if (fileAnh != null && fileAnh.Length > 0)
        {
            var thuMuc = Path.Combine(_env.WebRootPath, "images", "items");
            Directory.CreateDirectory(thuMuc);
            var tenFile = $"{Guid.NewGuid():N}{Path.GetExtension(fileAnh.FileName)}";
            using var stream = new FileStream(Path.Combine(thuMuc, tenFile), FileMode.Create);
            await fileAnh.CopyToAsync(stream);
            monDo.HinhAnh = $"/images/items/{tenFile}";
        }

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Cập nhật món đồ thành công.";
        return RedirectToAction(nameof(CuaToi));
    }

    [PhanQuyen(2)]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var monDo = await _context.MonDo
            .Include(m => m.DanhMuc)
            .FirstOrDefaultAsync(m => m.MonDoId == id && m.UserId == userId);
        if (monDo == null) return NotFound();
        return View(monDo);
    }

    [PhanQuyen(2)]
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var monDo = await _context.MonDo.FirstOrDefaultAsync(m => m.MonDoId == id && m.UserId == userId);
        if (monDo == null) return NotFound();

        try
        {
            _context.MonDo.Remove(monDo);
            await _context.SaveChangesAsync();
            TempData["ThongBao"] = "Đã xóa món đồ.";
        }
        catch
        {
            TempData["Loi"] = "Món đồ này đã gắn với lịch sử đề nghị trao đổi nên không thể xóa. Bạn có thể chuyển sang trạng thái Ẩn.";
        }

        return RedirectToAction(nameof(CuaToi));
    }

    [PhanQuyen(2)]
    [HttpPost]
    public async Task<IActionResult> DoiTrangThaiAn(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var monDo = await _context.MonDo.FirstOrDefaultAsync(m => m.MonDoId == id && m.UserId == userId);
        if (monDo != null && (monDo.TrangThai == "DangHienThi" || monDo.TrangThai == "An"))
        {
            monDo.TrangThai = monDo.TrangThai == "DangHienThi" ? "An" : "DangHienThi";
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(CuaToi));
    }
}