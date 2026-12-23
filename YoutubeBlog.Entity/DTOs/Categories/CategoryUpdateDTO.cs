using System;
using System.Collections.Generic;
using System.Text;

namespace YoutubeBlog.Entity.DTOs.Categories
{
    public class CategoryUpdateDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
