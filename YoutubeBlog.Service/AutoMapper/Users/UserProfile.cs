using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using YoutubeBlog.Entity.DTOs.Categories;
using YoutubeBlog.Entity.DTOs.Users;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Service.AutoMapper.Users
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDTO, AppUser>().ReverseMap();
            CreateMap<UserAddDTO, AppUser>().ReverseMap();
            CreateMap<UserUpdateDTO, AppUser>().ReverseMap();
            CreateMap<AppUser, UserProfileDTO>().ReverseMap();
            CreateMap<RegisterDTO, AppUser>().ReverseMap();
        }
    }
}
