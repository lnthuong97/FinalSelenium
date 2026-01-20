using FluentAssertions;
using NUnit.Framework;
using UnsplashTest.Core.Utilities;
using UnsplashTest.Pages;

namespace UnsplashTest.Tests;

public class DownloadImageTest : BaseTest
{
    private HomePage _homePage;
    private LoginPage _loginPage;

    [SetUp]
    public async Task PageSetup()
    {
        // Initialize the HomePage object
        _homePage = new HomePage();
        // Initialize the LoginPage object
        _loginPage = new LoginPage();
    }
    [Test]
    public async Task TestDownloadImage()
    {
        // Define the path to the Downloads folder
        string downloadPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        string username = ConfigurationUtils.GetConfigurationByKey("application:email");
        string password = ConfigurationUtils.GetConfigurationByKey("application:password");
        // Navigate to the Login Page
        _homePage.navigationBar.GoToLoginPage();
        // Perform login
        _loginPage.Login(username, password);
        // Trigger the download of a random downloadable image
        _homePage.DownloadRandomDownloadableImage();
        // Verify that the image has been downloaded to the specified path
        WaitForImageDownload(downloadPath).Should().BeTrue();
    }

    public static bool WaitForImageDownload(string downloadPath, int timeoutSeconds = 30)
    {
        // Define valid image extensions
        var extensions = new[] { ".jpg", ".jpeg", ".png" };
        // Set the timeout for the download
        var timeout = DateTime.Now.AddSeconds(timeoutSeconds);

        while (DateTime.Now < timeout)
        {
            // Get all files in the download directory
            var files = Directory.GetFiles(downloadPath);

            // Check if any file matches the valid extensions and is not a partial download (.crdownload)
            bool hasImage = files.Any(f =>
                extensions.Contains(Path.GetExtension(f).ToLower())) &&
                !files.Any(f => f.EndsWith(".crdownload"));

            // If a valid image is found, return true
            if (hasImage)
                return true;

            // Wait for 500ms before checking again
            Thread.Sleep(500);
        }
        // Return false if the timeout is reached
        return false;
    }
}
