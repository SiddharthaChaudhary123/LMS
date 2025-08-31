using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

namespace TestProject
{
    public class LoginTests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void Login_ValidUser_ShouldRedirectHome()
        {
            driver.Navigate().GoToUrl("https://localhost:7134/Users/Login");

            driver.FindElement(By.Id("Email")).SendKeys("superadmin@admin.com");
            driver.FindElement(By.Id("Password")).SendKeys("SuperAdmin123!");
            driver.FindElement(By.Id("Login")).Click();

            Thread.Sleep(2000);

            NUnit.Framework.Assert.Equals("https://localhost:7134/Home", driver.Url);
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
