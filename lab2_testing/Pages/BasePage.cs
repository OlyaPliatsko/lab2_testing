using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace lab2_testing.Pages
{
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(new SystemClock(), driver, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(250));
        }

        protected IWebElement WaitVisible(By locator) => Wait.Until(ExpectedConditions.ElementIsVisible(locator));
        protected IWebElement WaitClickable(By locator) => Wait.Until(ExpectedConditions.ElementToBeClickable(locator));

        protected void Click(By locator) => WaitClickable(locator).Click();

        protected void Type(By locator, string text)
        {
            var el = WaitVisible(locator);
            el.Clear();
            el.SendKeys(text);
        }
    }
}
