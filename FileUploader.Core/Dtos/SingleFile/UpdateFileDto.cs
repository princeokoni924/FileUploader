using Microsoft.AspNetCore.Http;

namespace FileUploader.Core.Dtos.SingleFile
{
    public class UpdateFileDto : FileBaseDto
    {
        public Guid Id { get; set; }
        public IFormFile File { get; set; }
    }
}