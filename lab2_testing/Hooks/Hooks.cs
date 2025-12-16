using BoDi;
using OpenQA.Selenium;
using TechTalk.SpecFlow;
using lab2_testing.Utils;
using NUnit.Framework;

namespace lab2_testing.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly IObjectContainer _container;

        public Hooks(IObjectContainer container) => _container = container;

        [BeforeScenario(Order = 0)]
        public void RegisterWebDriver()
        {
            _container.RegisterFactoryAs<IWebDriver>(_ =>
            {
                var driver = DriverFactory.Create();
                driver.Manage().Window.Maximize();
                TestContext.WriteLine("WebDriver created: " + driver.GetType().Name);
                return driver;
            });
        }

        [AfterScenario(Order = 1000)]
        public void QuitDriver()
        {
            if (_container.IsRegistered<IWebDriver>())
            {
                try { _container.Resolve<IWebDriver>().Quit(); } catch { /* ignore */ }
            }
        }
    }
}
