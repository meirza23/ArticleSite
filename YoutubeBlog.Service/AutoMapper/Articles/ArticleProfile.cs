using AutoMapper;
using YoutubeBlog.Entity.DTOs.Articles;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Service.AutoMapper.Articles
{
    public class ArticleProfile : Profile
    {
        public ArticleProfile()
		{
			CreateMap<ArticleDTO, Article>().ReverseMap();
			CreateMap<ArticleUpdateDTO, Article>().ReverseMap();
			CreateMap<ArticleUpdateDTO, ArticleDTO>().ReverseMap();
			CreateMap<ArticleAddDTO, Article>().ReverseMap();
        }

	}
}
