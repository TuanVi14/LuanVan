namespace QuanLyTaiChinhCaNhan;

public class UploadOptions
{
    public string RootPath { get; set; } = "wwwroot/uploads";
    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
    public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".pdf"];
    public string[] AllowedContentTypes { get; set; } = ["image/jpeg", "image/png", "application/pdf"];
}
