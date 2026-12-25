using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Images;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Helpers.Images;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class ImageService : IImageService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IImageHelper imageHelper;

        public ImageService(IUnitOfWork unitOfWork, IMapper mapper, IImageHelper imageHelper)
                {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.imageHelper = imageHelper;
        }

        public async Task<List<ImageDTO>> GetAllImagesAsync()
        {
            var images = await unitOfWork.GetRepository<Image>().GetAllAsync(null,x => x.Articles, x => x.Users);
            var map = mapper.Map<List<ImageDTO>>(images);

            for(int i = 0; i < map.Count; i++)
            {
                var article = images[i].Articles.FirstOrDefault();
                var user = images[i].Users.FirstOrDefault();

                if(article != null)
                {
                    map[i].UsedIn = $"Makale: {article.Title}";

                }
                else if(user != null)
                {
                    map[i].UsedIn = $"Kullanıcı: {user.FirstName} {user.LastName}";
                }
            }

            return map;
        }

        public async Task<(bool success, string message)> HardDeleteImageAsync(Guid imageId)
        {
            var image = await unitOfWork.GetRepository<Image>().GetByGuidAsync(imageId);

            if (image is null)
                return (false, "Görsel bulunamadı.");

            imageHelper.Delete(image.FileName);
                      
            await unitOfWork.GetRepository<Image>().DeleteAsync(image);
            await unitOfWork.SaveAsync();

            return (true, $"{image.FileName} dosya uzantılı resim başarı ile silindi.");
        }
    }
}
