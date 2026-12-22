using Microsoft.Playwright;

namespace MyProject.Tests.Pages;

public class CartPage : BasePage
{
    public ILocator FirstItemName => Page.Locator(".cart-item-name");

    public CartPage(IPage page) : base(page) { }
}
