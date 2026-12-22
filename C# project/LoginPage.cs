using Microsoft.Playwright;
using MyProject.Tests.Configuration;

namespace MyProject.Tests.Pages;

public class LoginPage : BasePage
{
    private ILocator UsernameInput => Page.Locator("#username");
    private ILocator PasswordInput => Page.Locator("#password");
    private ILocator LoginButton => Page.Locator("#login-button");

    public LoginPage(IPage page) : base(page) { }

    public async Task GotoAsync()
    {
        // Базовый URL берется из конфигурации, а путь страницы добавляется динамически
        await Page.GotoAsync($"{Config.BaseUrl}/login");
    }

    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }
}
