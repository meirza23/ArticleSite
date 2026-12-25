using System;
using System.Collections.Generic;
using System.Text;

namespace YoutubeBlog.Entity.DTOs.Comments
{
    public class CommentDTO
    {
        public string Content { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public Guid ArticleId { get; set; }
        public string? ArticleTitle { get; set; }
        public Guid Id { get; set; }
        public bool IsApproved { get; set; }

    }
}
