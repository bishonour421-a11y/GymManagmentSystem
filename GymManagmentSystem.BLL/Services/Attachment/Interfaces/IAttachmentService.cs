
using GymManagmentSystem.BLL.Common;
using Microsoft.AspNetCore.Http;

namespace GymManagmentSystem.BLL.Services.Attachment.Interfaces;

public interface IAttachmentService
{
    public Task<Result<string>> UploadAsync(Stream fileStream, string fileName, string folderName);
    public bool Delete(string fileName, string folderName);
    public (Stream stream, string contentType)? GetFile(string fileName, string folderName);
}
