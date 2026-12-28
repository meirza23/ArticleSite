using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Comments;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class CommentService : ICommentService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly UserManager<AppUser> userManager;

        public CommentService(IHttpContextAccessor httpContextAccessor,IUnitOfWork unitOfWork, IMapper mapper,UserManager<AppUser> userManager)
                {
            this.httpContextAccessor = httpContextAccessor;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.userManager = userManager;
        }

        public async Task AddCommentAsync(CommentAddDTO commentAddDTO)
        {
            var ip = httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "bilinmiyor";
            var visitor = await unitOfWork.GetRepository<Visitor>().GetAsync(x => x.IpAddress == ip);

            if (visitor is null) return;

            var comment = new Comment(commentAddDTO.Content, commentAddDTO.ArticleId, visitor.Id);

            var principal = httpContextAccessor.HttpContext.User;

            if (principal.Identity.IsAuthenticated)
            {
                var user = await userManager.GetUserAsync(principal);

                    if(user != null)
                {
                    comment.CreatedBy = $"{user.FirstName} {user.LastName}";
                    comment.IsApproved = principal.IsInRole("Admin") || principal.IsInRole("Moderator");
                }
            } 

            await unitOfWork.GetRepository<Comment>().AddAsync(comment);
            await unitOfWork.SaveAsync();

        }

        public async Task<List<CommentDTO>> GetApprovedCommentsAsync(Guid articleId)
        {
            var comments = await unitOfWork.GetRepository<Comment>().GetAllAsync(x=>x.ArticleId == articleId && x.IsApproved && !x.IsDeleted);

            return mapper.Map<List<CommentDTO>>(comments.OrderByDescending(x => x.CreatedDate).ToList());
        }

        public async Task<List<CommentDTO>> GetAllCommentsAsync()
        {
            var comments = await unitOfWork.GetRepository<Comment>().GetAllAsync(x => !x.IsDeleted, x => x.Article);
            var ordered = comments.OrderBy(x=>x.IsApproved).ThenByDescending(x=>x.CreatedDate).ToList();

            return mapper.Map<List<CommentDTO>>(ordered);
        }

        public async Task<(bool success, string message)> ApproveCommentAsync(Guid commentId)
        {
            var comment = await unitOfWork.GetRepository<Comment>().GetByGuidAsync(commentId);

            if (comment == null)
            {
                return (false, "Yorum bulunamadı.");
            }

            comment.IsApproved = true;

            await unitOfWork.GetRepository<Comment>().UpdateAsync(comment);
            await unitOfWork.SaveAsync();

            return (true, "Yorum onaylandı ve yayınlandı.");
        }

        public async Task<(bool success,string message)> DeleteCommentAsync(Guid commentId)
        {
            var comment = await unitOfWork.GetRepository<Comment>().GetByGuidAsync(commentId);

            if(comment == null)
            {
                return (false, "Böyle bir yorum bulunamadı.");
            }

            await unitOfWork.GetRepository<Comment>().DeleteAsync(comment);
            await unitOfWork.SaveAsync();

            return (true, "Yorum başarı ile silinmiştir.");
        }
    }
}
