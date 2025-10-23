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
    public class AuthService : IAuthService
    {
        private readonly ISystemAccountRepository _systemAccountRepository;
        private readonly AdminAccount _adminAccount;
        public AuthService(ISystemAccountRepository systemAccountRepository, IOptions<AdminAccount> options)
        {
            _systemAccountRepository = systemAccountRepository;
            _adminAccount = options.Value;
        }
        public async Task<SystemAccount> handleLogin(string email, string password)
        {
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password))
            {
                var user = await _systemAccountRepository.GetByEmailAndPassword(email, password);
                return user;
            }
            return null;
        }
        public bool isAdmin(string email, string password)
        {
            return (email == _adminAccount.AccountEmail && password == _adminAccount.AccountPassword);
        }
    }
}
