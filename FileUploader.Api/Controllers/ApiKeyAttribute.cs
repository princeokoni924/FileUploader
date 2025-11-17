using FileUploader.Core.Contract;
using Microsoft.AspNetCore.Mvc.Filters;
namespace FileUploader.Api.Controllers
{
    [AttributeUsage(AttributeTargets.All)]
    public class ApiKeyAttribute : Attribute, IAsyncActionFilter
    {

        private const string APIKEY_HEADER_NAME = "z-api-key";
        private readonly ILogger<ApiKeyAttribute> _logger;
        private readonly IServiceProvider _serviceProvider;
        public ApiKeyAttribute(  ILogger<ApiKeyAttribute> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider=serviceProvider;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var apiRepository = scope.ServiceProvider.GetRequiredService<IApiKeyRepository>();

            if (!context.HttpContext.Request.Headers.TryGetValue(APIKEY_HEADER_NAME, out var extractedApiKey))
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.HttpContext.Response.WriteAsync("API key is missing");
                return;
            }
            

            var apiKey = await apiRepository.GetApiKeyAsync(extractedApiKey!);
            if (apiKey == null)
            {
                _logger.LogWarning("Unauthorized API key attempt: {Key}", extractedApiKey!);
                context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.HttpContext.Response.WriteAsync("Inactive or you're not authorized to use this service");
                return;
            }

            

              await next();
        }

        
    }
}
