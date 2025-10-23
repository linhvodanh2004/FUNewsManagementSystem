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
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;
        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<List<Tag>> GetAll()
        {
            return await _tagRepository.GetAll();
        }
        public async Task<List<Tag>?> GetTagsByIds(List<int> ids)
        {
            return await _tagRepository.GetTagsByIds(ids);
        }
        public async Task<List<Tag>> GetTagsByArticleId(string articleId)
        {
            return await _tagRepository.GetTagsByByArticleId(articleId);
        }

        public async Task AddTagAsync(Tag tag)
        {
            if (string.IsNullOrWhiteSpace(tag.TagName))
            {
                throw new ArgumentException("Tag name cannot be empty.");
            }
            if (await _tagRepository.ExistByName(tag.TagName))
            {
                throw new ArgumentException("Tag name already exists.");
            }
            // Add tag to the database
            await _tagRepository.AddTag(tag);
        }

        public async Task EditTagAsync(Tag tag)
        {
            var existingTag = await _tagRepository.GetTagById(tag.TagId);
            if (existingTag == null)
            {
                throw new ArgumentException("Tag not found.");
            }
            if (string.IsNullOrWhiteSpace(tag.TagName))
            {
                throw new ArgumentException("Tag name cannot be empty.");
            }
            if (existingTag.TagName != tag.TagName && await _tagRepository.ExistByName(tag.TagName))
            {
                throw new ArgumentException("Tag name already exists.");
            }
            // Update tag details
            existingTag.TagName = tag.TagName;
            existingTag.Note = tag.Note;
            await _tagRepository.UpdateTag(existingTag);
        }

        public async Task DeleteTagAsync(int tagId)
        {
            var existingTag = await _tagRepository.GetTagById(tagId);
            if (existingTag == null)
            {
                throw new ArgumentException("Tag not found.");
            }
            if (existingTag.NewsArticles != null && existingTag.NewsArticles.Any())
            {
                throw new InvalidOperationException("Cannot delete tag associated with articles.");
            }
            await _tagRepository.DeleteTag(tagId);
        }
    }
}
