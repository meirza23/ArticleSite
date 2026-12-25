using System;
using System.Collections.Generic;
using System.Text;

namespace YoutubeBlog.Entity.DTOs.Images
{
    public class ImageDTO
    {
        public Guid Id {  get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string? UsedIn  { get; set; }
        public bool IsUsed => UsedIn != null;

    }
}
