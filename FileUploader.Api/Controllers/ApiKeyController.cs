using FileUploader.Core.Contract;
using Microsoft.AspNetCore.Mvc;

namespace FileUploader.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiKeyController(IApiKeyRepository _apiRepository) : ControllerBase
    {
        [HttpPost("generate-api")]
        public async Task<IActionResult> GenerateApiKey( Guid userId)
        {
            var newApiKey = await _apiRepository.CreateApiKeyAsync(userId);
            return Ok(new
            {
                message = "ApiKey generated successfully!",
                key = newApiKey.Key
            });
        }
    }
}
