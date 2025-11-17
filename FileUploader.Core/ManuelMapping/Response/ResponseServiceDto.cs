namespace FileUploader.Core.ManuelMapping.Response
{
    // return data to the client
    public class ResponseServiceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<ApiKeyDto> ApiKeys { get; set; } = [];
    }

    public class ApiKeyDto
    {
     public   Guid Id { get; set; }
        public string Key { get; set; } = null!;
    }
}
