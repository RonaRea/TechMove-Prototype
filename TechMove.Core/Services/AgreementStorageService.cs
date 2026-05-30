using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace TechMove.Web.Services;

public interface IAgreementStorageService
{
    Task<(string StoredFileName, string StoredPath)> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);
}

public class AgreementStorageService(IWebHostEnvironment environment, IFileValidationService validator) : IAgreementStorageService
{
    public async Task<(string StoredFileName, string StoredPath)> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        validator.ValidateSignedAgreement(file.FileName, file.ContentType);

        var directory = Path.Combine(environment.ContentRootPath, "AgreementUploads");
        Directory.CreateDirectory(directory);

        var storedFileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
        var storedPath = Path.Combine(directory, storedFileName);

        await using var stream = File.Create(storedPath);
        await file.CopyToAsync(stream, cancellationToken);

        return (storedFileName, storedPath);
    }
}
