using Microsoft.AspNetCore.Mvc;

using BusinessLogic.Services;
using Presentation.Attributes;
using DataAccess.Models;

namespace Presentation.Controllers
{
    [StaffAuthorize]
    public class TagController : Controller
    {
        private readonly ITagService _tagService;
        public TagController(ITagService tagService)
        {
            _tagService = tagService;
        }
        public async Task<IActionResult> Index(string? search)
        {
            var tags = await _tagService.GetAll();
            if (!string.IsNullOrEmpty(search))
            {
                tags = tags
                    .Where(t => t.TagName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            return View(tags);
        }
        [HttpPost]
        public async Task<IActionResult> AddTag(Tag tag)
        {
            try
            {
                await _tagService.AddTagAsync(tag);
                TempData["Success"] = "Tag created successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditTag(Tag tag)
        {
            try
            {
                await _tagService.EditTagAsync(tag);
                TempData["Success"] = "Tag updated successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteTag(int id)
        {
            try
            {
                await _tagService.DeleteTagAsync(id);
                TempData["Success"] = "Tag deleted successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}
