using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessLogic.Services;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml; // Only if you want Excel export
using System.IO;
using Presentation.Attributes;

namespace Presentation.Controllers
{
    [AdminAuthoize]
    public class ReportController : Controller
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly ISystemAccountService _accountService;

        public ReportController(INewsArticleService newsArticleService,
                                ICategoryService categoryService,
                                ISystemAccountService accountService)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
            _accountService = accountService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
        {
            var articles = await _newsArticleService.GetAllArticles();

            // 🕒 Filter by CreatedDate
            if (fromDate.HasValue)
                articles = articles.Where(a => a.CreatedDate >= fromDate.Value).ToList();

            if (toDate.HasValue)
            {
                var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                articles = articles.Where(a => a.CreatedDate <= endOfDay).ToList();
            }

            // 📂 Group by Category
            var groupByCategory = articles
                .GroupBy(a => a.CategoryId)
                .Select(g => new
                {
                    CategoryId = g.Key,
                    CategoryName = g.FirstOrDefault()?.Category?.CategoryName ?? "Uncategorized",
                    Count = g.Count()
                })
                .ToList();

            // 👤 Group by Author
            var groupByAuthor = articles
                .GroupBy(a => a.CreatedById)
                .Select(g => new
                {
                    AuthorId = g.Key,
                    AuthorName = g.FirstOrDefault()?.CreatedBy?.AccountName ?? "Unknown",
                    Count = g.Count()
                })
                .ToList();

            // ✅ Group by Status
            var groupByStatus = articles
                .GroupBy(a => a.NewsStatus ?? false)
                .Select(g => new
                {
                    Status = g.Key ? "Active" : "Inactive",
                    Count = g.Count()
                })
                .ToList();

            // 📊 Totals
            var totalActive = articles.Count(a => a.NewsStatus == true);
            var totalInactive = articles.Count(a => a.NewsStatus == false);

            // Sort newest first
            articles = articles.OrderByDescending(a => a.CreatedDate).ToList();

            ViewBag.GroupByCategory = groupByCategory;
            ViewBag.GroupByAuthor = groupByAuthor;
            ViewBag.GroupByStatus = groupByStatus;
            ViewBag.TotalActive = totalActive;
            ViewBag.TotalInactive = totalInactive;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            return View(articles);
        }
    }
}
