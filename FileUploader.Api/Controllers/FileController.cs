using FileUploader.Core.Contract;
using FileUploader.Core.Dtos.BulkfilesDto;
using FileUploader.Core.Dtos.SingleFile;
using FileUploader.Core.ManuelMapping.Response;
using Microsoft.AspNetCore.Mvc;

namespace FileUploader.Api.Controllers
{
    [ServiceFilter(typeof(ApiKeyAttribute))]
    public class FileController(IFileService _file):BaseController
    {  
        [HttpPost("upload")]
        
        public async Task<IActionResult> UplooadFile([FromForm] UploadFileDto dto)
        {
            var upload = await _file.UploadFileAsync(dto);
            return Ok(upload);
        }

        [HttpPost("bulk-upload")]

        public async Task<IActionResult> UplooadMultipleFile( [FromForm] UploadBulkDto files)
        {
            var upload = await _file.UploadMultipleFileAsync(files);
            return Ok(new ApiResponse
            {
                Message = "File is being processed in the background",
                
            }); 
        }

        [HttpPut("update")]

        public async Task<IActionResult> UpdateAsync([FromForm] UpdateFileDto dto)
        {
            var upload = await _file.UpdateFileAsync(dto);
            return Ok(upload);
        }

        [HttpDelete("delete/{*publicId}/")]
        public async Task<IActionResult> DeleteFile(string publicId)
        {
            var res = await _file.DeleteFileAsync(publicId);
            return Ok(res);
        }

        [HttpGet("getall")]
        public async Task<IActionResult> GetAllAsync()
        {

            var result = await _file.GetAllFilAsync();
            return Ok(result);


        }

        [HttpGet("get/{Id:guid}")]
        public async Task<IActionResult> GetAsync(Guid Id)
        {

            var result = await _file.GetFileById(Id);
            return Ok(result);
        }
    }

}
