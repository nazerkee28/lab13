using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Lab12;
public abstract class Page(IWebDriver driver)
{
    protected IWebDriver Driver { get; } = driver;
    protected IWebElement Find(string id, bool clickable = false)
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        return wait.Until(d => {
            var e = d.FindElement(By.CssSelector($"[data-test='{id}']"));
            return e.Displayed && (!clickable || e.Enabled) ? e : null;
        })!;
    }
    protected void Click(string id) => Find(id, true).Click();
    protected void Type(string id, string value) => Find(id, true).SendKeys(value);
    protected string Text(string id) => Find(id).Text;
}
public class LoginPage(IWebDriver driver) : Page(driver)
{
    public void Open() => Driver.Navigate().GoToUrl("https://www.saucedemo.com/");
    public void Login(string user, string password)
    {
        Type("username", user); Type("password", "wrong_password"); Click("login-button");
    }
    public string Error => Text("error");
}
public class InventoryPage(IWebDriver driver) : Page(driver)
{
    public string Title => Text("title");
    public void AddBackpack() => Click("add-to-cart-sauce-labs-backpack");
    public string CartCount => Text("shopping-cart-badge");
    public void OpenCart() => Click("shopping-cart-link");
}
public class CartPage(IWebDriver driver) : Page(driver)
{
    public string Product => Text("inventory-item-name");
    public void Checkout() => Click("checkout");
}
public class CheckoutInfoPage(IWebDriver driver) : Page(driver)
{
    public void Continue(string first, string last, string zip)
    {
        Type("firstName", first); Type("lastName", last); Type("postalCode", zip); Click("continue");
    }
}
public class CheckoutOverviewPage(IWebDriver driver) : Page(driver)
{
    public string Product => Text("inventory-item-name");
    public void Finish() => Click("finish");
}
public class CheckoutCompletePage(IWebDriver driver) : Page(driver)
{
    public string Message => Text("complete-header");
}
