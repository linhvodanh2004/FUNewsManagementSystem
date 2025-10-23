using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Attributes
{
    public class SessionAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var email = context.HttpContext.Session.GetString("Email");
            if (string.IsNullOrEmpty(email))
            {
                context.Result = new Microsoft.AspNetCore.Mvc.RedirectToActionResult("Login", "Auth", null);
            }
            base.OnActionExecuting(context);
        }
    }
}
