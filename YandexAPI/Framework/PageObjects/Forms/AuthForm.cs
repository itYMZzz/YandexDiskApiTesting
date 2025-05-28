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
        private readonly ILabel InputPhoneNumber = ElementFactory.GetLabel(
            By.XPath("//*[@id = 'passp-field-phone']"),
            "Input phone field");
        private readonly ILabel RegistrationMethodsList = ElementFactory.GetLabel(
            By.XPath("//*[@class = 'RegistrationButtonPopup-list']"),
            "Registration methods list");
        
        private readonly IButton MoreOptionsButton = ElementFactory.GetButton(
            By.XPath("//*[contains(@class, 'passp-exp-register')]"),
            "Previous step button");
        private readonly IButton SignInButton = ElementFactory.GetButton(
            By.XPath("//*[@id = 'passp:sign-in']"),
            "Login button");
        private readonly IButton LoginByUsernameButton = ElementFactory.GetButton(
            By.XPath("//*[contains(text(), 'логину')]"),
            "Login by username button");


        //private const string AuthByLoginButtonXPath = "логину";

        public AuthForm() : base(
            By.XPath("//*[contains(@class , 'passp-auth-content')]"),
            "Yandex auth form")
        {
        }

        public void CompleteAuthByUsername(string? username, string? password)
        {
            if(InputPhoneNumber.State.IsDisplayed)
            {
                throw new Exception("Can`t login through the login");
                //MoreOptionsButton.Click();
                //LoginByUsernameButton.State.WaitForDisplayed();
                //LoginByUsernameButton.Click();
            }

            InputLoginField.State.WaitForDisplayed();
            FillLoginField(username);
            ClickSignInButton();
            
            InputPasswordField.State.WaitForDisplayed();
            FillPasswordField(password);
            ClickSignInButton();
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

        //Просто еще вариант. Обсудить его
        public void ChooseLoginRegistrationMethod(string methodName)
        {
            //Здесь я делаю упор на то что элемент должен быть списком меню. Но У кнопок уникальный xpath и в этом нет
            //нужды. Стоит ли так делать чтобы избежать возможных проблем потом?
            //Второй вариант - просто добавить кнопку меню в поля и кликнуть по нужной кнопке. Я сделаю так. 
            RegistrationMethodsList.FindChildElement<IButton>(
                By.XPath($"//*[contains(text(), '{methodName}')]"),
                "Auth method button").Click();
        }
    }
}
