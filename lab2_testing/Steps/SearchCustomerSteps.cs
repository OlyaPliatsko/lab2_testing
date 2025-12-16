using OpenQA.Selenium;
using TechTalk.SpecFlow;
using NUnit.Framework;
using lab2_testing.Pages;
using BoDi;

namespace lab2_testing.Steps
{
    [Binding]
    public class SearchCustomerSteps
    {
        private readonly IWebDriver _driver;

        public SearchCustomerSteps(IWebDriver driver) => _driver = driver;

        private LoginPage _login => new LoginPage(_driver);
        private ManagerPage _manager => new ManagerPage(_driver);
        private CustomersPage _cust => new CustomersPage(_driver);

        private const string BaseUrl =
            "https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login";

        [Given("я відкриваю додаток Banking Project")]
        public void GivenOpenApp()
        {
            _login.Open(BaseUrl);
        }

        [Given("я виконую вхід як Bank Manager")]
        public void GivenLoginManager()
        {
            _login.ClickBankManagerLogin();
        }

        [When("я відкриваю вкладку Customers")]
        public void WhenOpenCustomers()
        {
            _manager.OpenCustomers();
        }

        // Толерантність до різних апострофів в слові "ім'ям"
        [When(@"я виконую пошук клієнта за ім[’'ʼ]ям ""(.*)""")]
        public void WhenSearchByName(string name)
        {
            _cust.Search(name);
        }

        [Then(@"у списку має бути щонайменше один запис, що містить ""(.*)""")]
        public void ThenListContains(string keyword)
        {
            var names = _cust.GetVisibleCustomerNames();
            Assert.That(names.Count, Is.GreaterThan(0), "Список порожній.");
            Assert.That(names.Any(n => n.Contains(keyword, StringComparison.OrdinalIgnoreCase)),
                $"Очікували знайти '{keyword}', але маємо: [{string.Join("; ", names)}]");
        }

        [Then("список клієнтів повинен бути порожнім")]
        public void ThenListEmpty()
        {
            var names = _cust.GetVisibleCustomerNames();
            Assert.That(names.Count, Is.EqualTo(0),
                $"Очікували порожній список, але маємо: [{string.Join("; ", names)}]");
        }
    }
}
