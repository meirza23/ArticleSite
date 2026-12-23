using Microsoft.AspNetCore.Mvc.Filters;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Web.Filters.ArticleVisitors
{
    public class ArticleVisitorFilter : IAsyncActionFilter
    {
        private readonly IUnitOfWork unitOfWork;

        public ArticleVisitorFilter(IUnitOfWork unitOfWork)
                {
            this.unitOfWork = unitOfWork;
        }

        public bool Disable {  get; set; }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var ip = context.HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "bilinmiyor";
            var userAgent = context.HttpContext.Request.Headers["User-Agent"].ToString();

            var visitors = await unitOfWork.GetRepository<Visitor>().GetAllAsync(x => x.IpAddress == ip);

            if (visitors.Count == 0)
            {
                await unitOfWork.GetRepository<Visitor>().AddAsync(new Visitor(ip, userAgent));
                await unitOfWork.SaveAsync();
            }

            await next();
        }
    }
}
