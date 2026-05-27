namespace QuanLyTaiChinhCaNhan.Helpers;

public static class FileUploadHelper
{
    public static string BuildSafeFileName(string originalFileName)
    {
        var extension = Path.GetExtension(originalFileName);
        return $"{Guid.NewGuid():N}{extension}";
    }
}