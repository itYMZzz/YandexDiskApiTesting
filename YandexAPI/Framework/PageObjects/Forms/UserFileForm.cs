using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Framework.PageObjects.Forms
{
    public class UserFileForm : Form
    {
        private const string UserFileContentXPath = "//*[contains(@class, 'page_text')]";

        public UserFileForm() : base(
            By.XPath("//*[contains(@class, 'titleWrapper')]"), 
            "User file content Form") { }

        public string GetFileContentText()
        {
            return ElementFactory.GetLabel(By.XPath(UserFileContentXPath), "File content").Text.Trim();
        }
    }
}
