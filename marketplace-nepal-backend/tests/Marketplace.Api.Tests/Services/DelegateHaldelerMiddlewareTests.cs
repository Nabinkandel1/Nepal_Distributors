using Marketplace.Api.Services.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class DelegateHaldelerMiddlewareTests
{
    [Test]
    public async Task InvokeAsync_WrapsJsonResponse()
    {
        var context = new DefaultHttpContext(); context.Response.Body = new MemoryStream();
        RequestDelegate next = async httpContext => { httpContext.Response.StatusCode = 200; httpContext.Response.ContentType = "application/json"; await httpContext.Response.WriteAsync("{\"name\":\"Acme\"}"); };
        await new DelegateHaldelerMiddleware(next, Mock.Of<ILogger<DelegateHaldelerMiddleware>>()).InvokeAsync(context);
        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        Assert.That(body, Does.Contain("statusCode")); Assert.That(body, Does.Contain("Acme"));
    }

    [Test]
    public async Task InvokeAsync_BypassesSwagger()
    {
        var context = new DefaultHttpContext(); context.Request.Path = "/swagger/index.html"; context.Response.Body = new MemoryStream();
        var called = false; RequestDelegate next = _ => { called = true; return Task.CompletedTask; };
        await new DelegateHaldelerMiddleware(next, Mock.Of<ILogger<DelegateHaldelerMiddleware>>()).InvokeAsync(context);
        Assert.That(called, Is.True);
    }

    [Test]
    public async Task InvokeAsync_ForwardsPlainTextUnwrapped()
    {
        var context = new DefaultHttpContext(); context.Response.Body = new MemoryStream();
        RequestDelegate next = async httpContext => { httpContext.Response.ContentType = "text/plain"; await httpContext.Response.WriteAsync("plain text"); };
        await new DelegateHaldelerMiddleware(next, Mock.Of<ILogger<DelegateHaldelerMiddleware>>()).InvokeAsync(context);
        context.Response.Body.Position = 0;
        Assert.That(await new StreamReader(context.Response.Body).ReadToEndAsync(), Is.EqualTo("plain text"));
    }

    [Test]
    public async Task InvokeAsync_DownstreamException_Returns500Response()
    {
        var context = new DefaultHttpContext(); context.Response.Body = new MemoryStream();
        RequestDelegate next = _ => throw new InvalidOperationException("boom");
        await new DelegateHaldelerMiddleware(next, Mock.Of<ILogger<DelegateHaldelerMiddleware>>()).InvokeAsync(context);
        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        Assert.That(context.Response.StatusCode, Is.EqualTo(500)); Assert.That(body, Does.Contain("boom"));
    }
}
