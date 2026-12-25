using System;
using System.Collections.Generic;
using System.Text;
using YoutubeBlog.Entity.DTOs.Comments;

namespace YoutubeBlog.Service.Services.Abstractions
{
    public interface ICommentService
    {
        Task AddCommentAsync(CommentAddDTO commentAddDTO);
        Task<List<CommentDTO>> GetApprovedCommentsAsync(Guid articleId);
    }
}
