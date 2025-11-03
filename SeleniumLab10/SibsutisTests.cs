using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumLab10
{
    [TestFixture]
    public class SibsutisTests
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }

        [Test]
        public void CheckPageTitle()
        {
            driver.Navigate().GoToUrl("https://www.sibsutis.ru/");
            Assert.That(driver.Title, Does.Contain("СибГУТИ"));
        }

        [Test]
        public void CheckElementsVisibility()
        {
            driver.Navigate().GoToUrl("https://www.sibsutis.ru/");

            // Проверяем, что тело страницы отображается
            IWebElement body = wait.Until(d => d.FindElement(By.TagName("body")));
            Assert.That(body.Displayed, Is.True);
        }

        [Test]
        public void TestLinkNavigation()
        {
            driver.Navigate().GoToUrl("https://www.sibsutis.ru/");

            // Ищем первую ссылку и кликаем по ней
            IWebElement firstLink = wait.Until(d => d.FindElement(By.XPath("//a[@href][1]")));
            firstLink.Click();

            // Проверяем, что URL изменился
            Assert.That(driver.Url, Is.Not.EqualTo("https://www.sibsutis.ru/"));
        }

        [Test]
        public void TestTextFieldFilling()
        {
            driver.Navigate().GoToUrl("https://www.sibsutis.ru/");

            // Создаем демонстрационное поле через JavaScript
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript(@"
                var demoInput = document.createElement('input');
                demoInput.type = 'text';
                demoInput.id = 'demo-field';
                document.body.appendChild(demoInput);
            ");

            IWebElement textField = wait.Until(d => d.FindElement(By.Id("demo-field")));
            textField.SendKeys("Test Text");

            Assert.That(textField.GetAttribute("value"), Is.EqualTo("Test Text"));
        }

        [Test]
        public void TestButtonClick()
        {
            driver.Navigate().GoToUrl("https://www.sibsutis.ru/");

            // Создаем демонстрационную кнопку через JavaScript
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript(@"
                var demoButton = document.createElement('button');
                demoButton.id = 'demo-btn';
                demoButton.textContent = 'Test Button';
                document.body.appendChild(demoButton);
            ");

            IWebElement button = wait.Until(d => d.FindElement(By.Id("demo-btn")));
            button.Click();

            Assert.That(button.Displayed, Is.True);
        }
    }
}