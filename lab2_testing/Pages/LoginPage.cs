using OpenQA.Selenium;

namespace lab2_testing.Pages
{
    public class LoginPage : BasePage
    {
        private static readonly By BankManagerLoginBtn =
            By.XPath("//button[normalize-space()='Bank Manager Login']");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void Open(string url) => Driver.Navigate().GoToUrl(url);

        public ManagerPage ClickBankManagerLogin()
        {
            Click(BankManagerLoginBtn);
            return new ManagerPage(Driver);
        }
    }
}
