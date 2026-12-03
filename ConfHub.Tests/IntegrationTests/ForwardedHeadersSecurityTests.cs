using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace ConfHub.Tests.IntegrationTests;

/// <summary>
/// [BE-1 - SECURITY] Kiểm thử bounded trust của ForwardedHeaders: options sau khi resolve
/// và hành vi middleware với peer đáng tin / không đáng tin (chống X-Forwarded-For spoofing).
/// </summary>
public sealed class ForwardedHeadersSecurityTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ConfiguredProxy = "172.18.0.5";
    private const string UntrustedPeer = "203.0.113.10";
    private const string SpoofedAddress = "198.51.100.99";

    private readonly WebApplicationFactory<Program> _factory = factory;

    [Fact]
    public void ConfigureForwardedHeaders_WithDefaultConfig_TrustIsNotEmptyAndUsesEnumNames()
    {
        // Arrange
        var options = new ForwardedHeadersOptions();

        // Act
        Program.ConfigureForwardedHeaders(options, new ConfigurationBuilder().Build());

        // Assert
        Assert.Equal(ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto, options.ForwardedHeaders);
        Assert.False(options.KnownProxies.Count == 0 && options.KnownIPNetworks.Count == 0);
        Assert.Contains(IPAddress.Loopback, options.KnownProxies);
    }

    [Fact]
    public void ConfigureForwardedHeaders_WithConfiguredProxies_ParsesAndAddsThemWithoutClearingTrust()
    {
        // Arrange
        var config = CreateConfiguration(ConfiguredProxy, "::ffff:172.18.0.6");
        var options = new ForwardedHeadersOptions();

        // Act
        Program.ConfigureForwardedHeaders(options, config);

        // Assert
        Assert.Contains(IPAddress.Parse(ConfiguredProxy), options.KnownProxies);
        Assert.Contains(IPAddress.Parse("::ffff:172.18.0.6"), options.KnownProxies);
        Assert.Contains(IPAddress.Loopback, options.KnownProxies);
        Assert.False(options.KnownProxies.Count == 0 && options.KnownIPNetworks.Count == 0);
    }

    [Fact]
    public void ConfigureForwardedHeaders_WithInvalidConfiguredProxy_FailsClosed()
    {
        // Arrange
        var config = CreateConfiguration("not-an-ip-address");
        var options = new ForwardedHeadersOptions();

        // Act
        var action = () => Program.ConfigureForwardedHeaders(options, config);

        // Assert
        Assert.Throws<InvalidOperationException>(action);
    }

    [Fact]
    public void ResolvedForwardedHeadersOptions_FromWebApplicationFactory_HasBoundedTrustWithConfiguredProxy()
    {
        // Arrange
        using var configuredFactory = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Database:AutoMigrate"] = "false",
                    ["ForwardedHeaders:KnownProxies:0"] = ConfiguredProxy
                })));

        // Act
        using var scope = configuredFactory.Services.CreateScope();
        var options = scope.ServiceProvider
            .GetRequiredService<IOptions<ForwardedHeadersOptions>>().Value;

        // Assert
        Assert.Equal(ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto, options.ForwardedHeaders);
        Assert.False(options.KnownProxies.Count == 0 && options.KnownIPNetworks.Count == 0);
        Assert.Contains(IPAddress.Parse(ConfiguredProxy), options.KnownProxies);
    }

    [Fact]
    public async Task ForwardedHeadersMiddleware_WhenPeerIsUntrusted_IgnoresSpoofedForwardedAddress()
    {
        // Arrange
        var options = CreateResolvedOptions(ConfiguredProxy);
        var context = CreateContext(UntrustedPeer, SpoofedAddress);
        var middleware = CreateMiddleware(options);

        // Act
        await middleware.Invoke(context);

        // Assert
        Assert.Equal(IPAddress.Parse(UntrustedPeer), context.Connection.RemoteIpAddress);
        Assert.Equal("http", context.Request.Scheme);
    }

    [Fact]
    public async Task ForwardedHeadersMiddleware_WhenPeerIsConfiguredTrusted_AcceptsForwardedAddress()
    {
        // Arrange
        var options = CreateResolvedOptions(ConfiguredProxy);
        var context = CreateContext(ConfiguredProxy, SpoofedAddress);
        var middleware = CreateMiddleware(options);

        // Act
        await middleware.Invoke(context);

        // Assert
        Assert.Equal(IPAddress.Parse(SpoofedAddress), context.Connection.RemoteIpAddress);
        Assert.Equal("https", context.Request.Scheme);
    }

    private static IConfiguration CreateConfiguration(params string[] configuredProxies) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(configuredProxies.Select((proxy, index) =>
                new KeyValuePair<string, string?>($"ForwardedHeaders:KnownProxies:{index}", proxy)))
            .Build();

    private static ForwardedHeadersOptions CreateResolvedOptions(params string[] configuredProxies)
    {
        var options = new ForwardedHeadersOptions();
        Program.ConfigureForwardedHeaders(options, CreateConfiguration(configuredProxies));
        return options;
    }

    private static DefaultHttpContext CreateContext(string peerIp, string forwardedFor)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse(peerIp);
        context.Request.Scheme = "http";
        context.Request.Headers["X-Forwarded-For"] = forwardedFor;
        context.Request.Headers["X-Forwarded-Proto"] = "https";
        return context;
    }

    private static ForwardedHeadersMiddleware CreateMiddleware(ForwardedHeadersOptions options) =>
        new(_ => Task.CompletedTask, NullLoggerFactory.Instance, Options.Create(options));
}
