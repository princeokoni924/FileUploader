using FileUploader.Core.Dtos.SingleFile;

namespace FileUploader.Core.ManuelMapping.Response
{
    public class UploadFilesResponse: FileBaseDto
    {
        public Guid Id { get; set; }
        public string FileUrl { get; set; }
        public string PublicId { get; set; }
       // public string Message { get; set; }

    }
}
