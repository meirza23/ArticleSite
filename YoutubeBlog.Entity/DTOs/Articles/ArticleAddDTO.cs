using Microsoft.AspNetCore.Http;
using YoutubeBlog.Entity.DTOs.Categories;
using YoutubeBlog.Entity.Validations;

namespace YoutubeBlog.Entity.DTOs.Articles
{
    public class ArticleAddDTO
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public Guid CategoryId { get; set; }
        [ImageFile]
        public IFormFile Photo { get; set; }
        public IList<CategoryDTO> Categories { get; set; }
        public Guid ImageId { get; set; }
    }
}
