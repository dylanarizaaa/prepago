using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.RegularExpressions;

namespace _6.CajaInterTransversal.Seguridad
{
    public class ValidarQueryEstrictaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var rawQuery = context.HttpContext.Request.QueryString.Value ?? string.Empty;

            // Bloquea URL encoding (%XX) y notación hexadecimal (0x...)
            if (rawQuery.Contains("%") || Regex.IsMatch(rawQuery, @"=0x[0-9a-fA-F]+", RegexOptions.IgnoreCase))
            {
                context.Result = new BadRequestObjectResult(new
                {
                    error = true,
                    mensaje = "Caracteres o codificación no permitidos en los parámetros de consulta."
                });
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
