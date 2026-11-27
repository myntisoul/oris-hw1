using MiniHttpServer.Services.Authentication;
using oris_hw1.framework.core;

namespace MiniHttpServer.Framework.UnitTests;

[TestClass]
public class UserSessionServiceTests
{
    [TestMethod]
    public void CreateSessionTest()
    {
        var sessionService = new UserSessionService();
        string sessionId = sessionService.CreateSession(1);
        Assert.IsFalse(string.IsNullOrWhiteSpace(sessionId));
    }

    [TestMethod]
    public void GetUserIdTest()
    {
        var sessionService = new UserSessionService();
        string sessionId = sessionService.CreateSession(1);
        int? userId = sessionService.GetUserId(sessionId);
        Assert.IsNotNull(userId);
    }

    [TestMethod]
    public void GetNullOnWrongSessionIdTest()
    {
        var sessionService = new UserSessionService();
        string sessionId = sessionService.CreateSession(1);
        int? userId = sessionService.GetUserId("0");
        Assert.IsNull(userId);
    }

    [TestMethod]
    public void GetNullOnExpiredSessionTest()
    {
        var sessionService = new UserSessionService(TimeSpan.FromMilliseconds(-1));
        string sessionId = sessionService.CreateSession(1);
        int? userId = sessionService.GetUserId(sessionId);
        Assert.IsNull(userId);
    }

    [TestMethod]
    public void GetNullOnRemovedSessionTest()
    {
        var sessionService = new UserSessionService();
        string sessionId = sessionService.CreateSession(1);
        sessionService.RemoveSession(sessionId);
        int? userId = sessionService.GetUserId(sessionId);
        Assert.IsNull(userId);
    }

    [TestMethod]
    public void CompareUniqueSessionsIDTest()
    {
        var sessionService = new UserSessionService();
        string sessionId1 = sessionService.CreateSession(1);
        string sessionId2 = sessionService.CreateSession(2);
        Assert.AreNotEqual(sessionId1, sessionId2);
    }

    [TestMethod]
    public void ProtectedMethodHasAuthorizeAttribute()
    {
        var method = typeof(TestController)
            .GetMethod(nameof(TestController.ProtectedMethod));
        bool hasAttribute = method!.IsDefined(
            typeof(AuthorizeAttribute),
            true
        );
        Assert.IsTrue(hasAttribute);
    }

    [TestMethod]
    public void PublicMethodHasNoAuthorizeAttribute()
    {
        var method = typeof(TestController)
            .GetMethod(nameof(TestController.PublicMethod));

        bool hasAttribute = method!.IsDefined(
            typeof(AuthorizeAttribute),
            true
        );

        Assert.IsFalse(hasAttribute);
    }

    [TestMethod]
    public void IsAuthorizedValidSessionTest()
    {
        var sessions = new UserSessionService();
        var authorization = new AuthorizationService(sessions);

        string sessionId = sessions.CreateSession(42);

        var method = typeof(TestController)
            .GetMethod(nameof(TestController.ProtectedMethod))!;

        bool result = authorization.IsAuthorized(
            typeof(TestController),
            method,
            sessionId
        );

        Assert.IsTrue(result);
    }
    [TestMethod]
    public void IsAuthorizedNoSessionTest()
    {
        var sessions = new UserSessionService();
        var authorization = new AuthorizationService(sessions);

        var method = typeof(TestController)
            .GetMethod(nameof(TestController.ProtectedMethod))!;

        bool result = authorization.IsAuthorized(
            typeof(TestController),
            method,
            null
        );

        Assert.IsFalse(result);
    }
}
