using AutoMapper;
using YoutubeBlog.Entity.DTOs.Images;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Service.AutoMapper.Images
{
    public class ImageProfile : Profile
    {
        public ImageProfile() {
            CreateMap<ImageDTO, Image>().ReverseMap();        
        }
    }
}
