using MiniHttpServer.Framework.Authentication;
using System.Net;

namespace oris_hw1.framework.core;
public abstract class BaseController
{

    protected HtmlResult Html(string text) => new HtmlResult(text);
    protected JsonResult Json(object? value) => new JsonResult(value);

    protected HttpListenerContext Context { get; private set; }
        = null!;

    protected IUserSessionService SessionService
    {
        get;
        private set;
    } = null!;

    /// <summary>
    /// Инициализирует контроллер для текущего запроса.
    /// </summary>
    /// <param name="context">
    /// Контекст HTTP-запроса.
    /// </param>
    /// <param name="sessionService">
    /// Сервис пользовательских сеансов.
    /// </param>
    public void Initialize(
        HttpListenerContext context,
        IUserSessionService sessionService)
    {
        Context = context;
        SessionService = sessionService;
    }
}
