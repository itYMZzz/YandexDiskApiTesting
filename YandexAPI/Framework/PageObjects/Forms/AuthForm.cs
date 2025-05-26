using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Framework.PageObjects.Forms
{
    public class AuthForm : Form
    {
        private readonly ILabel InputLoginField = ElementFactory.GetLabel(
            By.XPath("//*[@id = 'passp-field-login']"),
            "Input Login Field");

        private readonly IButton LoginButton = ElementFactory.GetButton(
            By.XPath("//*[@id = 'passp:sign-in']"),
            "Login Button");
        public AuthForm() : base(
            By.XPath("//*[contains(@class , 'passp-auth-content')]"),
            "Yandex Auth Form")
        {
        }

        public void FillField(string cred)
        {
            InputLoginField.SendKeys(cred);
            
            ClickLoginButton();
        }
       
        public void ClickLoginButton() => LoginButton.Click();
    }
}
