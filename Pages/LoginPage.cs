using OpenQA.Selenium;

namespace OrangeHRM_Automation.Pages
{
    public class LoginPage
    {
        private IWebDriver driver;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement Username => driver.FindElement(By.Name("username"));
        private IWebElement Password => driver.FindElement(By.Name("password"));
        private IWebElement LoginBtn => driver.FindElement(By.CssSelector("button[type='submit']"));
        private IWebElement ErrorMsg => driver.FindElement(By.CssSelector(".oxd-alert-content-text"));

        public void EnterUsername(string user) => Username.SendKeys(user);
        public void EnterPassword(string pass) => Password.SendKeys(pass);
        public void ClickLogin() => LoginBtn.Click();
        public string GetErrorMessage() => ErrorMsg.Text;
    }
}
