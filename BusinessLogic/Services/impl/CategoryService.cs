using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;
using DataAccess.Repositories;
using DataAccess.Repositories.impl;

namespace BusinessLogic.Services.impl
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<List<Category>> GetAllCategories()
        {
            return await _categoryRepository.GetAllCategories();
        }
        public async Task<Category?> GetByIdAsync(short id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }
        public async Task AddCategoryAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName) ||
                string.IsNullOrWhiteSpace(category.CategoryDesciption))
            {
                throw new ArgumentException("Category name and description are required.");
            }
            //var categories = await _categoryRepository.GetAllCategories();
            //var id = IdentityUtils.GenerateNewId(categories, c => c.CategoryId);
            //category.CategoryId = id;

            await _categoryRepository.AddAsync(category);
        }

        public async Task UpdateCategoryAsync(Category updated)
        {
            var existing = await _categoryRepository.GetByIdAsync(updated.CategoryId);
            if (existing == null)
                throw new KeyNotFoundException("Category not found.");

            // If category has articles, prevent changing parent
            if (existing.NewsArticles.Any() && existing.ParentCategoryId != updated.ParentCategoryId)
                throw new InvalidOperationException("Cannot change parent category because it has associated articles.");

            existing.CategoryName = updated.CategoryName;
            existing.CategoryDesciption = updated.CategoryDesciption;
            existing.IsActive = updated.IsActive;
            existing.ParentCategoryId = updated.ParentCategoryId;

            await _categoryRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteCategoryAsync(short id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return false;

            if (await _categoryRepository.HasArticlesAsync(id))
                throw new InvalidOperationException("Cannot delete category with associated articles.");

            await _categoryRepository.DeleteAsync(category);
            return true;
        }
    }
}
