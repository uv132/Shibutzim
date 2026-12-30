using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Shibutzim.Filters
{
    public class RequireLoginFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();

            // מאפשרים גישה חופשית למסכי ההתחברות, הרשמה, שכחתי סיסמה ואיפוס סיסמה
            if (string.Equals(controllerName, "Account", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // מאפשרים גישה גם לדף השגיאה הכללי כדי שלא תיווצר לולאה
            if (string.Equals(controllerName, "Home", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(actionName, "Error", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var session = context.HttpContext.Session;
            var isLoggedIn =
                session.GetInt32("CandidateId").HasValue ||
                session.GetString("IsAuthorized") == "true";

            if (!isLoggedIn)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
