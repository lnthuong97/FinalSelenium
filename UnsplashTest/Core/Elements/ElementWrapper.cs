using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UnsplashTest.Core.Browser;

namespace UnsplashTest.Core.Elements;

public static class ElementWrapper
{
    public static IWebElement WaitForElementToBeVisible(this Element element)
    {
        var wait = new WebDriverWait(
            BrowserFactory.GetDriver(),
            TimeSpan.FromSeconds(element.TimeOut)
        );

        return wait.Until(driver =>
        {
            var webElement = driver.FindElement(element.by);
            return webElement.Displayed ? webElement : null;
        });
    }

    public static List<IWebElement> WaitForElementsToBeVisible(this Element element)
    {
        var wait = new WebDriverWait(
           BrowserFactory.GetDriver(),
           TimeSpan.FromSeconds(element.TimeOut)
        );

        wait.IgnoreExceptionTypes(
            typeof(StaleElementReferenceException));

        return wait.Until(driver =>
        {
            var elements = driver.FindElements(element.by).ToList();

            if (!elements.Any())
                return null;

            return elements.All(e => e.Displayed)
                ? elements
                : null;
        });
    }

    public static bool IsDisplayed(this Element element)
    {
        try
        {
            return BrowserFactory
                .GetDriver()
                .FindElement(element.by)
                .Displayed;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }

    public static IWebElement WaitForElementToBeClickable(this Element element)
    {
        var wait = new WebDriverWait(
            BrowserFactory.GetDriver(),
            TimeSpan.FromSeconds(element.TimeOut)
        );

        return wait.Until(driver =>
        {
            var webElement = driver.FindElement(element.by);
            return webElement.Displayed && webElement.Enabled ? webElement : null;
        });
    }

    public static void Click(this Element element)
    {
        var webElement = element.WaitForElementToBeClickable();
        ((IJavaScriptExecutor)BrowserFactory.GetDriver())
            .ExecuteScript(
                "arguments[0].scrollIntoView({ block: 'center' });",
                webElement
            );

        webElement.Click();
    }

    public static void EnterText(this Element element, string inputData)
    {
        var webElement = element.WaitForElementToBeClickable();
        ((IJavaScriptExecutor)BrowserFactory.GetDriver())
            .ExecuteScript(
                "arguments[0].scrollIntoView({ block: 'center' });",
                webElement
            );
        webElement.Clear();
        webElement.SendKeys(inputData);
    }

    public static string GetTextFromElement(this Element element)
    {
        IWebElement webElement = WaitForElementToBeVisible(element);
        ((IJavaScriptExecutor)BrowserFactory.GetDriver()).ExecuteScript("arguments[0].scrollIntoView({ block: 'center' });", webElement);
        return webElement.Text;
    }

    public static string GetAttributeFromElement(this Element element, string attribute)
    {
        IWebElement webElement = WaitForElementToBeVisible(element);
        ((IJavaScriptExecutor)BrowserFactory.GetDriver()).ExecuteScript("arguments[0].scrollIntoView({ block: 'center' });", webElement);
        return webElement.GetAttribute(attribute);
    }
    public static List<string> GetAttributeFromElements(this Element element, string attribute)
    {
        var webElements = WaitForElementsToBeVisible(element);

        return webElements
            .Select(e => e.GetAttribute(attribute) ?? string.Empty)
            .ToList();
    }
}