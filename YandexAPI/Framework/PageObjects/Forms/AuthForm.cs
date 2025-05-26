using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Framework.PageObjects.Forms
{
    public class AuthForm : Form
    {
        private readonly ILabel InputLoginField = ElementFactory.GetLabel(
            By.XPath("//*[@id = 'passp-field-login']"),
            "Input login field");
        private readonly ILabel InputPasswordField = ElementFactory.GetLabel(
            By.XPath("//*[@id = 'passp-field-passwd']"),
                "Input password field");
        
        private readonly IButton SignInButton = ElementFactory.GetButton(
            By.XPath("//*[@id = 'passp:sign-in']"),
            "Login button");
        public AuthForm() : base(
            By.XPath("//*[contains(@class , 'passp-auth-content')]"),
            "Yandex auth form")
        {
        }

        public void CompleteAuth(string? username, string? password)
        {
            FillLoginField(username);
            ClickSignInButton();
            
            FillPasswordField(password);
            ClickSignInButton();
        }

        public void FillLoginField(string? userCredentials) => InputLoginField.SendKeys(userCredentials);
      
        public void FillPasswordField(string? userCredentials) => InputPasswordField.SendKeys(userCredentials);
        
        public void ClickSignInButton() => SignInButton.Click();
    }
}
