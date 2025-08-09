using OpenQA.Selenium;

namespace OrangeHRM_Automation.Pages
{
    public class PIMPage
    {
        private IWebDriver driver;
        public PIMPage(IWebDriver driver) => this.driver = driver;

        // Botones y campos
        private IWebElement MenuPIM => driver.FindElement(By.XPath("//span[text()='PIM']"));
        private IWebElement BtnAdd => driver.FindElement(By.CssSelector("button.oxd-button--secondary"));
        private IWebElement FirstName => driver.FindElement(By.Name("firstName"));
        private IWebElement LastName => driver.FindElement(By.Name("lastName"));
        private IWebElement BtnSave => driver.FindElement(By.CssSelector("button[type='submit']"));
        private IWebElement SearchName => driver.FindElement(By.XPath("//label[text()='Employee Name']/../following-sibling::div//input"));
        private IWebElement SearchId => driver.FindElement(By.XPath("//label[text()='Employee Id']/../following-sibling::div//input"));
        private IWebElement BtnSearch => driver.FindElement(By.CssSelector("button[type='submit']"));
        private IWebElement NoRecordsMsg => driver.FindElement(By.XPath("//span[text()='No Records Found']"));

        public void GoToPIM()
        {
            MenuPIM.Click();
        }

        public void ClickAddEmployee()
        {
            BtnAdd.Click();
        }

        public void FillEmployeeForm(string firstName, string lastName)
        {
            FirstName.SendKeys(firstName);
            LastName.SendKeys(lastName);
        }

        public void SaveEmployee()
        {
            BtnSave.Click();
        }

        public void SearchEmployeeByName(string name)
        {
            SearchName.Clear();
            SearchName.SendKeys(name);
            BtnSearch.Click();
        }

        public void SearchEmployeeById(string id)
        {
            SearchId.Clear();
            SearchId.SendKeys(id);
            BtnSearch.Click();
        }

        public bool IsNoRecordsFound() => NoRecordsMsg.Displayed;
    }
}
