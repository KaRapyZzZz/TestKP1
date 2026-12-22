

using Microsoft.Playwright.NUnit;
using NUnit.Framework;
public class LoginAndCartTests : PageTest
{
    [Test]
    public async Task TestUserCanLoginAndAddProductToCart()
    {
        await Page.GotoAsync("https://example-shop.com/login");
        await Page.Locator("#username").FillAsync("test-user");
        await Page.Locator("#password").FillAsync("password");
        await Page.Locator("#login-button").ClickAsync();
        await Page.Locator("[data-test='product-card']").ClickAsync();
        await Page.Locator("#add-to-cart").ClickAsync();
        await Page.Locator("#cart-link").ClickAsync();
        var productName = Page.Locator(".cart-item-name");

        await Expect(productName).ToHaveTextAsync("Test Product");
    }
}
