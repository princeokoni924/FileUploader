using FileUploader.Core.Contract;

namespace FileUploader.Core.Entities
{
    public class Users : IEntity
    {
        public Guid Id { get ; set ; }
        public string Name { get ; set ; }
        public string Email { get ; set ; }
        public string Password { get ; set ; }

        public string? Provider { get; set; }      
        public string? ProviderId { get; set; }    

        public bool IsExternal => !string.IsNullOrEmpty(Provider);
        public virtual ICollection<ApiKey> ApiKeys { get; set; } = [];
    }
}
