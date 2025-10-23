using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;
using DataAccess.Repositories;
using DataAccess.Repositories.impl;
using Microsoft.Extensions.Options;
using Presentation.Models;

namespace BusinessLogic.Services.impl
{
    public class SystemAccountService : ISystemAccountService
    {
        private readonly ISystemAccountRepository _systemAccountRepository;
        private readonly AdminAccount _adminAccount;
        public SystemAccountService(ISystemAccountRepository systemAccountRepository, IOptions<AdminAccount> options)
        {
            _systemAccountRepository = systemAccountRepository;
            _adminAccount = options.Value;
        }
        public async Task<List<SystemAccount>> GetAllSystemAccounts()
        {
            return await _systemAccountRepository.GetAllSystemAccounts();
        }
        public Task<SystemAccount?> GetById(short id) => _systemAccountRepository.GetById(id);
        public async Task AddAsync(SystemAccount account)
        {
            //var accounts = await _systemAccountRepository.GetAllSystemAccounts();
            //var id = IdentityUtils.GenerateNewId(accounts, a => a.AccountId);
            //account.AccountId = id;
            await _systemAccountRepository.AddAsync(account);
        }
        public Task UpdateAsync(SystemAccount account) => _systemAccountRepository.UpdateAsync(account);
        public Task DeleteAsync(short id) => _systemAccountRepository.DeleteAsync(id);
        public async Task<bool> ExistsByEmail(string email)
        {
            var existsInRepository = await _systemAccountRepository.ExistsByEmail(email);
            return existsInRepository || email == _adminAccount.AccountEmail;
        }

        public async Task ChangePassword(string email, string oldPassword, string newPassword)
        {
            var account = await _systemAccountRepository.GetByEmail(email);
            if (account == null)
            {
                throw new Exception("Account not found");
            }
            if (account.AccountPassword != oldPassword)
            {
                throw new Exception("Old password is incorrect");
            }
            account.AccountPassword = newPassword;
            await _systemAccountRepository.UpdateAsync(account);
        }
        public async Task<List<SystemAccount>> FilterAccount(string? name, int? roleId)
        {
            return await _systemAccountRepository.filterSystemAccount(name, roleId);
        }
    }
}
