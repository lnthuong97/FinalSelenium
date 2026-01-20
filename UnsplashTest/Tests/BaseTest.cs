using NUnit.Framework;
using UnsplashTest.Core.API;
using UnsplashTest.Core.Browser;
using UnsplashTest.Core.Shared;
using UnsplashTest.Core.Utilities;
using UnsplashTest.Services;

namespace UnsplashTest.Tests;

public class BaseTest
{
    protected APIClient ApiClient;
    protected UserService UserService;
    protected CollectionService CollectionService;
    public BaseTest()
    {
        // Initialize the API client with the base URL
        ApiClient = new APIClient(ConfigurationUtils.GetConfigurationByKey("application:apiurl"));
        // Initialize the UserService with the API client
        UserService = new UserService(ApiClient);
        // Initialize the CollectionService with the API client
        CollectionService = new CollectionService(ApiClient);
    }

    [SetUp]
    public void Setup()
    {
        // Initialize the browser driver (Chrome)
        BrowserFactory.InitializeDriver("chrome");
        // Maximize the browser window
        DriverUtils.MaximizeWindow();
        // Navigate to the Unsplash homepage
        DriverUtils.GoToUrl(ConfigurationUtils.GetConfigurationByKey("application:weburl"));
    }

    [TearDown]
    public virtual void TearDown()
    {
        // Quit the browser driver and close the window
        BrowserFactory.QuitDriver();
        // Clear the data storage to ensure a clean state for the next test
        DataStorage.Instance.Clear();
    }

}
