using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Browser;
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
        private readonly ILabel InputPhoneNumber = ElementFactory.GetLabel(
            By.XPath("//*[@id = 'passp-field-phone']"),
            "Input phone field");
        private readonly ILabel GoToYaDiskButton = ElementFactory.GetLabel(
            By.XPath("//*[@data-test-url = 'https://disk.yandex.ru']"),
            "Go to disk button");
        
        private readonly IButton MoreOptionsButton = ElementFactory.GetButton(
            By.XPath("//*[contains(@class, 'passp-exp-register')]"),
            "Previous step button");
        private readonly IButton SignInButton = ElementFactory.GetButton(
            By.XPath("//*[@id = 'passp:sign-in']"),
            "Login button");
        private readonly IButton LoginByUsernameButton = ElementFactory.GetButton(
            By.XPath("//*[contains(text(), 'логину')]"),
            "Login by username button");

        public AuthForm() : base(
            By.XPath("//*[contains(@class , 'passp-auth-content')]"),
            "Yandex auth form")
        {
        }

        public void CompleteAuth(string? username, string? password)
        {
            if (InputPhoneNumber.State.IsDisplayed)
            {
                CompleteAuthBySms(username);
            }
            else
            {
                CompleteAuthByPassword(username, password);
            }
        }

        private void CompleteAuthByPassword(string? username, string? password)
        {
            InputLoginField.State.WaitForDisplayed();
            FillLoginField(username);
            ClickSignInButton();

            InputPasswordField.State.WaitForDisplayed();
            FillPasswordField(password);
            ClickSignInButton();
        }

        private void CompleteAuthBySms(string? username)
        {
            MoreOptionsButton.Click();
            LoginByUsernameButton.State.WaitForDisplayed();
            LoginByUsernameButton.Click();
            InputLoginField.State.WaitForDisplayed();
            FillLoginField(username);
            ClickSignInButton();
            GoToYaDiskButton.State.WaitForDisplayed();
            GoToYaDiskButton.Click();
            TabsManager.CloseTab();
            TabsManager.SwitchToLastTab();
        }

        public void FillLoginField(string? userCredentials)
        {
            InputLoginField.State.WaitForDisplayed();
            InputLoginField.SendKeys(userCredentials);
        }

        public void FillPasswordField(string? userCredentials)
        {
            InputPasswordField.State.WaitForDisplayed();
            InputPasswordField.SendKeys(userCredentials);
        }

        public void ClickSignInButton()
        {
            SignInButton.State.WaitForDisplayed();
            SignInButton.Click();
        }
    }
}
