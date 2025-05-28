using Aquality.Selenium.Browsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Browser
{
    public class TabsManager
    {
        public static void OpenLinkInNewTab(string? url)
        {
            AqualityServices.Logger.Info($"Открываем ссылку {url} в новой вкладке");

            AqualityServices.Browser.Tabs().OpenInNew(url);
        }
    }
}
