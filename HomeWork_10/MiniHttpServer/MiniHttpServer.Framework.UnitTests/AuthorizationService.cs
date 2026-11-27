using MiniHttpServer.Framework.Authentication;
using oris_hw1.framework.core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.UnitTests
{
    public class AuthorizationService
    {
        public IUserSessionService _sessionService;
        public AuthorizationService(IUserSessionService sessionService) { _sessionService = sessionService; }
        public bool IsAuthorized(Type controllerType, MethodInfo method, string? sessionId)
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
}
