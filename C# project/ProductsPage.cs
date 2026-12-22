using Microsoft.Playwright;

namespace MyProject.Tests.Pages;

public class ProductsPage : BasePage
{
    private ILocator ProductCard => Page.Locator("[data-test='product-card']");

    public ProductsPage(IPage page) : base(page) { }

    public async Task OpenFirstProductAsync()
    {
        await ProductCard.ClickAsync();
    }
}
