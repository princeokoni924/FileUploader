using FileUploader.Core.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FileUploader.Infrastructure.MiddleWare
{
    public class ApiMiddleWare
    {
        private readonly RequestDelegate _next;
        private const string APIKEY_HEADER_NAME = "z-api-key";
        private readonly ILogger<ApiMiddleWare> _logger;
        // private readonly IServiceProvider _serviceProvider;

        public ApiMiddleWare(RequestDelegate next, ILogger<ApiMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
            // _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Create a scoped service lifetime for IApiKeyRepository
            using var scope = context.RequestServices.CreateScope();
            var apiRepository = scope.ServiceProvider.GetRequiredService<IApiKeyRepository>();

            if (!context.Request.Headers.TryGetValue(APIKEY_HEADER_NAME, out var extractedApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("API key is missing");
                return;
            }
            var creatApikey = await apiRepository.CreateApiKeyAsync(Guid.NewGuid());

            var apiKey = await apiRepository.GetApiKeyAsync(extractedApiKey!);
            if (apiKey == null)
            {
                _logger.LogWarning("Unauthorized API key attempt: {Key}", extractedApiKey!);
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Inactive or you're not authorized to use this service");
                return;
            }

            if (apiKey.ExpiredDate.HasValue && apiKey.ExpiredDate.Value < DateTime.UtcNow)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("API key expired");
                return;
            }

            await _next(context);
        }
    }
}
