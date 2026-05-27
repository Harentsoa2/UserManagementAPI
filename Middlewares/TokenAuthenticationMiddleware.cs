using System.Net;
using System.Text.Json;

namespace UserManagementAPI.Middlewares;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;

    public TokenAuthenticationMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Allow Swagger and the app root without a token for easier testing.
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path == "/")
        {
            await _next(context);
            return;
        }

        var authorizationHeader = context.Request.Headers.Authorization.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(authorizationHeader) ||
            !authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "Unauthorized request blocked: missing or invalid Authorization header for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await WriteUnauthorizedResponseAsync(context, "Missing or invalid Authorization header.");
            return;
        }

        var token = authorizationHeader["Bearer ".Length..].Trim();
        var validToken = _configuration["ApiToken"];

        if (string.IsNullOrWhiteSpace(validToken) || token != validToken)
        {
            _logger.LogWarning(
                "Unauthorized request blocked: invalid token for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await WriteUnauthorizedResponseAsync(context, "Invalid token.");
            return;
        }

        await _next(context);
    }

    private static async Task WriteUnauthorizedResponseAsync(HttpContext context, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

        var response = new
        {
            error = "Unauthorized",
            message
        };

        var jsonResponse = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(jsonResponse);
    }
}
