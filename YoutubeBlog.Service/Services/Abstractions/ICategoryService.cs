using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using YoutubeBlog.Entity.DTOs.Categories;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Service.Services.Abstractions
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllCategoriesNonDeleted();
        Task<List<CategoryDTO>> GetAllCategoriesNonDeletedTake24();
        Task<List<CategoryDTO>> GetAllCategoriesDeleted();
        Task CreateCategoryAsync(CategoryAddDTO categoryAddDTO);
        Task<Category> GetCategoryByGuid(Guid id);
        Task<string> UpdateCategoryAsync(CategoryUpdateDTO categoryUpdateDTO);
        Task<(bool success, string message)> SafeDeleteCategoryAsync(Guid categoryId);
        Task<string> UndoDeleteCategoryAsync(Guid categoryId);
        Task<(bool success, string message)> HardDeleteCategoryAsync(Guid categoryId);
    }
}
