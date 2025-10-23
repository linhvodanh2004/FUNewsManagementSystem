using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
namespace DataAccess.Repositories.impl
{
    public class NewsArticleRepository : INewsArticleRepository
    {
        private readonly FunewsManagementContext _context;
        public NewsArticleRepository(FunewsManagementContext context)
        {
            _context = context;
        }

        public async Task<List<NewsArticle>> FindAllActiveArticle()
        {
            return await _context.NewsArticles.Where(na => na.NewsStatus == true)
                .Include(na => na.Category)
                .Include(na => na.CreatedBy)
                .Include(na => na.Tags)
                .ToListAsync();
        }
        public async Task<List<NewsArticle>> FindAllArticles()
        {
            return await _context.NewsArticles
                .Include(na => na.Category)
                .Include(na => na.CreatedBy)
                .Include(na => na.Tags)
                .ToListAsync();
        }
        public async Task AddArticle(NewsArticle article)
        {
            //if (string.IsNullOrEmpty(article.NewsArticleId))
            //    article.NewsArticleId = Guid.NewGuid().ToString("N").Substring(0, 20);
            string maxIdString = _context.NewsArticles.Max(a => a.NewsArticleId);
            int newId = int.Parse(maxIdString) + 1;
            article.NewsArticleId = newId.ToString();
            _context.NewsArticles.Add(article);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateArticle(NewsArticle article)
        {
            _context.NewsArticles.Update(article);
            await _context.SaveChangesAsync();
        }
        public async Task<NewsArticle?> FindArticleById(string id)
        {
            return await _context.NewsArticles
                .Include(na => na.Category)
                .Include(na => na.CreatedBy)
                .Include(na => na.Tags)
                .FirstOrDefaultAsync(na => na.NewsArticleId == id);
        }
        public async Task DeleteArticle(string id)
        {
            var article = await _context.NewsArticles.FindAsync(id);
            if (article != null)
            {
                article.Tags.Clear(); // Clear tag associations
                _context.NewsArticles.Remove(article);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<NewsArticle>> GetRelatedArticlesAsync(string currentNewsId, short? categoryId)
        {
            // Get all article IDs sharing the same tags
            var tagRelatedIds = await _context.NewsArticles
                .Where(n => n.Tags.Any(t => t.NewsArticles.Any(na => na.NewsArticleId == currentNewsId)))
                .Select(n => n.NewsArticleId)
                .ToListAsync();

            var relatedArticles = await _context.NewsArticles
                .Where(n => n.NewsStatus == true &&
                           (n.CategoryId == categoryId || tagRelatedIds.Contains(n.NewsArticleId)) &&
                           n.NewsArticleId != currentNewsId)
                .OrderByDescending(n => n.CreatedDate)
                .Take(3)
                .ToListAsync();

            return relatedArticles;
        }
    }
}
