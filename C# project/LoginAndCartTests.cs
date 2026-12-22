using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using MyProject.Tests.Pages;
using MyProject.Tests.Configuration;

namespace MyProject.Tests;

public class LoginAndCartTests : PageTest
{
    [Test]
    public async Task TestUserCanLoginAndAddProductToCart()
    {
        var loginPage = new LoginPage(Page);
        var productsPage = new ProductsPage(Page);
        var productDetailsPage = new ProductDetailsPage(Page);
        var cartPage = new CartPage(Page);

        await loginPage.GotoAsync();
        await loginPage.LoginAsync(Config.Username, Config.Password);
  
        await productsPage.OpenFirstProductAsync();
        await productDetailsPage.AddToCartAsync();
        await productDetailsPage.GoToCartAsync();

        await Expect(cartPage.FirstItemName).ToHaveTextAsync("Test Product");
    }
}
