namespace QuanLyTaiChinhCaNhan.Helpers;

public static class FileUploadHelper
{
    public static string BuildSafeFileName(string originalFileName)
    {
        var extension = Path.GetExtension(Path.GetFileName(originalFileName)).ToLowerInvariant();
        return $"{Guid.NewGuid():N}{extension}";
    }

    public static string GetSafeOriginalFileName(string originalFileName)
    {
        var fileName = Path.GetFileName(originalFileName);
        foreach (var invalidChar in Path.GetInvalidFileNameChars())
        {
            fileName = fileName.Replace(invalidChar, '_');
        }

        return string.IsNullOrWhiteSpace(fileName) ? "tep-dinh-kem" : fileName;
    }
}
