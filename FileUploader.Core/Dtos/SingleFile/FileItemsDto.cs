using FileUploader.Core.Contract;

namespace FileUploader.Core.Dtos.SingleFile
{
    public class FileItemsDto:IEntity
    {
        public Guid Id { get; set; }
        public string FileUrl { get; set; }
        public string Caption { get; set; }
        public string PublicId { get; set; }

    }
}
