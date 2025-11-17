namespace FileUploader.Core.Entities.Externals
{
    public class ExternalUserInfo
    {
        public string Email { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Provider { get; set; } = default!;
        public string ProviderId { get; set; } = default!;
    }
}