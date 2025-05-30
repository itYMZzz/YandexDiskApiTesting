using AngleSharp.Html.Dom;
using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Browser;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System.Drawing;
using System.Net;

namespace Framework.PageObjects
{
    public class DiskFolderPageObject : Form
    {
        private readonly ILabel ImagePreviewElement = ElementFactory.GetLabel(
            By.XPath("//*[contains(@class, 'scalable-preview_active')]"),
            "Opened image");
        private readonly ILabel TrashcanElement = ElementFactory.GetLabel(
            By.XPath("//*[@id ='/trash']"),
            "Trashcan");
        
        private readonly IButton ClosePreviewButtonElement = ElementFactory.GetButton(
            By.XPath("//*[contains(@class, 'button_close')]"),
            "Close image preview");

        private const string UserFileByNameXPath = "//*[@aria-label = '{0}']/../..";
        private const string UserFileContent = "//*[contains(@class, 'page_text')]";
        
        public DiskFolderPageObject() : base(
            By.XPath("//*[contains(@class, 'upload-button__attach-wrapper')]"),
            "Yandex disk main folder") { }

        public bool UserFileIsExists(string? fileName)
        {
            return GetUserFile(fileName).State.WaitForDisplayed(TimeSpan.FromSeconds(10));
        }

        public string GetUserFileName(string? fileName)
        {
            return GetUserFile(fileName).Text.Trim();
        }

        public void OpenUserFile(string? fileName)
        {
            var finalXPath = string.Format(UserFileByNameXPath, fileName);

            ElementFactory.GetLabel(By.XPath(finalXPath), $"User file : {fileName}").MouseActions.DoubleClick();
        }

        public string GetFileContent()
        {
            return ElementFactory.GetLabel(By.XPath(UserFileContent), "File content").Text.Trim();
        }

        public byte[] GetOpenedImageScreenshot()
        {
            return ImagePreviewElement.GetElement().GetScreenshot().AsByteArray;
        }

        public void CloseImagePreview()
        {
            ClosePreviewButtonElement.Click();
        }

        public void MoveToTrash(string? fileName)
        {
            BrowserHandler.DragAndDropElement(GetUserFile(fileName), TrashcanElement);
        }

        private ILabel GetUserFile(string? fileName)
        {
            var finalXPath = string.Format(UserFileByNameXPath, fileName);

            return ElementFactory.GetLabel(By.XPath(finalXPath), $"User file : {fileName}");
        }
    }
}
