using BusinessLogic.Services;
using DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;


namespace Presentation.Controllers
{
    [StaffAuthorize]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public async Task<IActionResult> Index(string? search)
        {
            var categories = await _categoryService.GetAllCategories();

            if (!string.IsNullOrEmpty(search))
            {
                categories = categories
                    .Where(c => c.CategoryName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                (c.CategoryDesciption != null && c.CategoryDesciption.Contains(search, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            return View(categories);
        }
        [HttpPost]
        public async Task<IActionResult> AddCategory(Category category)
        {
            category.IsActive = Request.Form["IsActive"].Contains("true");

            try
            {
                await _categoryService.AddCategoryAsync(category);
                TempData["Success"] = "Category created successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> EditCategory(Category category)
        {
            category.IsActive = Request.Form["IsActive"].Contains("true");

            try
            {
                await _categoryService.UpdateCategoryAsync(category);
                TempData["Success"] = "Category updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(short id)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id);
                TempData["Success"] = "Category deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
