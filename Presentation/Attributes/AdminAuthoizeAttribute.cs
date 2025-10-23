using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Attributes
{
    public class AdminAuthoizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = context.HttpContext.Session.GetInt32("Role");
            var email = context.HttpContext.Session.GetString("Email");
            if (role > 0 || string.IsNullOrEmpty(email))
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Auth", null);
            }

            base.OnActionExecuting(context);
        }
    }
}
