
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Attachment.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace GymManagmentSystem.BLL.Services.Attachment.Classes;

public class AttachmentService : IAttachmentService
{
    private readonly long _maxFileSize = 5 * 1024 * 1024; // 5 MB
    private readonly ILogger<AttachmentService> _logger;
    private readonly IWebHostEnvironment _env;
    private readonly string[] _allowdExtentions = { ".png", ".jpeg", ".jpg" };
    public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }
    public async Task<Result<string>> UploadAsync(Stream fileStream, string fileName, string folderName)
    {
        if (fileStream == null)
            return Result<string>.Fail("File Stream Is Empty");

        if (!fileStream.CanRead)
            return Result<string>.Fail("Can Not Read From File Stream");

        if (fileStream.Length == 0)
            return Result<string>.Fail("Lenght of File Stream == 0");

        if (fileStream.Length > _maxFileSize)
        {
            _logger.LogError($"File Rejcted : File Too Large {fileStream.Length} bytes");
            return Result<string>.Fail("Lenght of File Stream > Max File Size");
        }

        var extention = Path.GetExtension(fileName);

        if (string.IsNullOrEmpty(extention) || !_allowdExtentions.Contains(extention))
        {
            _logger.LogError($"File Rejcted : File Extention not Allowed {extention}");
            return Result<string>.Fail("File Extention not Allowed");
        }


        // C:\.NET\MVC\Demo\GymManagmentSystem\GymManagmentSystem.MVC\MemberPhotos\
        var uploadedFolderPath = Path.Combine(_env.ContentRootPath, folderName);

        Directory.CreateDirectory(uploadedFolderPath);

        var storedFileName = $"{Guid.NewGuid()}{extention}";

        var filePath = Path.Combine(uploadedFolderPath, storedFileName);


        try
        {
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);

            await fileStream.CopyToAsync(fs);

            return Result<string>.Ok(storedFileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed To Upload File {fileName}");
            return Result<string>.Fail("Internal Server Error");
        }
    }

    public bool Delete(string fileName, string folderName)
    {
        var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);

        try
        {
            if(!Path.Exists(fullPath))
            {
                _logger.LogError("Full Path is not Found");
                return false;
            }

            File.Delete(fullPath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed To Delete File {fileName}");
            return false;
        }
    }

    public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
    {
        if(string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
        {
            _logger.LogError("Invalid File Name and Folder Name");
            return null;
        }

        var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);

        if(!Path.Exists(fullPath))
        {
            _logger.LogError("Full Path is not Found");
            return null;
        }

        var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

        var extention = Path.GetExtension(fullPath);

        var contentType = extention switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "Application/octet-stream" // Binary Data
        };

        return (stream, contentType);
    }
}
