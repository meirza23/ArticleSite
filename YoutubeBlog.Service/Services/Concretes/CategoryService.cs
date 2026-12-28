using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Articles;
using YoutubeBlog.Entity.DTOs.Categories;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IHttpContextAccessor httpContextAccessor;
        private ClaimsPrincipal User => httpContextAccessor.HttpContext.User;

        public CategoryService(IUnitOfWork unitOfWork,IMapper mapper, IHttpContextAccessor httpContextAccessor)
                {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.httpContextAccessor = httpContextAccessor;
                }
        public async Task<List<CategoryDTO>> GetAllCategoriesNonDeleted()
        {
            var categories = await unitOfWork.GetRepository<Category>().GetAllAsync(x => !x.IsDeleted);
            var map = mapper.Map<List<CategoryDTO>>(categories);

            return map;
        }
        public async Task CreateCategoryAsync(CategoryAddDTO categoryAddDTO)
        {
            var userEmail = User.GetLoggedInUserEmail();

            Category category = new Category(categoryAddDTO.Name, userEmail);


            await unitOfWork.GetRepository<Category>().AddAsync(category);
            await unitOfWork.SaveAsync();
            
        }

        public async Task<Category> GetCategoryByGuid(Guid id) {
            var category = await unitOfWork.GetRepository<Category>().GetByGuidAsync(id);
            return category;    
        }

        public async Task<string> UpdateCategoryAsync(CategoryUpdateDTO categoryUpdateDTO)
        {
            var userEmail = User.GetLoggedInUserEmail();
            var category = await unitOfWork.GetRepository<Category>()
                .GetAsync(x => !x.IsDeleted && x.Id == categoryUpdateDTO.Id);

            var oldName = category.Name;              // atamadan ÖNCE

            category.Name = categoryUpdateDTO.Name;
            category.ModifiedBy = userEmail;
            category.ModifiedDate = DateTime.Now;

            await unitOfWork.GetRepository<Category>().UpdateAsync(category);
            await unitOfWork.SaveAsync();

            return oldName;
        }

        public async Task<(bool success, string message)> SafeDeleteCategoryAsync(Guid categoryId)
        {
            var userEmail = User.GetLoggedInUserEmail();
            var category = await unitOfWork.GetRepository<Category>().GetByGuidAsync(categoryId);

            if (category is null)
                return ( false, "Kategori bulunamadı.");

            var articleCount = await unitOfWork.GetRepository<Article>().CountAsync(x => x.CategoryId == categoryId);

            if (articleCount > 0)                                                                      
                return ( false, $"{category.Name} kategorisinde {articleCount} makale var (çöptekiler dahil), önce onları başka kategoriye taşıyın.");

            category.IsDeleted = true;
            category.DeletedDate = DateTime.Now;
            category.DeletedBy = userEmail;

            await unitOfWork.GetRepository<Category>().UpdateAsync(category);
            await unitOfWork.SaveAsync();

            return (true, $"{category.Name} isimli kategori çöp kutusuna taşındı.");
        }

        public async Task<List<CategoryDTO>> GetAllCategoriesDeleted()
        {
            var categories = await unitOfWork.GetRepository<Category>().GetAllAsync(x => x.IsDeleted);
            var map = mapper.Map<List<CategoryDTO>>(categories);

            return map;
        }

        public async Task<string> UndoDeleteCategoryAsync(Guid categoryId)
        {
            var userEmail = User.GetLoggedInUserEmail();
            var category = await unitOfWork.GetRepository<Category>().GetByGuidAsync(categoryId);

            category.IsDeleted = false;
            category.DeletedDate = null;
            category.DeletedBy = null;

            await unitOfWork.GetRepository<Category>().UpdateAsync(category);
            await unitOfWork.SaveAsync();

            return category.Name;
        }

        public async Task<List<CategoryDTO>> GetAllCategoriesNonDeletedTake24()
        {
            var categories = await unitOfWork.GetRepository<Category>().GetAllAsync(x => !x.IsDeleted);
            var map = mapper.Map<List<CategoryDTO>>(categories);

            return map.Take(24).ToList();
        }
        public async Task<(bool success,string message)> HardDeleteCategoryAsync(Guid categoryId)
        {
            var category = await unitOfWork.GetRepository<Category>().GetByGuidAsync(categoryId);

            if (category is null || !category.IsDeleted)
                return (false, "Kategori çöp kutusunda bulunamadı.");
                
            var articleCount = await unitOfWork.GetRepository<Article>().CountAsync(x=>x.CategoryId == categoryId);

            if(articleCount > 0)
                return (false, $"{category.Name} kategorisinde {articleCount} makale var, silinemez.");

            await unitOfWork.GetRepository<Category>().DeleteAsync(category);
            await unitOfWork.SaveAsync();

            return (true, $"{category.Name} kategorisi kalıcı olarak silindi.");
        }
    }
}
