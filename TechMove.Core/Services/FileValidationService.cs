namespace TechMove.Web.Services;

public interface IFileValidationService
{
    void ValidateSignedAgreement(string fileName, string? contentType);
}

public class FileValidationService : IFileValidationService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf" };
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf",
        "application/octet-stream"
    };

    public void ValidateSignedAgreement(string fileName, string? contentType)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new InvalidOperationException("A signed agreement file is required.");
        }

        var extension = Path.GetExtension(fileName);
        if (!AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Only PDF signed agreements may be uploaded.");
        }

        if (!string.IsNullOrWhiteSpace(contentType) && !AllowedContentTypes.Contains(contentType))
        {
            throw new InvalidOperationException("The signed agreement must be a PDF file.");
        }
    }
}
