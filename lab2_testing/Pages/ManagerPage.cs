using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace lab2_testing.Pages
{
    public class ManagerPage : BasePage
    {
        private static readonly By CustomersTabBtn =
            By.XPath("//button[normalize-space()='Customers']");

        // Маркер, що контент вкладки відмалювався: заголовок таблиці або сам інпут
        private static readonly By CustomersHeader =
            By.XPath("//strong[normalize-space()='Customers']");
        private static readonly By SearchBoxMarker =
            By.CssSelector("input[ng-model='searchCustomer'], input[placeholder='Search Customer']");

        public ManagerPage(IWebDriver driver) : base(driver) { }

        public CustomersPage OpenCustomers()
        {
            Click(CustomersTabBtn);

            // Чекаємо, поки з’явиться контент Customers
            try { Wait.Until(ExpectedConditions.ElementIsVisible(CustomersHeader)); }
            catch { /* якщо хедер відсутній у версії DOM, чекаємо інпут */ }
            Wait.Until(ExpectedConditions.ElementIsVisible(SearchBoxMarker));

            return new CustomersPage(Driver);
        }
    }
}
