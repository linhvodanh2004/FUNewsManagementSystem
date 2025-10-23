using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.impl
{
    public class SystemAccountRepository : ISystemAccountRepository
    {
        private readonly FunewsManagementContext _context;
        public SystemAccountRepository(FunewsManagementContext context)
        {
            _context = context;
        }
        public async Task<SystemAccount?> GetByEmailAndPassword(string email, string password)
        {
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password))
            {
                var user = await _context.SystemAccounts.FirstOrDefaultAsync(u => u.AccountEmail == email && u.AccountPassword == password);
                return user;
            }
            return null;
        }
        public async Task<List<SystemAccount>> GetAllSystemAccounts()
        {
            return await _context.SystemAccounts
                .Include(a => a.NewsArticles)
                .ToListAsync();
        }
        public async Task<SystemAccount?> GetById(short id)
        {
            return await _context.SystemAccounts
                .Include(a => a.NewsArticles)
                .FirstOrDefaultAsync(a => a.AccountId == id);
        }

        public async Task AddAsync(SystemAccount account)
        {
            await _context.SystemAccounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SystemAccount account)
        {
            _context.SystemAccounts.Update(account);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(short id)
        {
            var account = await _context.SystemAccounts.FindAsync(id);
            if (account != null)
            {
                _context.SystemAccounts.Remove(account);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsByEmail(string email)
        {
            return await _context.SystemAccounts.AnyAsync(a => a.AccountEmail == email);
        }

        public async Task<SystemAccount> GetByEmail(string email)
        {
            return await _context.SystemAccounts.FirstOrDefaultAsync(a => a.AccountEmail == email);
        }
        public async Task<List<SystemAccount>> filterSystemAccount(string? search, int? roleId)
        {
            var query = _context.SystemAccounts.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a => a.AccountName.Contains(search) || a.AccountEmail.Contains(search));
            }
            if (roleId.HasValue)
            {
                query = query.Where(a => a.AccountRole == roleId.Value);
            }
            return await query
                .Include(a => a.NewsArticles)
                .ToListAsync();
        }
    }
}
