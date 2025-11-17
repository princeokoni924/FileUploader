using Microsoft.AspNetCore.Http;

namespace FileUploader.Core.Dtos.SingleFile
{
    public class UploadFileDto : FileBaseDto
    {
        public IFormFile? File { get; set; }
        //public string? Url { get; set; }
        //public string? PublicId { get; set; }


    }
}