using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace OrangeHRM_Automation.Drivers
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected static ExtentReports extent;
        protected ExtentTest test;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            // Ruta del reporte
            string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "TestReport.html");

            var htmlReporter = new ExtentSparkReporter(reportPath);
            htmlReporter.Config.DocumentTitle = "Reporte de Pruebas OrangeHRM";
            htmlReporter.Config.ReportName = "Resultados de pruebas automatizadas";

            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);

        }

        [SetUp]
        public void SetUp()
        {
            // Crear nodo en el reporte para cada test
            test = extent.CreateTest(TestContext.CurrentContext.Test.Name);

            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://opensource-demo.orangehrmlive.com/");
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var errorMessage = TestContext.CurrentContext.Result.Message;

            string screenshotPath = TakeScreenshot(TestContext.CurrentContext.Test.Name);

            if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                test.Fail($"Prueba fallida: {errorMessage}")
                    .AddScreenCaptureFromPath(screenshotPath);
            }
            else
            {
                test.Pass("Prueba exitosa")
                    .AddScreenCaptureFromPath(screenshotPath);
            }

            driver?.Quit();
            driver?.Dispose();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            extent.Flush();
        }

        public string TakeScreenshot(string testName)
        {
            try
            {
                string screenshotsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "Screenshots");
                Directory.CreateDirectory(screenshotsDir);

                Console.WriteLine($"Guardando captura en: {screenshotsDir}");

                Screenshot ss = ((ITakesScreenshot)driver).GetScreenshot();
                string filePath = Path.Combine(screenshotsDir, $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                ss.SaveAsFile(filePath);

                return filePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al tomar captura: {ex.Message}");
                return string.Empty;
            }
        }
    }
}
