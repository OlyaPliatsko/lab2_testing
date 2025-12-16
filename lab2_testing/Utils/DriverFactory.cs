using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace lab2_testing.Utils
{
    public static class DriverFactory
    {
        public static IWebDriver Create()
        {
            var browser = (Environment.GetEnvironmentVariable("BROWSER") ?? "chrome").ToLowerInvariant();

            if (browser == "firefox")
            {
                var ff = new FirefoxOptions();
                // ff.AddArgument("-headless");
                return new FirefoxDriver(ff);
            }

            var ch = new ChromeOptions();
            // ch.AddArgument("--headless=new");
            return new ChromeDriver(ch);
        }
    }
}
