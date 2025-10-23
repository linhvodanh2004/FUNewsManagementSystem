using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public interface INewsArticleRepository
    {
        Task<List<NewsArticle>> FindAllActiveArticle();
        Task<List<NewsArticle>> FindAllArticles();
        Task AddArticle(NewsArticle article);
        Task UpdateArticle(NewsArticle article);
        Task<NewsArticle?> FindArticleById(string id);
        Task DeleteArticle(string id);
        Task<List<NewsArticle>> GetRelatedArticlesAsync(string currentNewsId, short? categoryId);

    }
}
