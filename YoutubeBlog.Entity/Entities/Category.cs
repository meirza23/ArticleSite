using YoutubeBlog.Core.Entities;

namespace YoutubeBlog.Entity.Entities
{
    public class Category : EntityBase
    {

        public Category(string name, string createdBy)
                {
            Name = name;
            CreatedBy = createdBy;
                }

        public Category()
                {
                    
                }
        public string Name { get; set; }
        public ICollection<Article> Articles { get; set; }
    }
}
