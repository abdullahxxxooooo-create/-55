using Microsoft.AspNetCore.StaticFiles;

namespace KENOVA.Web.Services;

// Stores private uploads outside wwwroot. Files are served only through authorized controllers.
public class FileStorageService(IWebHostEnvironment environment)
{
    private const long MaxFileSize = 10 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp" };

    private string Root => Path.Combine(environment.ContentRootPath, "App_Data", "private-uploads");

    public async Task<string> SavePaymentProofAsync(IFormFile file, CancellationToken ct = default)
    {
        if (file is null || file.Length <= 0 || file.Length > MaxFileSize)
            throw new InvalidOperationException("الملف فارغ أو أكبر من 10 ميجابايت.");

        var ext = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException("ارفع صورة بصيغة JPG أو PNG أو WEBP فقط.");

        Directory.CreateDirectory(Root);
        var key = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(Root, key);
        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await file.CopyToAsync(output, ct);
        return key;
    }

    public (Stream Stream, string ContentType, string DownloadName)? OpenPaymentProof(string key)
    {
        if (string.IsNullOrWhiteSpace(key) || key != Path.GetFileName(key)) return null;
        var path = Path.Combine(Root, key);
        if (!File.Exists(path)) return null;
        var provider = new FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(path, out var contentType)) contentType = "application/octet-stream";
        return (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read), contentType, key);
    }
}
