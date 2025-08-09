using NUnit.Framework;
using OrangeHRM_Automation.Drivers;
using OrangeHRM_Automation.Pages;

namespace OrangeHRM_Automation.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public void HU01_Login_CaminoFeliz()
        {
            var loginPage = new LoginPage(driver);
            loginPage.EnterUsername("Admin");
            loginPage.EnterPassword("admin123");
            loginPage.ClickLogin();

            Assert.IsTrue(driver.Url.Contains("dashboard"), "No se redirigió al Dashboard");
        }

        [Test]
        public void HU01_Login_CredencialesInvalidas()
        {
            var loginPage = new LoginPage(driver);
            loginPage.EnterUsername("Admin");
            loginPage.EnterPassword("wrongpass");
            loginPage.ClickLogin();

            Assert.AreEqual("Invalid credentials", loginPage.GetErrorMessage());
        }

        [Test]
        public void HU01_Login_CamposVacios()
        {
            var loginPage = new LoginPage(driver);
            loginPage.ClickLogin();

            Assert.IsTrue(driver.PageSource.Contains("Required"));
        }
    }
}
