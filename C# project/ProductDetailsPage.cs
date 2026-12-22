using Microsoft.Playwright;

namespace MyProject.Tests.Pages;

public class ProductDetailsPage : BasePage
{
    private ILocator AddToCartButton => Page.Locator("#add-to-cart");
    private ILocator CartLink => Page.Locator("#cart-link");

    public ProductDetailsPage(IPage page) : base(page) { }

    public async Task AddToCartAsync()
    {
        await AddToCartButton.ClickAsync();
    }

    public async Task GoToCartAsync()
    {
        await CartLink.ClickAsync();
    }
}
