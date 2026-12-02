using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Lab12;
[TestFixture]
[Category("Regression")]
public class UiTests
{
    private IWebDriver? driver;
    private LoginPage login = null!;
    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1440,1000");
        options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        driver = new ChromeDriver(options);
        login = new LoginPage(driver);
        login.Open();
    }
    [Test]
    [Category("Smoke")]
    public void ValidLogin()
    {
        login.Login("standard_user", "secret_sauce");
        Assert.That(new InventoryPage(driver!).Title, Is.EqualTo("Products"));
        Assert.That(driver!.Url, Does.Contain("inventory.html"));
    }
    [Test]
[Category("Regression")]
public void LoginWithCorrectPassword()
{
    login.Login("standard_user", "secret_sauce");

    Assert.That(driver!.Url,
        Does.Contain("inventory.html"));

    Assert.That(new InventoryPage(driver!).Title,
        Is.EqualTo("Products"));
}
    [TestCase("standard_user", "wrong_password", "Epic sadface: Username and password do not match any user in this service")]
    [TestCase("", "", "Epic sadface: Username is required")]
    public void InvalidLogin(string user, string password, string expected)
    {
        login.Login(user, password);
        Assert.That(login.Error, Is.EqualTo(expected));
    }
    [Test]
    public void CompleteOrder()
    {
        login.Login("standard_user", "secret_sauce");
        var inventory = new InventoryPage(driver!);
        inventory.AddBackpack();
        Assert.That(inventory.CartCount, Is.EqualTo("1"));
        inventory.OpenCart();
        var cart = new CartPage(driver!);
        Assert.That(cart.Product, Is.EqualTo("Sauce Labs Backpack"));
        cart.Checkout();
        new CheckoutInfoPage(driver!).Continue("Test", "Student", "010000");
        var overview = new CheckoutOverviewPage(driver!);
        Assert.That(overview.Product, Is.EqualTo("Sauce Labs Backpack"));
        overview.Finish();
        Assert.That(new CheckoutCompletePage(driver!).Message, Is.EqualTo("Thank you for your order!"));
    }
    [TearDown]
    public void TearDown()
    {
        try
        {
            if (driver is ITakesScreenshot camera && TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, $"{TestContext.CurrentContext.Test.MethodName}_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.png");
                camera.GetScreenshot().SaveAsFile(path);
                TestContext.AddTestAttachment(path);
            }
        }
        catch (Exception ex) { TestContext.Progress.WriteLine($"Screenshot: {ex.Message}"); }
        finally { try { driver?.Quit(); } finally { driver?.Dispose(); driver = null; } }
    }
}
