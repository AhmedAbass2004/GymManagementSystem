using GymManagement.BLL.Common;
using Microsoft.AspNetCore.Hosting;
using StreamResult = GymManagement.BLL.Common.Result<(System.IO.Stream stream, string contentType)>;
using StringResult = GymManagement.BLL.Common.Result<string>;

namespace GymManagement.BLL.Services.Attachments
{
    public class AttachmentService : IAttachmentService
    {
        private readonly List<string> _allowedExtensions = [".png", ".jpg", ".jpeg"];
        private readonly int _maxSize = 5 * 1024 * 1024;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(IWebHostEnvironment env) => _env = env;

        public async Task<StringResult> UploadAsync(
            Stream stream,
            string folderName,
            string fileName,
            CancellationToken ct = default
        )
        {
            if (stream is null || !stream.CanRead)
                return StringResult.Fail("File cannot be opened");

            if (stream.Length == 0)
                return StringResult.Fail("File is empty");

            var extension = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(extension) || !_allowedExtensions.Contains(extension))
                return StringResult.Fail("File type is not found");

            var fileSize = stream.Length;
            if (fileSize > _maxSize)
                return StringResult.Fail("File it too large");

            var directoryPath = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(directoryPath);

            var storedFileName = string.Concat(Guid.NewGuid(), fileName);

            var filePath = Path.Combine(directoryPath, storedFileName);

            try
            {
                using var fileStream = new FileStream(
                    filePath,
                    FileMode.Create,
                    FileAccess.ReadWrite
                );
                await stream.CopyToAsync(fileStream, ct);
                return StringResult.Ok(storedFileName);
            }
            catch (Exception ex)
            {
                return StringResult.Fail(ex.Message);
            }
        }

        public Result Delete(string folderName, string fileName)
        {
            var filePath = Path.Combine(_env.ContentRootPath, folderName, fileName);

            try
            {
                if (File.Exists(filePath))
                    return Result.NotFound("File is not found");

                File.Delete(filePath);
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail(ex.Message);
            }
        }

        public StreamResult GetFile(string folderName, string fileName)
        {
            if (string.IsNullOrWhiteSpace(folderName) || string.IsNullOrWhiteSpace(fileName))
                return StreamResult.Fail("Invalid file name");

            var filePath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            if (!File.Exists(filePath))
                return StreamResult.NotFound("File is not Found");

            try
            {
                var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                var contentType = Path.GetExtension(fileName) switch
                {
                    ".png" => "image/png",
                    "jpg" or ".jpeg" => "image/jpeg",
                    _ => "application/octet-stream",
                };

                return StreamResult.Ok((fileStream, contentType));
            }
            catch (Exception ex)
            {
                return StreamResult.Fail(ex.Message);
            }
        }
    }
}
