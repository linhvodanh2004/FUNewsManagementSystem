using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;

namespace DataAccess.Repositories
{
    public interface ISystemAccountRepository
    {
        Task<SystemAccount> GetByEmailAndPassword(string email, string password);
        Task<List<SystemAccount>> GetAllSystemAccounts();
        Task<SystemAccount?> GetById(short id);
        Task AddAsync(SystemAccount account);
        Task UpdateAsync(SystemAccount account);
        Task DeleteAsync(short id);
        Task<bool> ExistsByEmail(string email);
        Task<SystemAccount> GetByEmail(string email);
        Task<List<SystemAccount>> filterSystemAccount(string? search, int? roleId);
    }
}
