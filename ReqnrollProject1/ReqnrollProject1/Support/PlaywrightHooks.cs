using System.Collections.Concurrent;
using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightTests;
using Reqnroll;

namespace ReqnrollProject1.Support;

[Binding]
public sealed class PlaywrightHooks
{
    private static readonly ConcurrentDictionary<string, PlaywrightScenarioSession> Sessions = new();

    internal static PlaywrightScenarioSession? CurrentSession
    {
        get
        {
            var testId = TestContext.CurrentContext?.Test?.ID;
            if (string.IsNullOrEmpty(testId))
            {
                return null;
            }

            return Sessions.TryGetValue(testId, out var session) ? session : null;
        }
    }

    [BeforeScenario(Order = int.MinValue)]
    public void BeforeScenario()
    {
        var testId = TestContext.CurrentContext?.Test?.ID;
        if (!string.IsNullOrEmpty(testId))
        {
            Sessions.TryAdd(testId, new PlaywrightScenarioSession());
        }
    }

    [AfterScenario(Order = int.MaxValue)]
    public async Task AfterScenarioAsync()
    {
        var testId = TestContext.CurrentContext?.Test?.ID;
        if (string.IsNullOrEmpty(testId) || !Sessions.TryRemove(testId, out var session))
        {
            return;
        }

        if (!session.IsInitialized)
        {
            return;
        }

        try
        {
            if (session.Owner != null)
            {
                await session.Owner.PostTestDelayAsync();
            }
        }
        finally
        {
            await session.DisposeAsync();
        }
    }
}

internal sealed class PlaywrightScenarioSession : IAsyncDisposable
{
    private readonly object _syncLock = new();

    public IPlaywright? Playwright { get; private set; }
    public IBrowser? Browser { get; private set; }
    public IBrowserContext? Context { get; private set; }
    public IPage? Page { get; private set; }
    public TestBase? Owner { get; private set; }

    public bool IsInitialized => Playwright != null || Browser != null || Context != null || Page != null;

    public IPlaywright EnsurePlaywright()
    {
        if (Playwright != null)
        {
            return Playwright;
        }

        lock (_syncLock)
        {
            Playwright ??= Task.Run(() => Microsoft.Playwright.Playwright.CreateAsync())
                .GetAwaiter()
                .GetResult();
            return Playwright;
        }
    }

    public IBrowser EnsureBrowser()
    {
        if (Browser != null)
        {
            return Browser;
        }

        var playwright = EnsurePlaywright();

        lock (_syncLock)
        {
            if (Browser == null)
            {
                var browserType = ResolveBrowserType(playwright);
                var launchOptions = BuildLaunchOptions();
                Browser = Task.Run(() => browserType.LaunchAsync(launchOptions))
                    .GetAwaiter()
                    .GetResult();
            }

            return Browser;
        }
    }

    public IBrowserContext EnsureContext(TestBase owner)
    {
        if (Context != null)
        {
            return Context;
        }

        var browser = EnsureBrowser();
        var options = owner.ContextOptions();

        lock (_syncLock)
        {
            Owner ??= owner;
            Context ??= Task.Run(() => browser.NewContextAsync(options))
                .GetAwaiter()
                .GetResult();
            return Context;
        }
    }

    public IPage EnsurePage(TestBase owner)
    {
        if (Page != null)
        {
            return Page;
        }

        var context = EnsureContext(owner);

        lock (_syncLock)
        {
            Owner ??= owner;
            Page ??= Task.Run(() => context.NewPageAsync())
                .GetAwaiter()
                .GetResult();
            return Page;
        }
    }

    private static IBrowserType ResolveBrowserType(IPlaywright playwright)
    {
        var browserName = Environment.GetEnvironmentVariable("BROWSER")
            ?? TestContext.Parameters["Browser"]
            ?? "chromium";

        return browserName.ToLowerInvariant() switch
        {
            "firefox" => playwright.Firefox,
            "webkit" => playwright.Webkit,
            _ => playwright.Chromium
        };
    }

    private static BrowserTypeLaunchOptions BuildLaunchOptions()
    {
        var headedEnv = Environment.GetEnvironmentVariable("HEADED");
        var pwdebugEnv = Environment.GetEnvironmentVariable("PWDEBUG");
        var headlessParam = TestContext.Parameters["Headless"];
        var headedParam = TestContext.Parameters["Headed"];

        var isHeaded =
            string.Equals(headedEnv, "1", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(headedEnv, "true", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(pwdebugEnv, "1", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(headedParam, "1", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(headedParam, "true", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(headlessParam, "false", StringComparison.OrdinalIgnoreCase);

        return new BrowserTypeLaunchOptions
        {
            Headless = !isHeaded
        };
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (Page != null)
            {
                await Page.CloseAsync();
                Page = null;
            }
        }
        finally
        {
            try
            {
                if (Context != null)
                {
                    await Context.CloseAsync();
                    Context = null;
                }
            }
            finally
            {
                try
                {
                    if (Browser != null)
                    {
                        await Browser.CloseAsync();
                        Browser = null;
                    }
                }
                finally
                {
                    Playwright?.Dispose();
                    Playwright = null;
                }
            }
        }
    }
}
