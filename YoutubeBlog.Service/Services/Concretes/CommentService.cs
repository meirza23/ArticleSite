using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Comments;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class CommentService : ICommentService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public CommentService(IHttpContextAccessor httpContextAccessor,IUnitOfWork unitOfWork, IMapper mapper)
                {
            this.httpContextAccessor = httpContextAccessor;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task AddCommentAsync(CommentAddDTO commentAddDTO)
        {
            var ip = httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "bilinmiyor";
            var visitor = await unitOfWork.GetRepository<Visitor>().GetAsync(x => x.IpAddress == ip);

            if (visitor is null) return;

            var comment = new Comment(commentAddDTO.Content, commentAddDTO.ArticleId, visitor.Id);

            await unitOfWork.GetRepository<Comment>().AddAsync(comment);
            await unitOfWork.SaveAsync();

        }

        public async Task<List<CommentDTO>> GetApprovedCommentsAsync(Guid articleId)
        {
            var comments = await unitOfWork.GetRepository<Comment>().GetAllAsync(x=>x.ArticleId == articleId && x.IsApproved && !x.IsDeleted);

            return mapper.Map<List<CommentDTO>>(comments.OrderByDescending(x => x.CreatedDate).ToList());
        }
    }
}
