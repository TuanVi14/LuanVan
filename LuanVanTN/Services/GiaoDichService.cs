using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Helpers;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class GiaoDichService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;
    private readonly UploadOptions _uploadOptions;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<GiaoDichService> _logger;

    public GiaoDichService(QuanLyTaiChinhDbContext dbContext, IWebHostEnvironment environment, IOptions<UploadOptions> uploadOptions, IServiceScopeFactory scopeFactory, ILogger<GiaoDichService> logger)
    {
        _dbContext = dbContext;
        _environment = environment;
        _uploadOptions = uploadOptions.Value;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task<PagedResult<GiaoDichListItemViewModel>> GetListAsync(int userId, GiaoDichFilterViewModel filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 5, 50);

        var query = _dbContext.Giaodiches
            .Include(x => x.Taikhoan)
            .Include(x => x.Taikhoannhan)
            .Include(x => x.Danhmuc)
            .Include(x => x.GiaodichNhantus)
                .ThenInclude(x => x.Nhantu)
            .Where(x => x.Nguoidungid == userId);

        if (filter.TuNgay.HasValue)
        {
            query = query.Where(x => x.Ngaygiaodich >= filter.TuNgay.Value);
        }

        if (filter.DenNgay.HasValue)
        {
            query = query.Where(x => x.Ngaygiaodich <= filter.DenNgay.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.LoaiGiaoDich))
        {
            query = query.Where(x => x.Loaigiaodich == filter.LoaiGiaoDich);
        }

        if (filter.TaiKhoanId.HasValue)
        {
            query = query.Where(x => x.Taikhoanid == filter.TaiKhoanId.Value);
        }

        if (filter.DanhMucId.HasValue)
        {
            query = query.Where(x => x.Danhmucid == filter.DanhMucId.Value);
        }

        if (filter.NhanTuId.HasValue)
        {
            query = query.Where(x => x.GiaodichNhantus.Any(t => t.Nhantuid == filter.NhanTuId.Value && t.Nhantu.Nguoidungid == userId));
        }

        if (!string.IsNullOrWhiteSpace(filter.TuKhoa))
        {
            var keyword = filter.TuKhoa.Trim().ToLower();
            query = query.Where(x => (x.Mota != null && x.Mota.ToLower().Contains(keyword)) ||
                                     (x.Ghichu != null && x.Ghichu.ToLower().Contains(keyword)));
        }

        var totalItems = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.Ngaygiaodich)
            .ThenByDescending(x => x.Giogiaodich)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new GiaoDichListItemViewModel
            {
                Giaodichid = x.Giaodichid,
                Ngaygiaodich = x.Ngaygiaodich,
                Giogiaodich = x.Giogiaodich,
                Loaigiaodich = x.Loaigiaodich,
                Sotien = x.Sotien,
                Mota = x.Mota,
                Tentaikhoan = x.Taikhoan.Tentaikhoan,
                Tentaikhoannhan = x.Taikhoannhan != null ? x.Taikhoannhan.Tentaikhoan : null,
                Tendanhmuc = x.Danhmuc.Tendanhmuc,
                NhanTus = x.GiaodichNhantus
                    .Where(t => t.Nhantu.Nguoidungid == userId)
                    .Select(t => t.Nhantu.Tennhantu)
                    .ToList()
            })
            .ToListAsync();

        return new PagedResult<GiaoDichListItemViewModel>(items, totalItems, filter.Page, filter.PageSize);
    }

    public Task<Giaodich?> GetAsync(long id, int userId)
    {
        return _dbContext.Giaodiches
            .Include(x => x.Taikhoan)
            .Include(x => x.Taikhoannhan)
            .Include(x => x.Danhmuc)
            .Include(x => x.GiaodichNhantus)
                .ThenInclude(x => x.Nhantu)
            .Include(x => x.Filedinhkems)
            .FirstOrDefaultAsync(x => x.Giaodichid == id && x.Nguoidungid == userId);
    }

    public async Task<Giaodich> CreateAsync(int userId, GiaoDichFormViewModel model)
    {
        await ValidateTransactionAsync(userId, model);
        var savedFiles = new List<string>();
        await using var dbTransaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var transaction = new Giaodich
            {
                Nguoidungid = userId,
                Taikhoanid = model.Taikhoanid,
                Taikhoannhanid = model.Taikhoannhanid,
                Danhmucid = model.Danhmucid,
                Loaigiaodich = model.Loaigiaodich,
                Sotien = model.Sotien,
                Ngaygiaodich = model.Ngaygiaodich,
                Giogiaodich = model.Giogiaodich,
                Mota = model.Mota,
                Hinhthucthanhtoan = model.Hinhthucthanhtoan,
                Vitri = model.Vitri,
                Ghichu = model.Ghichu,
                Nguondulieu = AppConstants.GiaoDich.NguonThuCong,
                Ngaytao = DateTime.Now,
                Ngaycapnhat = DateTime.Now
            };

            _dbContext.Giaodiches.Add(transaction);
            await _dbContext.SaveChangesAsync();
            await SyncTagsAsync(userId, transaction.Giaodichid, model.Nhantuids, model.NhanTuMoi);
            await SaveFilesAsync(userId, transaction.Giaodichid, model.Files, savedFiles);
            await _dbContext.SaveChangesAsync();
            await dbTransaction.CommitAsync();
            RunAnomalyDetectionInBackground(userId, transaction.Giaodichid);
            return transaction;
        }
        catch
        {
            DeleteSavedFiles(savedFiles);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int userId, GiaoDichFormViewModel model)
    {
        if (model.Giaodichid is null)
        {
            return false;
        }

        await ValidateTransactionAsync(userId, model);
        var savedFiles = new List<string>();
        await using var dbTransaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var transaction = await _dbContext.Giaodiches.FirstOrDefaultAsync(x => x.Giaodichid == model.Giaodichid && x.Nguoidungid == userId);
            if (transaction == null)
            {
                return false;
            }

            transaction.Taikhoanid = model.Taikhoanid;
            transaction.Taikhoannhanid = model.Taikhoannhanid;
            transaction.Danhmucid = model.Danhmucid;
            transaction.Loaigiaodich = model.Loaigiaodich;
            transaction.Sotien = model.Sotien;
            transaction.Ngaygiaodich = model.Ngaygiaodich;
            transaction.Giogiaodich = model.Giogiaodich;
            transaction.Mota = model.Mota;
            transaction.Hinhthucthanhtoan = model.Hinhthucthanhtoan;
            transaction.Vitri = model.Vitri;
            transaction.Ghichu = model.Ghichu;
            transaction.Ngaycapnhat = DateTime.Now;

            await SyncTagsAsync(userId, transaction.Giaodichid, model.Nhantuids, model.NhanTuMoi);
            await SaveFilesAsync(userId, transaction.Giaodichid, model.Files, savedFiles);
            await _dbContext.SaveChangesAsync();
            await dbTransaction.CommitAsync();
            RunAnomalyDetectionInBackground(userId, transaction.Giaodichid);
            return true;
        }
        catch
        {
            DeleteSavedFiles(savedFiles);
            throw;
        }
    }

    private void RunAnomalyDetectionInBackground(int userId, long transactionId)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var anomalyService = scope.ServiceProvider.GetRequiredService<AnomalyDetectionService>();
                await anomalyService.AnalyzeTransactionAsync(userId, transactionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Anomaly detection failed for transaction {TransactionId}.", transactionId);
            }
        });
    }

    public async Task<bool> DeleteAsync(long id, int userId)
    {
        var transaction = await _dbContext.Giaodiches.FirstOrDefaultAsync(x => x.Giaodichid == id && x.Nguoidungid == userId);
        if (transaction == null)
        {
            return false;
        }

        _dbContext.Giaodiches.Remove(transaction);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    private async Task ValidateTransactionAsync(int userId, GiaoDichFormViewModel model)
    {
        if (!AppConstants.GiaoDich.AllTypes.Contains(model.Loaigiaodich))
        {
            throw new ArgumentOutOfRangeException(nameof(model.Loaigiaodich), model.Loaigiaodich, "LoaiGiaoDich khong khop CHECK constraint.");
        }

        var ownsAccount = await _dbContext.Taikhoans.AnyAsync(x => x.Taikhoanid == model.Taikhoanid && x.Nguoidungid == userId && x.Trangthai);
        if (!ownsAccount)
        {
            throw new InvalidOperationException("Tài khoản không hợp lệ.");
        }

        var validCategory = await _dbContext.Danhmucs.AnyAsync(x => x.Danhmucid == model.Danhmucid && (x.Nguoidungid == userId || x.Nguoidungid == null) && x.Trangthai);
        if (!validCategory)
        {
            throw new InvalidOperationException("Danh mục không hợp lệ.");
        }

        if (model.Loaigiaodich == AppConstants.GiaoDich.ChuyenKhoan)
        {
            if (!model.Taikhoannhanid.HasValue || model.Taikhoannhanid.Value == model.Taikhoanid)
            {
                throw new InvalidOperationException("Chuyển khoản cần tài khoản nhận khác tài khoản nguồn.");
            }

            var ownsTarget = await _dbContext.Taikhoans.AnyAsync(x => x.Taikhoanid == model.Taikhoannhanid && x.Nguoidungid == userId && x.Trangthai);
            if (!ownsTarget)
            {
                throw new InvalidOperationException("Tài khoản nhận không hợp lệ.");
            }
        }
    }

    private static void DeleteSavedFiles(IEnumerable<string> savedFiles)
    {
        foreach (var savedFile in savedFiles)
        {
            if (File.Exists(savedFile))
            {
                File.Delete(savedFile);
            }
        }
    }

    public Task<List<Nhantu>> GetTagsAsync(int userId)
    {
        return _dbContext.Nhantus
            .Where(x => x.Nguoidungid == userId)
            .OrderBy(x => x.Tennhantu)
            .ToListAsync();
    }

    public async Task<Nhantu> CreateTagAsync(int userId, string tagName)
    {
        var normalizedName = NormalizeTagName(tagName);
        var existing = await _dbContext.Nhantus.FirstOrDefaultAsync(x => x.Nguoidungid == userId && x.Tennhantu.ToLower() == normalizedName.ToLower());
        if (existing != null)
        {
            return existing;
        }

        var tag = new Nhantu
        {
            Nguoidungid = userId,
            Tennhantu = normalizedName,
            Ngaytao = DateTime.Now
        };
        _dbContext.Nhantus.Add(tag);
        await _dbContext.SaveChangesAsync();
        return tag;
    }

    public async Task<Filedinhkem?> GetAttachmentAsync(int userId, int fileId)
    {
        return await _dbContext.Filedinhkems
            .FirstOrDefaultAsync(x => x.Fileid == fileId && x.Nguoidungid == userId);
    }

    public async Task<bool> DeleteAttachmentAsync(int userId, int fileId)
    {
        var file = await GetAttachmentAsync(userId, fileId);
        if (file == null)
        {
            return false;
        }

        var physicalPath = GetPhysicalPath(file.Duongdanluutru);
        _dbContext.Filedinhkems.Remove(file);
        await _dbContext.SaveChangesAsync();

        if (File.Exists(physicalPath))
        {
            File.Delete(physicalPath);
        }

        return true;
    }

    public string GetPhysicalPath(string storagePath)
    {
        var root = Path.GetFullPath(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"));
        var relativePath = storagePath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
        var physicalPath = Path.GetFullPath(Path.Combine(root, relativePath));
        if (!physicalPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Duong dan file khong hop le.");
        }

        return physicalPath;
    }

    private async Task SyncTagsAsync(int userId, long transactionId, IEnumerable<int> selectedTagIds, string? newTagNames)
    {
        var tagIds = selectedTagIds.Distinct().ToHashSet();
        foreach (var tagName in SplitTagNames(newTagNames))
        {
            var tag = await CreateTagAsync(userId, tagName);
            tagIds.Add(tag.Nhantuid);
        }

        var validTagIds = await _dbContext.Nhantus
            .Where(x => x.Nguoidungid == userId && tagIds.Contains(x.Nhantuid))
            .Select(x => x.Nhantuid)
            .ToListAsync();

        var existingLinks = await _dbContext.GiaodichNhantus
            .Where(x => x.Giaodichid == transactionId)
            .ToListAsync();

        _dbContext.GiaodichNhantus.RemoveRange(existingLinks.Where(x => !validTagIds.Contains(x.Nhantuid)));

        var existingTagIds = existingLinks.Select(x => x.Nhantuid).ToHashSet();
        foreach (var tagId in validTagIds.Where(x => !existingTagIds.Contains(x)))
        {
            _dbContext.GiaodichNhantus.Add(new GiaodichNhantu
            {
                Giaodichid = transactionId,
                Nhantuid = tagId,
                Ngaygan = DateTime.Now
            });
        }
    }

    private async Task SaveFilesAsync(int userId, long transactionId, IFormFileCollection? files, List<string> savedFiles)
    {
        if (files == null || files.Count == 0)
        {
            return;
        }

        var root = Path.GetFullPath(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"));
        var targetDirectory = Path.GetFullPath(Path.Combine(root, "uploads", "giaodich", userId.ToString(), transactionId.ToString()));
        if (!targetDirectory.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Thu muc upload khong hop le.");
        }

        Directory.CreateDirectory(targetDirectory);

        try
        {
            foreach (var file in files.Where(x => x.Length > 0))
            {
                ValidateFile(file);
                var safeOriginalName = FileUploadHelper.GetSafeOriginalFileName(file.FileName);
                var safeFileName = FileUploadHelper.BuildSafeFileName(safeOriginalName);
                var physicalPath = Path.GetFullPath(Path.Combine(targetDirectory, safeFileName));
                if (!physicalPath.StartsWith(targetDirectory, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Ten file khong hop le.");
                }

                await using (var stream = File.Create(physicalPath))
                {
                    await file.CopyToAsync(stream);
                }

                savedFiles.Add(physicalPath);
                var storagePath = $"uploads/giaodich/{userId}/{transactionId}/{safeFileName}";
                _dbContext.Filedinhkems.Add(new Filedinhkem
                {
                    Giaodichid = transactionId,
                    Nguoidungid = userId,
                    Tenfile = safeFileName,
                    Tenfilegoc = safeOriginalName,
                    Loaifile = file.ContentType,
                    Kichthuoc = checked((int)file.Length),
                    Duongdanluutru = storagePath,
                    Isxulyocr = false,
                    Ngaytao = DateTime.Now
                });
            }
        }
        catch
        {
            foreach (var savedFile in savedFiles)
            {
                if (File.Exists(savedFile))
                {
                    File.Delete(savedFile);
                }
            }

            throw;
        }
    }

    private void ValidateFile(IFormFile file)
    {
        if (file.Length > _uploadOptions.MaxFileSizeBytes)
        {
            throw new InvalidOperationException($"File {file.FileName} vuot qua dung luong cho phep.");
        }

        var extension = Path.GetExtension(Path.GetFileName(file.FileName)).ToLowerInvariant();
        if (!_uploadOptions.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase) ||
            !_uploadOptions.AllowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"File {file.FileName} khong dung dinh dang cho phep.");
        }
    }

    private static IEnumerable<string> SplitTagNames(string? tagNames)
    {
        return (tagNames ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(NormalizeTagName)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase);
    }

    private static string NormalizeTagName(string tagName)
    {
        var normalizedName = tagName.Trim();
        if (normalizedName.Length > 50)
        {
            normalizedName = normalizedName[..50];
        }

        return normalizedName;
    }
}
