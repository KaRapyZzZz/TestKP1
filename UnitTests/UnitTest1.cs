using Microsoft.Playwright;

namespace Playwright_Nunit
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class Tests : PageTest
    {
        [Test]
        public async Task HomepageHasPlaywrightInTitleAndGetStartedLinkLinkingtoTheIntroPage()
        {
            await Page.GotoAsync("https://the-internet.herokuapp.com/");
            var header = Page.Locator("h1");
            await Expect(Page.Locator("h1")).ToContainTextAsync("Welcome to the-internet");

            await Page.GetByRole(AriaRole.Link, new()
            {
                Name = "JavaScript Alerts"
            }).ClickAsync();

            void Page_Dialog_EventHandler(object sender, IDialog dialog)
            {
                Console.WriteLine($"Dialog message: {dialog.Message}");
                dialog.DismissAsync();
                Page.Dialog -= Page_Dialog_EventHandler;
            }
            Page.Dialog += Page_Dialog_EventHandler;
            await Page.GetByRole(AriaRole.Button, new() { Name = "Click for JS Prompt" }).ClickAsync();
            await Page.PauseAsync();
            await Page.GotoAsync("https://playwright.dev");
            await Page.GotoAsync("https://the-internet.herokuapp.com/");
            await Expect(Page).ToHaveTitleAsync(new Regex("Playwright"));

            var getStarted = Page.Locator("text=Get Started");
            await Expect(getStarted).ToHaveAttributeAsync("href", "/docs/intro");
            await getStarted.ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex(".*intro"));
        }
    }
}
