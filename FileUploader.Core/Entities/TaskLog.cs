using FileUploader.Core.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileUploader.Core.Entities
{
    public class TaskLog:IEntity
    {
        public Guid Id { get; set; }
        public string TaskId { get; set; }
        public string TaskName { get; set; }
        public string Status { get; set; }
        public string ErrMessage { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
