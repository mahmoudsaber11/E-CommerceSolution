using E_Commerce.Services_Abstraction.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace E_Commerce.Presentation.Attributies;

public class RedisCacheAttribute : ActionFilterAttribute
{
    private readonly int _durationInMin;

    public RedisCacheAttribute(int DurationInMin =10)
    {
        _durationInMin = DurationInMin;
    }
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
       var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
       var chacheKey = CreateCacheKey(context.HttpContext.Request);
        var chacheValue = await cacheService.GetAsync(chacheKey);
        if(chacheValue is not null)
        {
            context.Result = new ContentResult()
            {
                Content = chacheValue,
                ContentType = "application/json",
                StatusCode = StatusCodes.Status200OK
            };
            return;
        } 
        var executedContext = await next.Invoke();
        if(executedContext.Result is OkObjectResult result)
        {
            await cacheService.SetAsync(chacheKey, result.Value!, TimeSpan.FromMinutes(_durationInMin));
        }
    }


    private string CreateCacheKey(HttpRequest request)
    {
        StringBuilder key = new StringBuilder();
        key.Append(request.Path);
        foreach(var item in request.Query.OrderBy(x => x.Key))
        {
            key.Append($"|{item.Key}-{item.Value}");

        }
        return key.ToString();
    }
}
