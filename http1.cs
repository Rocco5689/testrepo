using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace proj1;

public class http1
{
    private readonly ILogger<http1> _logger;

    public http1(ILogger<http1> logger)
    {
        _logger = logger;
    }

    [Function("http1")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        string requestBody = string.Empty;
            req.Body.Position = 0; // Reset position to read body
            using (var reader = new StreamReader(
                req.Body,
                encoding: System.Text.Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true))
            {
                requestBody = await reader.ReadToEndAsync();
            }
            _logger.LogInformation("Request Body: {RequestBody}", requestBody);

        return new OkObjectResult("Welcome to Azure Functions!");
    }
}
