using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using YoutubeBlog.Entity.DTOs.Categories;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Entity.Validations;

namespace YoutubeBlog.Entity.DTOs.Articles
{
    public class ArticleUpdateDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public Guid CategoryId { get; set; }
        public Image Image { get; set; }
        [ImageFile]
        public IFormFile Photo { get; set; }
        public IList<CategoryDTO> Categories { get; set; }
    }
}
