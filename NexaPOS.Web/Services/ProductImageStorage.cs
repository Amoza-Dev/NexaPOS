
using Microsoft.AspNetCore.Components.Forms;

namespace NexaPOS.Web.Services;

public class ProductImageStorage
{
    private const long MaxFileSize = 2 * 1024 * 1024;

    private readonly IWebHostEnvironment _environment;

    public ProductImageStorage(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveAsync(
        IBrowserFile file,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Size == 0)
            throw new InvalidOperationException("تکایە وێنەیەک هەڵبژێرە.");

        if (file.Size > MaxFileSize)
            throw new InvalidOperationException("قەبارەی وێنە نابێت لە 2MB زیاتر بێت.");

        var extension = Path.GetExtension(file.Name).ToLowerInvariant();

        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            throw new InvalidOperationException("تەنها JPG، PNG و WEBP ڕێگەپێدراون.");

        await using var input = file.OpenReadStream(MaxFileSize, cancellationToken);

        using var memory = new MemoryStream();
        await input.CopyToAsync(memory, cancellationToken);

        var bytes = memory.ToArray();

        if (!IsValidImage(bytes, extension))
            throw new InvalidOperationException("فایلی هەڵبژێردراو وێنەیەکی دروست نییە.");

        var uploadsFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "products");

        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(uploadsFolder, fileName);

        await File.WriteAllBytesAsync(fullPath, bytes, cancellationToken);

        return $"/uploads/products/{fileName}";
    }

    public void Delete(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
            return;

        var fileName = Path.GetFileName(imagePath);

        if (string.IsNullOrWhiteSpace(fileName))
            return;

        var uploadsFolder = Path.GetFullPath(
            Path.Combine(_environment.WebRootPath, "uploads", "products"));

        var fullPath = Path.GetFullPath(
            Path.Combine(uploadsFolder, fileName));

        if (!fullPath.StartsWith(
                uploadsFolder + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
            return;

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    private static bool IsValidImage(byte[] bytes, string extension)
    {
        if (extension is ".jpg" or ".jpeg")
        {
            return bytes.Length >= 3 &&
                   bytes[0] == 0xFF &&
                   bytes[1] == 0xD8 &&
                   bytes[^2] == 0xFF &&
                   bytes[^1] == 0xD9;
        }

        if (extension == ".png")
        {
            byte[] signature =
            {
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
            };

            return bytes.Length >= signature.Length &&
                   bytes.Take(signature.Length).SequenceEqual(signature);
        }

        if (extension == ".webp")
        {
            return bytes.Length >= 12 &&
                   bytes[0] == 'R' &&
                   bytes[1] == 'I' &&
                   bytes[2] == 'F' &&
                   bytes[3] == 'F' &&
                   bytes[8] == 'W' &&
                   bytes[9] == 'E' &&
                   bytes[10] == 'B' &&
                   bytes[11] == 'P';
        }

        return false;
    }
}
