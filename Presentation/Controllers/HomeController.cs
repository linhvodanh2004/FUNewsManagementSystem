using System.Diagnostics;
using BusinessLogic.Services;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models;

namespace Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly INewsArticleService _newsArticleService;
        private readonly ITagService _tagService;

        public HomeController(ILogger<HomeController> logger, INewsArticleService newsArticleService, ITagService tagService)
        {
            _logger = logger;
            _newsArticleService = newsArticleService;
            _tagService = tagService;
        }

        public async Task<IActionResult> Index(int? categoryId, int? tagId)
        {
            var articles = await _newsArticleService.GetAllActiveArticles();
            var tags = await _tagService.GetAll();
            if (categoryId.HasValue)
            {
                articles = articles
                    .Where(a => a.CategoryId == categoryId.Value)
                    .ToList();
            }
            if (tagId.HasValue)
            {
                articles = articles
                    .Where(a => a.Tags.Any(t => t.TagId == tagId.Value))
                    .ToList();
            }
            ViewBag.Tags = tags;
            
            return View(articles);
        }

        [HttpGet("Home/Article/{id}")]
        public async Task<IActionResult> Article(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Index");

            // Get main article
            var article = await _newsArticleService.GetArticleById(id);
            if (article == null || article.NewsStatus != true)
                return NotFound();

            // Get related articles
            var relatedArticles = await _newsArticleService.GetRelatedArticlesAsync(id, article.CategoryId);

            ViewBag.RelatedArticles = relatedArticles;
            return View(article);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
