using AngleSharp.Html.Dom;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class DiskFolderPageObject : Form
    {
        private readonly ILabel ImagePreview = ElementFactory.GetLabel(
            By.XPath("//*[contains(@class, 'scalable-preview_active')]"),
            "Opened image");

        private const string FileByNameXPath = "//*[@aria-label = '{0}']";
        private const string FileContent = "//*[contains(@class, 'page_text')]";
        
        public DiskFolderPageObject() : base(
            By.XPath("//*[contains(@class, 'upload-button__attach-wrapper')]"),
            "Yandex disk main folder") { }

        public bool UserFileIsExists(string? fileName)
        {
            return GetUserFile(fileName).State.WaitForDisplayed();
        }

        public string GetUserFileName(string? fileName)
        {
            return GetUserFile(fileName).Text.Trim();
        }

        public void OpenUserFile(string? fileName)
        {
            var finalXPath = string.Format(FileByNameXPath, fileName);

            ElementFactory.GetLabel(By.XPath(finalXPath), $"User file : {fileName}").MouseActions.DoubleClick();
        }

        public string GetFileContent()
        {
            return ElementFactory.GetLabel(By.XPath(FileContent), "File content").Text.Trim();
        }

        public byte[] GetOpenedImageScreenshot()
        {
            return ImagePreview.GetElement().GetScreenshot().AsByteArray;
        }

        private ILabel GetUserFile(string? fileName)
        {
            var finalXPath = string.Format(FileByNameXPath, fileName);

            return ElementFactory.GetLabel(By.XPath(finalXPath), $"User file : {fileName}");
        }
    }
}
