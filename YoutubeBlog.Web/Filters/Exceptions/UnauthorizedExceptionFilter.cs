using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace YoutubeBlog.Web.Filters.Exceptions
{
    public class UnauthorizedExceptionFilter : IExceptionFilter
    {

        public void OnException(ExceptionContext context) {

            if (context.Exception is UnauthorizedAccessException) {
                context.Result = new ForbidResult();
                context.ExceptionHandled = true;
            }
        }


    }
}
