using System;
using System.Collections.Generic;
using System.Text;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Entity.DTOs.Favorites
{
    public class FavoriteAuthorDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid AuthorId { get; set; }
        public string? ImageFileName { get; set; }
    }
}
