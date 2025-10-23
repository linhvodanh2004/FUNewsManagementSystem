using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.Services;
using DataAccess.Models;
using DataAccess.Repositories;
using DataAccess.Repositories.impl;

namespace BusinessLogic.Services.impl
{
    public class NewsArticleService : INewsArticleService
    {
        private readonly INewsArticleRepository _newsArticleRepository;
        public NewsArticleService(INewsArticleRepository newsArticleRepository)
        {
            _newsArticleRepository = newsArticleRepository;
        }

        public async Task<List<NewsArticle>> GetAllActiveArticles()
        {
            return await _newsArticleRepository.FindAllActiveArticle();
        }

        public async Task<List<NewsArticle>> GetAllArticles()
        {
            return await _newsArticleRepository.FindAllArticles();
        }
        public async Task AddArticle(NewsArticle article)
        {
            //var articles = await _newsArticleRepository.FindAllArticles();
            //var id = IdentityUtils.GenerateNewId(articles, a => a.NewsArticleId);
            //article.NewsArticleId = id;
            await _newsArticleRepository.AddArticle(article);
        }
        public async Task UpdateArticle(NewsArticle article)
        {
            await _newsArticleRepository.UpdateArticle(article);
        }
        public async Task<NewsArticle?> GetArticleById(string id)
        {
            return await _newsArticleRepository.FindArticleById(id);
        }
        public async Task DeleteArticle(string id)
        {
            await _newsArticleRepository.DeleteArticle(id);
        }

        public async Task<List<NewsArticle>> GetRelatedArticlesAsync(string id, short? categoryId)
        {
            return await _newsArticleRepository.GetRelatedArticlesAsync(id, categoryId);
        }
    }
}
