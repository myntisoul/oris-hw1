using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniHttpServer.Controllers
{
    using oris_hw1.framework.core;
    using System.Net;

    [HttpController]
    public class CookieController : BaseController
    {
        [HttpGET]
        public IHttpResult Set()
        {
            Context.Response.AppendHeader("Set-Cookie", "testCookie=HelloWorld; Max-Age=1800; Path=/; HttpOnly");

            return Html("<h1>Cookie установлена</h1>");
        }

        [HttpGET]
        public IHttpResult Get()
        {
            string? value =
                Context.Request.Cookies["testCookie"]?.Value;

            return Json(new
            {
                Value = value
            });
        }

        [HttpGET]
        public IHttpResult Delete()
        {
            var cookie = new Cookie(
                "testCookie",
                string.Empty,
                "/")
            {
                Expires = DateTime.UtcNow.AddDays(-1)
            };

            Context.Response.SetCookie(cookie);

            return Html("<h1>Cookie удалена</h1>");
        }
    }
}
