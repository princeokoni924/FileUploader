using FileUploader.Core.Dtos.BulkfilesDto;
using FileUploader.Core.Dtos.SingleFile;
using FileUploader.Core.InternalJob;
using FileUploader.Core.ManuelMapping.Response;


namespace FileUploader.Core.Contract
{
    public interface IFileService
    {
        Task<UploadFilesResponse> UploadFileAsync(UploadFileDto dto);
        Task<List<UploadFilesResponse>> UploadMultipleFileAsync(UploadBulkDto files);
        Task<UploadFilesResponse> UpdateFileAsync(UpdateFileDto dto);
        Task<string> DeleteFileAsync(string publicId);
        Task<GetFileDto> GetFileById(Guid id);
        Task<GetFileDto> GetAllFilAsync();
        
    }
}
