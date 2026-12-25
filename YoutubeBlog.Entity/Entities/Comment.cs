using YoutubeBlog.Core.Entities;

namespace YoutubeBlog.Entity.Entities
{
    public class Comment : EntityBase
    {
        public Comment()
        {
        }

        public Comment(string content, Guid articleId, int visitorId)
        {
            Content = content;
            ArticleId = articleId;
            VisitorId = visitorId;
            CreatedBy = $"Anonim {visitorId}";
        }

        public string Content { get; set; }
        public bool IsApproved { get; set; } = false;

        public Guid ArticleId { get; set; }
        public Article Article { get; set; }

        public int VisitorId { get; set; }
        public Visitor Visitor { get; set; }
    }
}