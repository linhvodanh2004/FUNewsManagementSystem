using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.impl
{
    public class TagRepository : ITagRepository
    {
        private readonly FunewsManagementContext _context;
        public TagRepository(FunewsManagementContext context)
        {
            _context = context;
        }

        public async Task<List<Tag>> GetAll()
        {
            return await _context.Tags
                .Include(t => t.NewsArticles)
                .ToListAsync();
        }
        public async Task<List<Tag>?> GetTagsByIds(List<int> ids)
        {
            return await _context.Tags
                .Where(t => ids.Contains(t.TagId))
                .ToListAsync();
        }
        public async Task<List<Tag>> GetTagsByByArticleId(string articleId)
        {
            var article = await _context.Tags
                .Where(t => t.NewsArticles.Any(na => na.NewsArticleId == articleId))
                .Select(t => new Tag
                {
                    TagId = t.TagId,
                    TagName = t.TagName,
                    Note = t.Note
                })
                .ToListAsync();
            return article;
        }

        public async Task<bool> ExistByName(string tagName)
        {
            return  await _context.Tags.AnyAsync(t => t.TagName == tagName);
        }

        public async Task<Tag> GetTagById(int tagId)
        {
            var tag = await _context.Tags
                .Include(t => t.NewsArticles)
                .FirstOrDefaultAsync(t => t.TagId == tagId);
            if (tag == null)
            {
                throw new InvalidOperationException($"Tag with ID {tagId} not found.");
            }
            return tag;
        }
        public async Task AddTag(Tag tag)
        {
            var maxId = await _context.Tags.MaxAsync(t => (int?)t.TagId) ?? 0;
            tag.TagId = maxId + 1;
            await _context.Tags.AddAsync(tag);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateTag(Tag tag)
        {
            _context.Tags.Update(tag);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteTag(int tagId)
        {
            var tag = await GetTagById(tagId);
            if (tag != null)
            {
                _context.Tags.Remove(tag);
                await _context.SaveChangesAsync();
            }
        }
    }
}
