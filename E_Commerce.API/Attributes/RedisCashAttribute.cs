using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes
{
    public class RedisCashAttribute : ActionFilterAttribute
    {
        private readonly int durationSeconds;
        public RedisCashAttribute(int durationSeconds)
        {
            this.durationSeconds = durationSeconds;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICachService>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            var data = await cacheService.GetCacheAsync(cacheKey);

            if (!string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            var executedContext = await next.Invoke();

            if (executedContext.Result is OkObjectResult { Value : not null } ok )
            {
                await cacheService.SetCacheAsync(cacheKey, ok.Value , TimeSpan.FromSeconds(durationSeconds));
            }

           
        }

        private static string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);
            if (request.Query.Any())
            { 
                key.Append("?");
            
                foreach (var (k,v) in request.Query.OrderBy(x => x.Key))
                {
                    key .Append(k).Append("=").Append(v).Append("&");

                }
            
            }
            return key.ToString();
        }
    }
}
