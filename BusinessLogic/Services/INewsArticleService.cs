using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;

namespace BusinessLogic.Services
{
    public interface INewsArticleService
    {
        Task<List<NewsArticle>> GetAllActiveArticles();
        Task<List<NewsArticle>> GetAllArticles();
        Task AddArticle(NewsArticle article);
        Task UpdateArticle(NewsArticle article);
        Task<NewsArticle?> GetArticleById(string id);
        Task DeleteArticle(string id);
        Task<List<NewsArticle>> GetRelatedArticlesAsync(string id, short? categoryId);
    }
}
