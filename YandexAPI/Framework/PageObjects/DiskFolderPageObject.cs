using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class DiskFolderPageObject : Form
    {
        public DiskFolderPageObject() : base(
            By.XPath("//*[contains(@class, 'upload-button__attach-wrapper')]"),
            "Yandex disk main folder")
        {
        }
    }
}
