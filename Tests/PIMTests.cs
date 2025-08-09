using NUnit.Framework;
using OpenQA.Selenium;
using OrangeHRM_Automation.Drivers;
using OrangeHRM_Automation.Pages;
using System.Threading;

namespace OrangeHRM_Automation.Tests
{
    public class PIMTests : BaseTest
    {
        private void Login()
        {
            var loginPage = new LoginPage(driver);
            loginPage.EnterUsername("Admin");
            loginPage.EnterPassword("admin123");
            loginPage.ClickLogin();
        }

        [Test]
        public void HU01_Login_UsuarioConNombreLargo()
        {
            var loginPage = new LoginPage(driver);
            loginPage.EnterUsername(new string('A', 256));
            loginPage.EnterPassword("admin123");
            loginPage.ClickLogin();

            Assert.IsTrue(driver.PageSource.Contains("Invalid credentials"));
        }


        [Test]
        public void HU02_CrearEmpleado_CaminoFeliz()
        {
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.ClickAddEmployee();
            pimPage.FillEmployeeForm("Juan", "Perez");
            pimPage.SaveEmployee();

            Assert.IsTrue(driver.PageSource.Contains("Successfully Saved"));
        }

        [Test]
        public void HU02_CrearEmpleado_NombreMaximoCaracteres()
        {
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.ClickAddEmployee();
            pimPage.FillEmployeeForm(new string('J', 100), "Perez");
            pimPage.SaveEmployee();

            Assert.IsTrue(driver.PageSource.Contains("Successfully Saved"));
        }


        [Test]
        public void HU02_CrearEmpleado_CampoObligatorioVacio()
        {
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.ClickAddEmployee();
            pimPage.FillEmployeeForm("", "Perez");
            pimPage.SaveEmployee();

            Assert.IsTrue(driver.PageSource.Contains("Required"));
        }

        [Test]
        public void HU03_BuscarEmpleado_Existente()
        {
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.SearchEmployeeByName("Juan");

            Assert.IsTrue(driver.PageSource.Contains("Juan"));
        }

        [Test]
        public void HU03_BuscarEmpleado_NoExistente()
        {
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.SearchEmployeeByName("XYZNoExiste");

            Assert.IsTrue(pimPage.IsNoRecordsFound());
        }

        [Test]
        public void HU04_EditarEmpleado()
        {
            // Nota: En OrangeHRM demo, la edición es algo limitada
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.SearchEmployeeByName("Juan");
            // Aquí deberías hacer click para entrar y editar campos...
            Assert.Pass("Aquí iría la edición real con localizadores específicos");
        }

        [Test]
        public void HU04_EditarEmpleado_CaminoFeliz()
        {
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.SearchEmployeeByName("Juan");

            // Click en el primer resultado para editar
            driver.FindElement(By.CssSelector(".oxd-table-row a")).Click();

            // Editar campo (ejemplo: cambiar apellido)
            var lastNameField = driver.FindElement(By.Name("lastName"));
            lastNameField.Clear();
            lastNameField.SendKeys("Gomez");

            // Guardar cambios
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Assert.IsTrue(driver.PageSource.Contains("Successfully Updated"),
                "No se confirmó la actualización del empleado");
        }

        [Test]
        public void HU05_EliminarEmpleado_CaminoFeliz()
        {
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.SearchEmployeeByName("Juan");

            // Seleccionar checkbox del empleado
            driver.FindElement(By.CssSelector(".oxd-table-row input[type='checkbox']")).Click();

            // Click en botón Delete
            driver.FindElement(By.CssSelector("button.oxd-button--label-danger")).Click();

            // Confirmar en modal
            driver.FindElement(By.CssSelector(".oxd-dialog-container button.oxd-button--label-danger")).Click();

            Assert.IsTrue(driver.PageSource.Contains("Successfully Deleted"),
                "No se confirmó la eliminación del empleado");
        }



        [Test]
        public void HU05_EliminarEmpleado()
        {
            Login();
            var pimPage = new PIMPage(driver);
            pimPage.GoToPIM();
            pimPage.SearchEmployeeByName("Juan");
            // Aquí deberuas ubicar y presionar el botón Delete...
            Assert.Pass("Aquí iría la eliminación real con localizadores específicos");
        }
    }
}
