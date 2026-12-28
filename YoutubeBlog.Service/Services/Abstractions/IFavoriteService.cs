using System;
using System.Collections.Generic;
using System.Text;
using YoutubeBlog.Entity.DTOs.Favorites;

namespace YoutubeBlog.Service.Services.Abstractions
{
    public interface IFavoriteService
    {
        Task<(bool success, string message)> ToggleFavoriteAsync(Guid authorId);
        Task<bool> IsFavoriteAsync(Guid authorId);
        Task<List<FavoriteAuthorDTO>> GetFavoriteAuthorsAsync();
    }
}
