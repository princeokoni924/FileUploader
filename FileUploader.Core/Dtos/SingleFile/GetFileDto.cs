namespace FileUploader.Core.Dtos.SingleFile
{
    public class GetFileDto 
    {
        public Guid Id { get; set; }
        public List<FileItemsDto> Files { get; set; }
        public string FileUrl { get; set; }
        public string Caption { get; set; }
        public string PublicId { get; set; }
    }
}