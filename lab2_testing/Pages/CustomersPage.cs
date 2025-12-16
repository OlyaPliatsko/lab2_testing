using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace lab2_testing.Pages
{
    public class CustomersPage : BasePage
    {
        // Основний і запасний локатори інпуту (на випадок змін DOM)
        private static readonly By SearchBoxCss = By.CssSelector("input[ng-model='searchCustomer']");
        private static readonly By SearchBoxByPlaceholder = By.CssSelector("input[placeholder='Search Customer']");

        private static readonly By TableRows = By.CssSelector("table tbody tr");

        public CustomersPage(IWebDriver driver) : base(driver) { }

        private IWebElement GetSearchBox()
        {
            // Прагматично: спроба №1 -> ng-model, інакше по placeholder
            try { return WaitVisible(SearchBoxCss); }
            catch { return WaitVisible(SearchBoxByPlaceholder); }
        }

        public void Search(string text)
        {
            var box = GetSearchBox();

            // Надійне очищення
            box.Click();
            box.Clear();
            box.SendKeys(Keys.Control + "a");
            box.SendKeys(Keys.Delete);

            // Введення
            box.SendKeys(text);

            // ВАЖЛИВО: тригеримо Angular-івент 'input'
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                "arguments[0].value = arguments[1]; arguments[0].dispatchEvent(new Event('input', { bubbles: true }));",
                box, text);

            // Очікуємо застосування фільтру:
            //  - або зникнуть усі рядки (для неіснуючого імені),
            //  - або з’явиться рядок, що містить шуканий фрагмент.
            Wait.Until(_ =>
            {
                var rows = Driver.FindElements(TableRows);
                if (rows.Count == 0) return true;

                foreach (var r in rows)
                {
                    var t = (r.Text ?? "").Trim();
                    if (!string.IsNullOrWhiteSpace(text) &&
                        t.Contains(text, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                return false;
            });
        }

        public IList<string> GetVisibleCustomerNames()
        {
            var rows = Driver.FindElements(TableRows);
            var list = new List<string>(rows.Count);
            foreach (var r in rows)
            {
                var s = r.Text?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(s))
                    list.Add(s);
            }
            return list;
        }
    }
}
