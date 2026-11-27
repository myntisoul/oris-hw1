using MiniHttpServer.Framework.Authentication;
using System.Net;
using System.Reflection;
namespace oris_hw1.framework.core;
public sealed class ControllersHandler : RequestHandler
{
    private readonly HttpServer _server;
    private readonly IUserSessionService _sessionService;
    public ControllersHandler(HttpServer server, IUserSessionService sessionService) { _server = server; _sessionService = sessionService; }
    public override async Task<bool> HandleAsync(HttpListenerContext context)
    {
        using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
        var body = await reader.ReadToEndAsync();

        var result = await _server.TryRoute(context.Request.HttpMethod, 
            context.Request.Url?.AbsolutePath ?? "/", body, context.Request.QueryString, context, IsAuthorized);

        if (!result.isHandled) return await base.HandleAsync(context);
        context.Response.StatusCode = result.code;
        if (result.httpResult != null)
        {
            await result.httpResult.ExecuteAsync(context.Response);
            return true;
        }

        var bytes = System.Text.Encoding.UTF8.GetBytes(result.responseHtml);
        context.Response.ContentType = "text/html; charset=utf-8";
        context.Response.ContentLength64 = bytes.Length;
        await context.Response.OutputStream.WriteAsync(bytes);
        return true;
    }

    public bool IsAuthorized(
    Type controllerType,
    MethodInfo method,
    string? sessionId)
    {
        bool requiresAuthorization =
            controllerType.IsDefined(
                typeof(AuthorizeAttribute), true)
            || method.IsDefined(
                typeof(AuthorizeAttribute), true);

        if (!requiresAuthorization)
            return true;

        int? userId = _sessionService.GetUserId(sessionId);

        return userId.HasValue;
    }
}
