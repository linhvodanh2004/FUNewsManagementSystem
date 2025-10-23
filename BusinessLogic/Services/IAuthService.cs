using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models;

namespace BusinessLogic.Services
{
    public interface IAuthService
    {
        Task<SystemAccount> handleLogin(string email, string password);
        bool isAdmin (string email, string password);
    }
}
