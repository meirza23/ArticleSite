using System;
using System.Collections.Generic;
using System.Text;
using YoutubeBlog.Entity.DTOs.Images;

namespace YoutubeBlog.Service.Services.Abstractions
{
    public interface IImageService
    {
        Task<List<ImageDTO>> GetAllImagesAsync();
        Task<(bool success, string message)> HardDeleteImageAsync(Guid imageId);
    }
}
