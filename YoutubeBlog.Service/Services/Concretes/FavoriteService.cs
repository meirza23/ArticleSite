using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using AutoMapper.Configuration.Annotations;
using Microsoft.AspNetCore.Http;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Favorites;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IHttpContextAccessor httpContextAccessor;

        private ClaimsPrincipal User => httpContextAccessor.HttpContext.User;

        public FavoriteService(IUnitOfWork unitOfWork,IHttpContextAccessor httpContextAccessor)
                {
            this.unitOfWork = unitOfWork;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<(bool success,string message)> ToggleFavoriteAsync(Guid authorId)
        {
            var userId = User.GetLoggedInUserId();

            if (userId == authorId)
                return (false, "Kendinizi favorilere ekleyemezsiniz.");

            var favorite = await unitOfWork.GetRepository<FavoriteAuthor>()
    .GetAsync(x => x.UserId == userId && x.AuthorId == authorId);

            if (favorite == null)
            {
                await unitOfWork.GetRepository<FavoriteAuthor>().AddAsync(new FavoriteAuthor(userId,authorId));
                await unitOfWork.SaveAsync();
                return (true, "Yazar favorilerinize eklendi.");
            }

            await unitOfWork.GetRepository<FavoriteAuthor>().DeleteAsync(favorite);
            await unitOfWork.SaveAsync();
            return (true, "Yazar favorilerinizden çıkarıldı.");

        }

        public async Task<bool> IsFavoriteAsync(Guid authorId)
        {
            var userId = User.GetLoggedInUserId();
            return await unitOfWork.GetRepository<FavoriteAuthor>().AnyAsync(x => x.UserId == userId && x.AuthorId == authorId);
        }

        public async Task<List<FavoriteAuthorDTO>> GetFavoriteAuthorsAsync()
        {
            var userId = User.GetLoggedInUserId();

            var favorites = await unitOfWork.GetRepository<FavoriteAuthor>().GetAllAsync(x => x.UserId == userId,x => x.Author.Image);

            return favorites.Select(x => new FavoriteAuthorDTO
            {
                AuthorId = x.AuthorId,
                FirstName = x.Author.FirstName,
                LastName = x.Author.LastName,
                ImageFileName = x.Author.Image?.FileName
            }).ToList();
        }

    }
}
