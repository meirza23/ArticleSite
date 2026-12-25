using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using YoutubeBlog.Entity.DTOs.Comments;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Service.AutoMapper.Comments
{
    public class CommentProfile : Profile
    {
        public CommentProfile()
                {
                    CreateMap<Comment,CommentAddDTO>().ReverseMap();
                    CreateMap<Comment,CommentDTO>().ReverseMap();
                }
    }
}
