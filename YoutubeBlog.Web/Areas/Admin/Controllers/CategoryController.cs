using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using YoutubeBlog.Entity.DTOs.Articles;
using YoutubeBlog.Entity.DTOs.Categories;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;
using YoutubeBlog.Service.Services.Concretes;
using YoutubeBlog.Web.Consts;

namespace YoutubeBlog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleConsts.AdminOrModerator)]
    public class CategoryController : Controller
    {
        private readonly ICategoryService categoryService;
        private readonly IValidator<Category> validator;
        private readonly IMapper mapper;
        private readonly IToastNotification toast;
        
        public CategoryController(ICategoryService categoryService,IValidator<Category> validator,IMapper mapper, IToastNotification toastNotification)
                {
                    this.categoryService = categoryService;
                    this.validator = validator;
                    this.mapper = mapper;
                    this.toast = toastNotification;
        }

        private void Success(string message) => toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await categoryService.GetAllCategoriesNonDeleted();

            return View(categories);
        }

        [HttpGet]
        public async Task<IActionResult> DeletedCategories()
        {
            var categories = await categoryService.GetAllCategoriesDeleted();

            return View(categories);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CategoryAddDTO categoryAddDTO)
        {
            var map = mapper.Map<Category>(categoryAddDTO);
            var result = await validator.ValidateAsync(map);

            if (result.IsValid)
            {
                await categoryService.CreateCategoryAsync(categoryAddDTO);   
                Success($"{categoryAddDTO.Name} isimli kategori başarıyla eklendi.");
                return RedirectToAction(nameof(Index));
            }

            result.AddToModelState(this.ModelState);

            return View(categoryAddDTO);
        }

        [HttpPost]
        public async Task<IActionResult> AddAjax(CategoryAddDTO categoryAddDTO)
        {
            var map = mapper.Map<Category>(categoryAddDTO);
            var result = await validator.ValidateAsync(map);

            if (!result.IsValid)
                return Json(new { success = false, message = result.Errors.First().ErrorMessage });

            await categoryService.CreateCategoryAsync(categoryAddDTO);

            var categories = await categoryService.GetAllCategoriesNonDeleted();
            var created = categories.First(x => x.Name == categoryAddDTO.Name);

            return Json(new { success = true, id = created.Id, name = created.Name });
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid categoryId)
        {
            var category = await categoryService.GetCategoryByGuid(categoryId);
            var map = mapper.Map<Category, CategoryUpdateDTO>(category);
            return View(map);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CategoryUpdateDTO categoryUpdateDTO)
        {
            var map = mapper.Map<Category>(categoryUpdateDTO);
            var result = await validator.ValidateAsync(map);

            if (result.IsValid)
            {
                var oldTitle = await categoryService.UpdateCategoryAsync(categoryUpdateDTO);
                var message = oldTitle == categoryUpdateDTO.Name ? $"{oldTitle} isimli kategori başarıyla güncellendi." : $"{oldTitle} isimli kategori \"{categoryUpdateDTO.Name}\" olarak güncellendi.";

                Success(message);
                return RedirectToAction(nameof(Index));
            }

            result.AddToModelState(this.ModelState);

            return View(categoryUpdateDTO);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid categoryId)
        {
            var (success, message) = await categoryService.SafeDeleteCategoryAsync(categoryId);

            if (success)
                Success(message);
            else
                toast.AddErrorToastMessage(message, new ToastrOptions { Title = "Silinemedi" });

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UndoDelete(Guid categoryId)
        {
            var title = await categoryService.UndoDeleteCategoryAsync(categoryId);
            Success($"{title} isimli kategori başarıyla geri alındı.");
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = RoleConsts.AdminOrModerator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(Guid categoryId)
        {

            var (success,message) = await categoryService.HardDeleteCategoryAsync(categoryId);
            
            if(success)
                toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });
            else
                toast.AddErrorToastMessage(message, new ToastrOptions { Title = "Silinemedi" });

            return RedirectToAction("DeletedCategories");
        }

    }
}