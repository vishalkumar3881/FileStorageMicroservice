using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileService.Domain.Entities
{
    public class FileMetaData
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = null!;
        public string OriginalFileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public long FileSize { get; set; }
        public string StorageType { get; set; } = null!;
        public string UploadedBy { get; set; } = null!;
        public DateTime UploadedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
