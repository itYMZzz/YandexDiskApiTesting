using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class DiskWelcomePageObject : Form
    {
        private readonly ILabel LoginButton = ElementFactory.GetLabel(
            By.XPath("//*[contains(@id, 'header-login')]"),
            "Login Button");

        public DiskWelcomePageObject() : base(
            By.XPath("//*[contains(@id, 'header-login')]"), 
            "Yandex Disk Welcome Page")
        {
        }

        public void ClickOnLoginButton () => LoginButton.Click();
    }
}
