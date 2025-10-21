using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using ReqnrollProject1.Utilities;
using System;

namespace ReqnrollProject1.StepDefinitions
{
    [Binding]
    public class EmployeeStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly BaseClass baseClass;

        public EmployeeStepDefinitions(IWebDriver driver)
        {
            // Assign 'driver' to private field or use it to initialize a page object
            this.driver = driver;

            // Initialize Selenium page object
            this.baseClass = new BaseClass(driver);
        }

        [When("The user navigates to employee page")]
        public void WhenTheUserNavigatesToEmployeePage()
        {
            driver.FindElement(By.LinkText("Administration")).Click();
            Thread.Sleep(3000);
            driver.FindElement(By.XPath("//a[@href='/User']")).Click();
            Thread.Sleep(3000);
        }

        [Then("The user should be displayed with employee list page")]
        public void ThenTheUserShouldBeDisplayedWithEmployeeListPage()
        { 
            string EmployeePageexpectedUrl = "http://horse.industryconnect.io/User";
            string currentUrl = driver.Url;
            Assert.AreEqual(EmployeePageexpectedUrl, currentUrl, "The current URL does not match the expected URL.");
        }
    }
}
