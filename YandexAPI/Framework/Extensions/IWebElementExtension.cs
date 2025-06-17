using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using OpenQA.Selenium.Interactions;

namespace Framework.Extensions
{
    public static class IWebElementExtension
    {
        public static void DragAndDrop(this IElement firstElement, IElement secondElement)
        {
            new Actions(AqualityServices.Browser.Driver).DragAndDrop(firstElement.GetElement(), secondElement.GetElement()).Perform();
        }
    }
}
