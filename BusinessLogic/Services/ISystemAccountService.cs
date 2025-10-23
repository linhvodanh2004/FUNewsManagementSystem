using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;

namespace BusinessLogic.Services
{
    public interface ISystemAccountService
    {
        Task<List<SystemAccount>> GetAllSystemAccounts();
        Task<SystemAccount?> GetById(short id);
        Task AddAsync(SystemAccount account);
        Task UpdateAsync(SystemAccount account);
        Task DeleteAsync(short id);
        Task<bool> ExistsByEmail(string email);
        Task ChangePassword(string email, string oldPassword, string newPassword);
        Task<List<SystemAccount>> FilterAccount(string? search, int? roleId);
    }
}
