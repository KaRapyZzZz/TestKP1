using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using ReqnrollProject1.Support;

namespace PlaywrightTests;

public class TestBase : PageTest
{
    public new IPlaywright Playwright => PlaywrightHooks.CurrentSession?.EnsurePlaywright() ?? base.Playwright;
    public new IBrowser Browser => PlaywrightHooks.CurrentSession?.EnsureBrowser() ?? base.Browser;
    public new IBrowserContext Context => PlaywrightHooks.CurrentSession?.EnsureContext(this) ?? base.Context;
    public new IPage Page => PlaywrightHooks.CurrentSession?.EnsurePage(this) ?? base.Page;

    public override BrowserNewContextOptions ContextOptions()
    {
        var options = base.ContextOptions() ?? new BrowserNewContextOptions();

        var deviceName = TestContext.Parameters["Device"];

        if (string.Equals(deviceName, "iPhone 16 Pro", StringComparison.OrdinalIgnoreCase))
        {
            // iPhone 16 Pro specifications (402 x 874, 3x scale factor, touch, mobile)
            options.ViewportSize = new ViewportSize { Width = 402, Height = 874 };
            options.DeviceScaleFactor = 3f;
            options.IsMobile = true;
            options.HasTouch = true;
            options.UserAgent = "Mozilla/5.0 (iPhone; CPU iPhone OS 18_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.0 Mobile/15E148 Safari/604.1";
        }
        else if (!string.IsNullOrEmpty(deviceName) && Playwright.Devices.TryGetValue(deviceName, out var deviceDescriptor))
        {
            options.ViewportSize = deviceDescriptor.ViewportSize;
            options.DeviceScaleFactor = deviceDescriptor.DeviceScaleFactor;
            options.IsMobile = deviceDescriptor.IsMobile;
            options.HasTouch = deviceDescriptor.HasTouch;
            options.UserAgent = deviceDescriptor.UserAgent;
        }

        return options;
    }

    [TearDown]
    public async Task PostTestDelayAsync()
    {
        var delaySeconds = 5;
        if (int.TryParse(TestContext.Parameters["KeepBrowserOpenSeconds"], out var parsedSeconds))
        {
            delaySeconds = parsedSeconds;
        }

        if (delaySeconds > 0)
        {
            TestContext.Progress.WriteLine($"[Playwright] Ожидание {delaySeconds} сек. перед закрытием браузера для просмотра результата...");
            await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
        }
    }


}
