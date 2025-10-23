using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public interface ITagRepository
    {
        Task<List<Tag>> GetAll();
        Task<List<Tag>?> GetTagsByIds(List<int> ids);
        Task<List<Tag>> GetTagsByByArticleId(string articleId);
        Task<bool> ExistByName(string tagName);
        Task<Tag> GetTagById(int tagId);
        Task AddTag(Tag tag);
        Task UpdateTag(Tag tag);
        Task DeleteTag(int tagId);
    }
}
