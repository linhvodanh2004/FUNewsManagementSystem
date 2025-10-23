using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;

namespace BusinessLogic.Services
{
    public interface ITagService
    {
        Task<List<Tag>> GetAll();
        Task<List<Tag>?> GetTagsByIds(List<int> ids);
        Task<List<Tag>> GetTagsByArticleId(string articleId);
        Task AddTagAsync(Tag tag);
        Task EditTagAsync(Tag tag);
        Task DeleteTagAsync(int tagId);
    }
}
