using BusinessLogic.Services;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Attributes;

namespace Presentation.Controllers
{
    [StaffAuthorize]
    public class ArticleController : Controller
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly ISystemAccountService _systemAccountService;
        public ArticleController(INewsArticleService newsArticleService, ICategoryService categoryService, ITagService tagService, ISystemAccountService systemAccountService)
        {
            _categoryService = categoryService;
            _newsArticleService = newsArticleService;
            _tagService = tagService;
            _systemAccountService = systemAccountService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(string? search, bool? status, DateTime? fromDate, DateTime? toDate)
        {
            var articles = await _newsArticleService.GetAllArticles();

            // Filter by search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                articles = articles.Where(a =>
                    (a.NewsTitle != null && a.NewsTitle.ToLower().Contains(search)) ||
                    (a.CreatedBy != null && a.CreatedBy.AccountName.ToLower().Contains(search)) ||
                    (a.Category != null && a.Category.CategoryName.ToLower().Contains(search))
                ).ToList();
            }

            // Filter by status
            if (status.HasValue)
            {
                articles = articles.Where(a => a.NewsStatus == status.Value).ToList();
            }
            if (fromDate.HasValue)
            {
                articles = articles.Where(a => a.CreatedDate >= fromDate.Value)
                    .OrderByDescending(a => a.CreatedDate)
                    .ToList();
            }

            if (toDate.HasValue)
            {
                // include the full day of "toDate"
                var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                articles = articles.Where(a => a.CreatedDate <= endOfDay)
                    .OrderByDescending(a => a.CreatedDate)
                    .ToList();
            }
            // Pass data to View
            ViewBag.Categories = await _categoryService.GetAllCategories();
            ViewBag.Tags = await _tagService.GetAll();

            return View(articles);
        }

        [HttpPost]
        public async Task<IActionResult> AddArticle(NewsArticle model, [FromForm] List<int>? selectedTagIds)
        {
            var article = new NewsArticle();

            // Save tags mapping
            if (selectedTagIds != null && selectedTagIds.Any())
            {
                var tags = await _tagService.GetTagsByIds(selectedTagIds);
                article.Tags = tags;
                //await _newsArticleService.UpdateArticle(model);
            }

            var userId = HttpContext.Session.GetInt32("UserId");

            article.NewsStatus = Request.Form["NewsStatus"].Contains("true");
            article.NewsTitle = model.NewsTitle;
            article.Headline = model.Headline;
            article.NewsContent = model.NewsContent;
            article.NewsSource = model.NewsSource;
            article.CategoryId = model.CategoryId;
            article.CreatedById = (short?)userId;
            article.UpdatedById = (short?)userId;

            await _newsArticleService.AddArticle(model);

            TempData["Success"] = "Article created successfully!";

            //TempData["Error"] = "Failed to create article. Please check the input.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> EditArticle(NewsArticle model, [FromForm] List<int>? selectedTagIds)
        {
            var article = await _newsArticleService.GetArticleById(model.NewsArticleId);

            if (article == null)
            {
                TempData["Error"] = "Article not found.";
                return RedirectToAction("Index");
            }
            var userId = HttpContext.Session.GetInt32("UserId");

            // Update main fields
            article.NewsTitle = model.NewsTitle;
            article.Headline = model.Headline;
            article.NewsContent = model.NewsContent;
            article.NewsSource = model.NewsSource;
            article.CategoryId = model.CategoryId;
            article.NewsStatus = Request.Form["NewsStatus"].Contains("true");
            article.UpdatedById = (short?)userId;

            // Update tag relations
            article.Tags.Clear();
            if (selectedTagIds != null && selectedTagIds.Any())
            {
                var tags = await _tagService.GetTagsByIds(selectedTagIds);
                article.Tags = tags;
            }

            await _newsArticleService.UpdateArticle(article);
            TempData["Success"] = "Article updated successfully!";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> DeleteArticle(string id)
        {
            var article = await _newsArticleService.GetArticleById(id);
            if (article == null)
            {
                TempData["Error"] = "Article not found.";
                return RedirectToAction("Index");
            }
            await _newsArticleService.DeleteArticle(id);
            TempData["Success"] = "Article deleted successfully!";
            return RedirectToAction("Index");
        }
        [HttpGet]
        [Route("Article/Duplicate/{id}")]
        public async Task<IActionResult> Duplicate()
        {
            var article = await _newsArticleService.GetArticleById(Request.RouteValues["id"]?.ToString() ?? "");
            if (article == null)
            {
                TempData["Error"] = "Article not found.";
                return RedirectToAction("Index");
            }
            var userId = HttpContext.Session.GetInt32("UserId");
            var newArticle = new NewsArticle
            {
                NewsTitle = article.NewsTitle + " (Copy)",
                Headline = article.Headline,
                NewsContent = article.NewsContent,
                NewsSource = article.NewsSource,
                CategoryId = article.CategoryId,
                NewsStatus = article.NewsStatus,
                CreatedById = (short?)userId,
                UpdatedById = (short?)userId,
                Tags = new List<Tag>(article.Tags) // Copy tags
            };
            await _newsArticleService.AddArticle(newArticle);
            TempData["Success"] = "Article duplicated successfully!";

            return RedirectToAction("Index");
        }
    }
}
