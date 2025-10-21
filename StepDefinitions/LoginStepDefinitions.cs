using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using ReqnrollProject1.Utilities;

namespace ReqnrollProject1.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly BaseClass baseClass;
        public LoginStepDefinitions(IWebDriver driver)
        {
            // Assign 'driver' to private field or use it to initialize a page object
            this.driver = driver;

            // Initialize Selenium page object
            this.baseClass = new BaseClass(driver);
        }

        [Given("The user opens the TurnUp Website")]
        public void GivenTheUserOpensTheTurnUpWebsite()
        {
            driver.Navigate().GoToUrl("http://horse.industryconnect.io/");


        }

        [When("The user enters the username as {string}")]
        public void WhenTheUserEntersTheUsernameAs(string username)
        {
            IWebElement UsernameTextBox =driver.FindElement(By.Id("UserName"));
            UsernameTextBox.SendKeys(username);

        }

        [When("The user enters the password as {string}")]
        public void WhenTheUserEntersThePasswordAs(string password )
        {
            IWebElement passswordField = driver.FindElement(By.Id("Password"));
            passswordField.SendKeys(password);
        }

        [When("The user clicks on the login button")]
        public void WhenTheUserClicksOnTheLoginButton()
        {
            IWebElement loginBtn = driver.FindElement(By.CssSelector("input.btn.btn-default"));
            loginBtn.Click();
        }

        [Then("The user should be in the homepage and see {string}")]
        public void ThenTheUserShouldBeInTheHomepageAndSee(string expected_profile_name)

        {
            Thread.Sleep(3000);
            IWebElement ProfileName = driver.FindElement(By.XPath("//*[@id=\"logoutForm\"]/ul/li/a"));
            Assert.That(ProfileName.Text.Equals(expected_profile_name),"Name does not match "+ ProfileName.Text);

       }          

        [Then("The user should be displayed with {string}")]
        public void ThenTheUserShouldBeDisplayedWith(string error_message)
        {
            IWebElement errorMessage = driver.FindElement(By.CssSelector("#loginForm>form>div.validation-summary-errors>ul>li"));
            Assert.That(errorMessage.Text.Equals(error_message), "Wrong error message displayed " +errorMessage.Text);
        }


    }
}
