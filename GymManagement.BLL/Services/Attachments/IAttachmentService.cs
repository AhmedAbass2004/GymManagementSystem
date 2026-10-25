using GymManagement.BLL.Common;

namespace GymManagement.BLL.Services.Attachments
{
    public interface IAttachmentService
    {
        public Task<Result<string>> UploadAsync(
            Stream stream,
            string folderName,
            string fileName,
            CancellationToken ct = default
        );
        public Result Delete(string folderName, string fileName);
        public Result<(Stream stream, string contentType)> GetFile(
            string folderName,
            string fileName
        );
    }
}
