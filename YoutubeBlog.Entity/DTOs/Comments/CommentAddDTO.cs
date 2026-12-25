using System.ComponentModel.DataAnnotations;

namespace YoutubeBlog.Entity.DTOs.Comments
{
    public class CommentAddDTO
    {
        public Guid ArticleId { get; set; }

        [Required(ErrorMessage = "Yorum boş bırakılamaz.")]
        [MaxLength(1000, ErrorMessage = "Yorum en fazla 1000 karakter olabilir.")]
        public string Content { get; set; }
    }
}