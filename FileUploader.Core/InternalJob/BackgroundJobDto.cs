namespace FileUploader.Core.InternalJob
{
    public class BackgroundJobDto
    {
        public byte[] Data { get; set; }
        public string FileName { get; set; }
        public string Caption { get; set; }
    }
}
