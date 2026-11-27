using oris_hw1.framework.core;
using System.Net;
using System.Runtime.InteropServices;

[HttpController("auth")]
public class AuthController : BaseController
{
    [HttpPOST]
    public IHttpResult Login(string login, string password)
    {
        Console.WriteLine("FEWPFPWFPKWEOPFGKOPW");
        const string testLogin = "student";
        const string testPassword = "test123";

        if (login != testLogin ||
            password != testPassword)
        {
            Console.WriteLine("НЕПРАВИЛЬНАА");
            return new JsonResult(
                new
                {
                    Success = false,
                    Message = "Неверный логин или пароль"
                });
        }
        Console.WriteLine("ПРАВИЛЬНАА");

        int userId = 1;

        string sessionId =
            SessionService.CreateSession(userId);

        var cookie = new Cookie(
            "sessionId",
            sessionId,
            "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddMinutes(30)
        };

        Context.Response.SetCookie(cookie);

        return Json(new
        {
            Success = true,
            Message = "Вход выполнен"
        });
    }
    [HttpPOST]
    public IHttpResult Logout()
    {
        string? sessionId =
            Context.Request.Cookies["sessionId"]?.Value;

        SessionService.RemoveSession(sessionId);

        var cookie = new Cookie(
            "sessionId",
            string.Empty,
            "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddDays(-1)
        };

        Context.Response.SetCookie(cookie);
        return Json(new
        {
            Success = true,
            Message = "Выход выполнен"
        });
    }

    [HttpGET]
    [Authorize]
    public string Profile()
    {
        return "<h1>Профиль пользователя</h1>" +
            "<form action=\"/auth/logout\" method=\"post\"><button type=\"submit\">Выйти</button></form>";
    }
}