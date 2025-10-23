using BusinessLogic.Services;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;

namespace Presentation.Controllers
{
    [AdminAuthoize]
    public class AccountController : Controller
    {
        private readonly ISystemAccountService _systemAccountService;

        public AccountController(ISystemAccountService systemAccountService)
        {
            _systemAccountService = systemAccountService;
        }

        public async Task<IActionResult> Index(int? roleId, string? search)
        {
            var accounts = (roleId != null || !string.IsNullOrEmpty(search)) ?
                await _systemAccountService.FilterAccount(search, roleId) :
                await _systemAccountService.GetAllSystemAccounts();
            return View(accounts);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAccount(short id)
        {
            var account = await _systemAccountService.GetById(id);
            if (account.NewsArticles != null && account.NewsArticles.Any())
            {
                TempData["Error"] = "Cannot delete account with associated news articles.";
                return RedirectToAction("Index");
            }
            await _systemAccountService.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddAccount(string AccountName, string AccountEmail, string AccountPassword, int AccountRole)
        {
            if (await _systemAccountService.ExistsByEmail(AccountEmail))
            {
                TempData["Error"] = "Email already exists.";
                return RedirectToAction("Index");
            }
            var newAccount = new DataAccess.Models.SystemAccount
            {
                AccountEmail = AccountEmail,
                AccountPassword = AccountPassword,
                AccountName = AccountName,
                AccountRole = AccountRole
            };
            await _systemAccountService.AddAsync(newAccount);
            TempData["Success"] = "Account added successfully.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> EditAccount(short AccountId, string AccountName, string AccountEmail, int AccountRole)
        {
            var account = await _systemAccountService.GetById(AccountId);
            if (account == null)
            {
                TempData["Error"] = "Account not found.";
                return RedirectToAction("Index");
            }
            if (account.AccountEmail != AccountEmail && await _systemAccountService.ExistsByEmail(AccountEmail))
            {
                TempData["Error"] = "Email already exists.";
                return RedirectToAction("Index");
            }
            account.AccountName = AccountName;
            account.AccountEmail = AccountEmail;
            account.AccountRole = AccountRole;
            await _systemAccountService.UpdateAsync(account);
            TempData["Success"] = "Account updated successfully.";
            return RedirectToAction("Index");
        }
    }
}
