using YoutubeBlog.Core.Entities;

namespace YoutubeBlog.Entity.Entities
{
    public class FavoriteAuthor : IEntityBase
    {
        public FavoriteAuthor()
        {
        }

        public FavoriteAuthor(Guid userId, Guid authorId)
        {
            UserId = userId;
            AuthorId = authorId;
        }

        public Guid UserId { get; set; }
        public AppUser User { get; set; }

        public Guid AuthorId { get; set; }
        public AppUser Author { get; set; }
    }
}