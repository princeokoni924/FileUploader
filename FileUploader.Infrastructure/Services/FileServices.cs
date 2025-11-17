using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using FileUploader.Core.Contract;
using FileUploader.Core.Contract.FactoryService;
using FileUploader.Core.Dtos.BulkfilesDto;
using FileUploader.Core.Dtos.SingleFile;
using FileUploader.Core.Entities;
using FileUploader.Core.Exceptions;
using FileUploader.Core.InternalJob;
using FileUploader.Core.ManuelMapping.Response;
using FileUploader.Infrastructure.Persistence;
using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace FileUploader.Infrastructure.Services
{
    public class FileServices : IFileService
    {
        private readonly IFactoryService factory;
        private readonly Cloudinary _cloudinary;
        private readonly DataPersistenceDbContxt _db;
          
        public FileServices(IFactoryService factoryService, Cloudinary cloudinary, DataPersistenceDbContxt db)
        {
            factory = factoryService;
            _cloudinary = cloudinary;
            _db =db;
        }
        public async Task<string> DeleteFileAsync(string publicId)
        {
            if(string.IsNullOrEmpty(publicId))
                throw new ArgumentNullException("PublicId required for deletion", nameof(publicId));

            var file = await _db.Files.FirstOrDefaultAsync(x=>x.PublicId == publicId);
            if (file == null)
                throw new CustomException("No file found");
            var deleteParams = new DeletionParams(publicId)
            {
                ResourceType = ResourceType.Image,

            };
            var result = await _cloudinary.DestroyAsync(deleteParams);

            if(result.StatusCode != HttpStatusCode.OK)
            
                throw new CustomException($"File with public Id '{publicId}' fail to delete");
            
           var repo = factory.GetRepositoryService<FileModelResult>();
               await repo.DeleteAsync(file);
            await repo.SaveChangesToDatabaseAsync();
            return $"File with Id '{publicId}' deleted successfully";

            //else
            //{
            //    throw new Exception($"Failed to delete file with Public ID '{publicId}'. Cloudinary returned: {result.Result}");
            //}
        }


        public async Task<GetFileDto> GetAllFilAsync()
        {
            var localFiles = await _db.Files
                .Select(f => new FileItemsDto
                {
                    Id = f.Id,
                    PublicId = f.PublicId,
                    FileUrl = f.FileUrl,
                    Caption = f.Caption,
                    
                })
                .ToListAsync();

            var cloudinaryList = await _cloudinary.ListResourcesAsync(new ListResourcesParams
            {
                MaxResults = 20,
                ResourceType = ResourceType.Image
            });

            var cloudFiles = cloudinaryList.Resources.Select(r => new FileItemsDto
            {
                PublicId = r.PublicId,
                FileUrl = r.Url.AbsoluteUri,
                
            });

            var combined = localFiles.Concat(cloudFiles).ToList();

            return new GetFileDto { Files = combined };
        }

       

        public async Task<GetFileDto> GetFileById(Guid id)
        {
            var query = await _db.Files.AsNoTracking().FirstOrDefaultAsync(file=>file.Id == id);
            if(query !=null)
            {
                return new GetFileDto
                {
                   Id = query.Id,
                   FileUrl = query.FileUrl,
                   Caption = query.Caption,
                   PublicId = query.PublicId
                };
            }
            return null!;
        }

        
        public async Task<UploadFilesResponse> UpdateFileAsync(UpdateFileDto dto)
        {
            var repository = factory.GetRepositoryService<FileModelResult>();
            var record = repository.GetById(id=>id.Id == dto.Id);
            if (record != null)
            {
                if (dto.File == null)
                {
                    record.Caption = dto.Caption ?? record.Caption;
                    await repository.UpdateAsync(record);
                    await repository.SaveChangesToDatabaseAsync();
                    return new UploadFilesResponse
                    {
                        Caption = record.Caption,
                        PublicId = record.PublicId,
                        FileUrl = record.FileUrl,
                        Id = record.Id
                    };

                }

            }
            using var stream = dto.File.OpenReadStream();
            var response = await UploadOrUpdateFileToCloudAsync
                (
                stream, dto.File.FileName, dto.Caption,
                existingFile: record!
                );

            return response;
            
        }
        

        public async Task<UploadFilesResponse> UploadFileAsync(UploadFileDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "UploadFileDto is null");

            if (dto.File == null)
                throw new ArgumentNullException(nameof(dto.File), "No file uploaded");


            if (dto.File != null)
            ValidateFile(dto.File.FileName, dto.File.Length);
            using var readStream = dto.File!.OpenReadStream();
            return await UploadOrUpdateFileToCloudAsync(readStream, dto.File.FileName, dto.Caption); 
        }


        public async Task<List<UploadFilesResponse>> UploadMultipleFileAsync(UploadBulkDto dto)
        {
            var saveRecord = new UploadFilesResponse();

            var list = new List<UploadFilesResponse>();

            if (dto.Files.Count>10)
            {
                foreach (var file in dto.Files)
                {

                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);

                    var bgdto = new BackgroundJobDto
                    {
                        Data = ms.ToArray(),
                        FileName = file.FileName,
                        Caption = dto.Caption
                        
                    };
                    BackgroundJob.Schedule<FileServices>(x => x.ProcessBackgroundJob(bgdto), TimeSpan.FromSeconds(5));
                    
                }

            }
            else
            {
                foreach (var file in dto.Files)
                {

                    var upload = new UploadFileDto
                    {
                        Caption = dto.Caption,
                        File = file

                    };
                    saveRecord = await UploadFileAsync(upload);
                    list.Add(new UploadFilesResponse
                    {
                        FileUrl = saveRecord.FileUrl,
                        Caption = saveRecord.Caption,
                        PublicId = saveRecord.PublicId
                    });
                }

            }
            return list;


        }

        //<==========================>
        //    Private Method         \\
        //<===========================>
        private async Task<UploadFilesResponse> UploadOrUpdateFileToCloudAsync(Stream fileStream,
            string fileName,
            string caption,
            FileModelResult existingFile = null!)
        {
            if(existingFile !=null && !string.IsNullOrEmpty(existingFile.PublicId))
            {
                await _cloudinary.DestroyAsync(new DeletionParams(existingFile.PublicId));
            }
            var repository = factory.GetRepositoryService<FileModelResult>();
            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(fileName, fileStream),
                Folder = "Cloudinary_Setup",
                FilenameOverride = fileName,
                UseFilename = true,
                UniqueFilename = true,
                AssetFolder = "Cloudinary_Setup",
                PublicId = $"{Guid.NewGuid().ToString("N")}".Substring(0, 15),
                Transformation = new Transformation()
                .Width(500)
                .Height(500)
                .Crop("fill")
                .Quality("auto")
                .Gravity("auto")
                .FetchFormat("auto")
            };

            var upload = await _cloudinary.UploadAsync(uploadParams);
            if (upload.Error !=null)
                throw new CustomException(upload.Error.Message);


            // create new file
            if (existingFile is null)
            {
                var createNewRecord = new FileModelResult
                {
                    Id = Guid.NewGuid(),
                    FileUrl = upload.SecureUrl.AbsoluteUri,
                    Caption = caption,
                    PublicId = upload.PublicId
                };
                await repository.AddAsync(createNewRecord);
                await repository.SaveChangesToDatabaseAsync();

                return new UploadFilesResponse
                {
                    Caption = createNewRecord.Caption,
                    FileUrl = createNewRecord.FileUrl,
                    PublicId = createNewRecord.PublicId
                };
            }

            // Update if there's an existing file or data
            existingFile.Caption = caption ?? existingFile.Caption;
            existingFile.FileUrl = upload.SecureUrl.AbsoluteUri;
            existingFile.PublicId = upload.PublicId;
            await repository.UpdateAsync(existingFile);
            await repository.SaveChangesToDatabaseAsync();

            return new UploadFilesResponse
            {
                Caption = existingFile.Caption,
                FileUrl = existingFile.FileUrl,
                PublicId = existingFile.PublicId,
                Id = existingFile.Id
            };
        }
        

        #region Background job method
        public async Task<UploadFilesResponse> ProcessBackgroundJob(BackgroundJobDto internalJob)
        {
           // var repository = factory.GetRepositoryService<FileModelResult>();
            ValidateFile(internalJob.FileName, internalJob.Data.Length);
            using var stream = new MemoryStream(internalJob.Data);
            var files = new FormFile(stream, 0, internalJob.Data.Length, "File", internalJob.FileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/octet-stream"
                
            };

            var dto = new UploadFileDto
            {
                File = files,
                Caption = internalJob.Caption
            };
            return await UploadFileAsync(dto);

        }
        #endregion

        private static void ValidateFile(string fileName, long fileSize)
        {
            string ext = Path.GetExtension(fileName).ToLower();
            var allowedFiles = new[] { ".png", ".jpeg", ".jpg" };
            if (!allowedFiles.Contains(ext))
            {
                throw new CustomException("File type not allow");
            }

            const long maxSize = 5 * 1024 * 1024;
            if (fileSize >maxSize)
                throw new CustomException("File shouldn't exceeded 5MB");
        }
    }
}
