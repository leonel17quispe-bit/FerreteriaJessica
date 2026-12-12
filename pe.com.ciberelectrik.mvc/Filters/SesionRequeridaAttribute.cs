using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace pe.com.ciberelectrik.mvc.Filters
{
    public class SesionRequeridaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(context.HttpContext.Session.GetString("usuario")))
            {
                context.Result = new RedirectToActionResult("Index", "Ingreso", null);
            }
        }
    }
}