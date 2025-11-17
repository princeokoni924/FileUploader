using FileUploader.Core.Dtos.SingleFile;
using Microsoft.AspNetCore.Http;

namespace FileUploader.Core.Dtos.BulkfilesDto
{
    public class UploadBulkDto :FileBaseDto
    {
        public List<IFormFile> Files { get; set; }
        
    }
}
