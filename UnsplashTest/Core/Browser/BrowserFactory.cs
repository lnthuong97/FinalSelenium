using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace UnsplashTest.Core.Browser;

public static class BrowserFactory
{
    private static AsyncLocal<IWebDriver> _asyncLocalWebDriver = new AsyncLocal<IWebDriver>();

    public static void InitializeDriver(string browserName)
    {
        string downloadPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        Directory.CreateDirectory(downloadPath);
        switch (browserName.ToLower())
        {
            case "chrome":
                var chromePrefs = new Dictionary<string, object>{{ "download.default_directory", downloadPath }};
                var chromeOptions = new ChromeOptions();
                chromeOptions.AddArguments("test-type");
                chromeOptions.AddArguments("--no-sandbox");
                chromeOptions.AddArgument("--disable-notifications");
                chromeOptions.AddArgument("--disable-infobars");
                chromeOptions.AddArgument("--disable-extensions");
                chromeOptions.AddUserProfilePreference("prefs", chromePrefs);
                _asyncLocalWebDriver.Value = new ChromeDriver(chromeOptions);
                break;
            default:
                throw new ArgumentException("Not a valid driver");
        }
    }
    public static IWebDriver GetDriver()
    {
        if (_asyncLocalWebDriver.Value == null)
        {
            throw new InvalidOperationException("WebDriver has not been initialized. Call InitializeDriver() first.");
        }

        return _asyncLocalWebDriver.Value;
    }
    public static void QuitDriver()
    {
        if (GetDriver() != null)
        {
            try
            {
                GetDriver().Quit();
                GetDriver().Dispose();
                _asyncLocalWebDriver.Value = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while quitting the driver: {ex.Message}");
            }
        }
    }
}

