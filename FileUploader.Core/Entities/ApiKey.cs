using FileUploader.Core.Contract;

namespace FileUploader.Core.Entities
{
    public class ApiKey:IEntity
    {
        public Guid Id { get; set; }
        public string Key { get; set; }
        public bool IsActive { get; set; }
        public virtual Guid UserId { get; set; } // foreign key
        public virtual Users User { get; set; }
        public DateTime CreatedDate { get; set; }= DateTime.UtcNow;
        public DateTime? ExpiredDate { get; set; } // remove this property

    }
}
