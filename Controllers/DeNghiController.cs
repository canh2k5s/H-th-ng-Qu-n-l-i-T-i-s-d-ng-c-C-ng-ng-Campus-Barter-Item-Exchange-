using CampusBarter.Data;
using CampusBarter.Filters;
using CampusBarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CampusBarter.Controllers;

[PhanQuyen(2)]
public class DeNghiController : Controller
{
    private readonly CampusBarterContext _context;
    private readonly IWebHostEnvironment _env;

    public DeNghiController(CampusBarterContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        var deNghiNhan = await _context.DeNghiTraoDoi
            .Include(d => d.NguoiGui)
            .Include(d => d.MonDoNhan)
            .Include(d => d.DanhSachChiTiet)
                .ThenInclude(ct => ct.MonDo)
            .Where(d => d.NguoiNhanId == userId)
            .OrderByDescending(d => d.NgayTao)
            .ToListAsync();

        var deNghiGui = await _context.DeNghiTraoDoi
            .Include(d => d.NguoiNhan)
            .Include(d => d.MonDoNhan)
            .Include(d => d.DanhSachChiTiet)
                .ThenInclude(ct => ct.MonDo)
            .Where(d => d.NguoiGuiId == userId)
            .OrderByDescending(d => d.NgayTao)
            .ToListAsync();

        var daDanhGiaIds = await _context.DanhGia
            .Where(g => g.NguoiDanhGiaId == userId)
            .Select(g => g.DeNghiId)
            .ToListAsync();

        ViewBag.DeNghiNhan = deNghiNhan;
        ViewBag.DeNghiGui = deNghiGui;
        ViewBag.DaDanhGiaIds = daDanhGiaIds;

        return View();
    }

    public async Task<IActionResult> LichSu(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        var deNghi = await _context.DeNghiTraoDoi
            .Include(d => d.NguoiGui)
            .Include(d => d.NguoiNhan)
            .Include(d => d.MonDoNhan)
            .Include(d => d.DanhSachChiTiet)
                .ThenInclude(ct => ct.MonDo)
            .Include(d => d.DanhSachLichSu)
                .ThenInclude(ls => ls.NguoiThucHien)
            .FirstOrDefaultAsync(d => d.DeNghiId == id &&
                                      (d.NguoiGuiId == userId || d.NguoiNhanId == userId));

        if (deNghi == null) return NotFound();

        return View(deNghi);
    }

    [HttpPost]
    public async Task<IActionResult> TaoDeNghi(int monDoNhanId, List<int>? monDoDuaRaIds, decimal tienBuThem = 0, string? loiNhan = null)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        var monDoNhan = await _context.MonDo.FirstOrDefaultAsync(m => m.MonDoId == monDoNhanId);
        if (monDoNhan == null || monDoNhan.TrangThai != "DangHienThi")
        {
            TempData["Loi"] = "Món đồ này hiện không khả dụng để giao dịch.";
            return RedirectToAction("ChiTiet", "MonDo", new { id = monDoNhanId });
        }

        if (monDoNhan.UserId == userId)
        {
            TempData["Loi"] = "Bạn không thể tự gửi đề nghị cho món đồ của chính mình.";
            return RedirectToAction("ChiTiet", "MonDo", new { id = monDoNhanId });
        }

        var loaiDeNghi = monDoNhan.HinhThuc == "ChoTang" ? "NhanTang" : "TraoDoi";
        var danhSachChon = (monDoDuaRaIds ?? new List<int>()).Distinct().ToList();

        if (loaiDeNghi == "TraoDoi")
        {
            if (danhSachChon.Count == 0 || danhSachChon.Count > 2)
            {
                TempData["Loi"] = "Đề nghị trao đổi phải chọn từ 1 đến tối đa 2 món đồ của bạn.";
                return RedirectToAction("ChiTiet", "MonDo", new { id = monDoNhanId });
            }

            var soMonHopLe = await _context.MonDo.CountAsync(m =>
                danhSachChon.Contains(m.MonDoId) &&
                m.UserId == userId &&
                m.TrangThai == "DangHienThi");

            if (soMonHopLe != danhSachChon.Count)
            {
                TempData["Loi"] = "Món đồ đưa ra không hợp lệ hoặc không thuộc quyền sở hữu của bạn.";
                return RedirectToAction("ChiTiet", "MonDo", new { id = monDoNhanId });
            }
        }

        var tienBuHopLe = loaiDeNghi == "TraoDoi" ? Math.Max(0, tienBuThem) : 0;

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var deNghi = new DeNghiTraoDoi
            {
                NguoiGuiId = userId,
                NguoiNhanId = monDoNhan.UserId,
                MonDoNhanId = monDoNhan.MonDoId,
                LoaiDeNghi = loaiDeNghi,
                TienBuThem = tienBuHopLe,
                LoiNhan = loiNhan?.Trim(),
                TrangThai = "ChoPhanHoi",
                NgayTao = DateTime.Now
            };

            _context.DeNghiTraoDoi.Add(deNghi);
            await _context.SaveChangesAsync();

            if (loaiDeNghi == "TraoDoi")
            {
                foreach (var monId in danhSachChon)
                {
                    _context.ChiTietDeNghi.Add(new ChiTietDeNghi
                    {
                        DeNghiId = deNghi.DeNghiId,
                        MonDoId = monId
                    });
                }
                await _context.SaveChangesAsync();
            }

            _context.LichSuTrangThai.Add(new LichSuTrangThai
            {
                DeNghiId = deNghi.DeNghiId,
                TrangThaiCu = null,
                TrangThaiMoi = "ChoPhanHoi",
                NguoiThucHienId = userId,
                GhiChu = loaiDeNghi == "TraoDoi"
                    ? $"Tạo đề nghị trao đổi{(tienBuHopLe > 0 ? $" (đề xuất bù {tienBuHopLe:N0}đ)" : "")}"
                    : "Tạo đề nghị nhận tặng",
                ThoiGian = DateTime.Now
            });
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            TempData["ThongBao"] = "Gửi đề nghị thành công!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            TempData["Loi"] = "Không thể gửi đề nghị: " + (ex.InnerException?.Message ?? ex.Message);
            return RedirectToAction("ChiTiet", "MonDo", new { id = monDoNhanId });
        }
    }

    // Thương lượng / Trả giá tiền bù thêm
    [HttpPost]
    public async Task<IActionResult> TraGiaLai(int deNghiId, decimal tienBuThemMoi, string? loiNhan)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var deNghi = await _context.DeNghiTraoDoi
            .FirstOrDefaultAsync(d => d.DeNghiId == deNghiId && (d.NguoiGuiId == userId || d.NguoiNhanId == userId));

        if (deNghi == null || deNghi.TrangThai != "ChoPhanHoi" || deNghi.LoaiDeNghi != "TraoDoi")
        {
            TempData["Loi"] = "Không thể thương lượng giá cho đề nghị này.";
            return RedirectToAction(nameof(Index));
        }

        var giaCu = deNghi.TienBuThem;
        deNghi.TienBuThem = Math.Max(0, tienBuThemMoi);
        if (!string.IsNullOrWhiteSpace(loiNhan))
        {
            deNghi.LoiNhan = loiNhan.Trim();
        }

        _context.LichSuTrangThai.Add(new LichSuTrangThai
        {
            DeNghiId = deNghi.DeNghiId,
            TrangThaiCu = "ChoPhanHoi",
            TrangThaiMoi = "ChoPhanHoi",
            NguoiThucHienId = userId,
            GhiChu = $"Thương lượng tiền bù: {giaCu:N0}đ -> {deNghi.TienBuThem:N0}đ",
            ThoiGian = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Đã gửi mức thương lượng tiền bù mới!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ChapNhan(int deNghiId)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.usp_ChapNhanDeNghi @DeNghiId = {0}, @NguoiThucHienId = {1}",
                deNghiId, userId);

            TempData["ThongBao"] = "Đã chấp nhận đề nghị và khóa trạng thái món đồ để tiến hành giao nhận.";
        }
        catch (SqlException ex)
        {
            TempData["Loi"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> TuChoi(int deNghiId)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        var deNghi = await _context.DeNghiTraoDoi
            .FirstOrDefaultAsync(d => d.DeNghiId == deNghiId && d.NguoiNhanId == userId);

        if (deNghi == null || deNghi.TrangThai != "ChoPhanHoi")
        {
            TempData["Loi"] = "Không thể từ chối đề nghị này.";
            return RedirectToAction(nameof(Index));
        }

        deNghi.TrangThai = "TuChoi";
        _context.LichSuTrangThai.Add(new LichSuTrangThai
        {
            DeNghiId = deNghi.DeNghiId,
            TrangThaiCu = "ChoPhanHoi",
            TrangThaiMoi = "TuChoi",
            NguoiThucHienId = userId,
            GhiChu = "Người nhận từ chối đề nghị",
            ThoiGian = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Đã từ chối đề nghị.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Huy(int deNghiId)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        var deNghi = await _context.DeNghiTraoDoi
            .FirstOrDefaultAsync(d => d.DeNghiId == deNghiId && d.NguoiGuiId == userId);

        if (deNghi == null || deNghi.TrangThai != "ChoPhanHoi")
        {
            TempData["Loi"] = "Chỉ có thể hủy đề nghị khi đang chờ phản hồi.";
            return RedirectToAction(nameof(Index));
        }

        deNghi.TrangThai = "DaHuy";
        _context.LichSuTrangThai.Add(new LichSuTrangThai
        {
            DeNghiId = deNghi.DeNghiId,
            TrangThaiCu = "ChoPhanHoi",
            TrangThaiMoi = "DaHuy",
            NguoiThucHienId = userId,
            GhiChu = "Người gửi hủy đề nghị",
            ThoiGian = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Đã hủy đề nghị.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> HoanTat(int deNghiId)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        var deNghi = await _context.DeNghiTraoDoi
            .Include(d => d.MonDoNhan)
            .Include(d => d.DanhSachChiTiet)
                .ThenInclude(ct => ct.MonDo)
            .FirstOrDefaultAsync(d => d.DeNghiId == deNghiId &&
                                      (d.NguoiNhanId == userId || d.NguoiGuiId == userId));

        if (deNghi == null || (deNghi.TrangThai != "DaChapNhan" && deNghi.TrangThai != "DangChoXacNhan"))
        {
            TempData["Loi"] = "Đề nghị chưa được chấp nhận nên không thể hoàn tất.";
            return RedirectToAction(nameof(Index));
        }

        var trangThaiCu = deNghi.TrangThai;
        deNghi.TrangThai = "HoanTat";

        if (deNghi.MonDoNhan != null)
        {
            deNghi.MonDoNhan.TrangThai = deNghi.LoaiDeNghi == "NhanTang" ? "DaTang" : "DaTraoDoi";
        }

        foreach (var ct in deNghi.DanhSachChiTiet)
        {
            if (ct.MonDo != null)
            {
                ct.MonDo.TrangThai = "DaTraoDoi";
            }
        }

        _context.LichSuTrangThai.Add(new LichSuTrangThai
        {
            DeNghiId = deNghi.DeNghiId,
            TrangThaiCu = trangThaiCu,
            TrangThaiMoi = "HoanTat",
            NguoiThucHienId = userId,
            GhiChu = "Xác nhận hoàn tất giao nhận",
            ThoiGian = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Giao dịch đã hoàn tất! Bạn có thể đánh giá đối tác ngay bên dưới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DanhGia(int deNghiId, int soSao, string? nhanXet)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        var deNghi = await _context.DeNghiTraoDoi.FirstOrDefaultAsync(d => d.DeNghiId == deNghiId);
        if (deNghi == null || deNghi.TrangThai != "HoanTat")
        {
            TempData["Loi"] = "Chỉ được đánh giá sau khi giao dịch đã hoàn tất.";
            return RedirectToAction(nameof(Index));
        }

        if (deNghi.NguoiGuiId != userId && deNghi.NguoiNhanId != userId)
        {
            TempData["Loi"] = "Bạn không thuộc giao dịch này.";
            return RedirectToAction(nameof(Index));
        }

        var daDanhGia = await _context.DanhGia.AnyAsync(g => g.DeNghiId == deNghiId && g.NguoiDanhGiaId == userId);
        if (daDanhGia)
        {
            TempData["Loi"] = "Bạn đã đánh giá giao dịch này rồi.";
            return RedirectToAction(nameof(Index));
        }

        var doiTacId = deNghi.NguoiGuiId == userId ? deNghi.NguoiNhanId : deNghi.NguoiGuiId;
        var saoHopLe = Math.Clamp(soSao, 1, 5);

        _context.DanhGia.Add(new DanhGia
        {
            DeNghiId = deNghiId,
            NguoiDanhGiaId = userId,
            NguoiDuocDanhGiaId = doiTacId,
            SoSao = saoHopLe,
            NhanXet = nhanXet?.Trim(),
            NgayTao = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Cảm ơn bạn đã gửi đánh giá!";
        return RedirectToAction(nameof(Index));
    }

    // Báo cáo món đồ vi phạm
    [HttpPost]
    public async Task<IActionResult> BaoCao(int? monDoId, string lyDo, IFormFile? fileBangChung)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        if (string.IsNullOrWhiteSpace(lyDo))
        {
            TempData["Loi"] = "Vui lòng nhập lý do báo cáo.";
            return monDoId.HasValue
                ? RedirectToAction("ChiTiet", "MonDo", new { id = monDoId.Value })
                : RedirectToAction("Index", "MonDo");
        }

        string? duongDanBangChung = await LuuAnhBangChungAsync(fileBangChung);

        _context.BaoCaoViPham.Add(new BaoCaoViPham
        {
            NguoiBaoCaoId = userId,
            MonDoId = monDoId,
            LyDo = lyDo.Trim(),
            AnhBangChung = duongDanBangChung,
            TrangThai = "ChoXuLy",
            NgayTao = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Đã gửi báo cáo vi phạm tới Quản trị viên.";

        return monDoId.HasValue
            ? RedirectToAction("ChiTiet", "MonDo", new { id = monDoId.Value })
            : RedirectToAction("Index", "MonDo");
    }

    // Báo cáo người dùng vi phạm kèm ảnh bằng chứng từ trang cá nhân
    [HttpPost]
    public async Task<IActionResult> BaoCaoNguoiDung(int nguoiBiBaoCaoId, string lyDo, IFormFile? fileBangChung)
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;

        if (nguoiBiBaoCaoId == userId)
        {
            TempData["Loi"] = "Bạn không thể tự báo cáo chính mình.";
            return RedirectToAction("ThongTin", "TaiKhoan", new { id = nguoiBiBaoCaoId });
        }

        if (string.IsNullOrWhiteSpace(lyDo))
        {
            TempData["Loi"] = "Vui lòng nhập rõ lý do và nguyên nhân báo cáo.";
            return RedirectToAction("ThongTin", "TaiKhoan", new { id = nguoiBiBaoCaoId });
        }

        string? duongDanBangChung = await LuuAnhBangChungAsync(fileBangChung);

        _context.BaoCaoViPham.Add(new BaoCaoViPham
        {
            NguoiBaoCaoId = userId,
            NguoiBiBaoCaoId = nguoiBiBaoCaoId,
            LyDo = lyDo.Trim(),
            AnhBangChung = duongDanBangChung,
            TrangThai = "ChoXuLy",
            NgayTao = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["ThongBao"] = "Đã gửi báo cáo kèm bằng chứng tới Quản trị viên để xem xét.";
        return RedirectToAction("ThongTin", "TaiKhoan", new { id = nguoiBiBaoCaoId });
    }

    private async Task<string?> LuuAnhBangChungAsync(IFormFile? fileBangChung)
    {
        if (fileBangChung == null || fileBangChung.Length == 0) return null;

        var thuMuc = Path.Combine(_env.WebRootPath, "images", "reports");
        Directory.CreateDirectory(thuMuc);
        var tenFile = $"{Guid.NewGuid():N}{Path.GetExtension(fileBangChung.FileName)}";
        using var stream = new FileStream(Path.Combine(thuMuc, tenFile), FileMode.Create);
        await fileBangChung.CopyToAsync(stream);
        return $"/images/reports/{tenFile}";
    }
}