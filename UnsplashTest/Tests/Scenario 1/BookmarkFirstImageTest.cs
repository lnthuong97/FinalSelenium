using FluentAssertions;
using NUnit.Framework;
using UnsplashTest.Core.Shared;
using UnsplashTest.Core.Utilities;
using UnsplashTest.Pages;

namespace UnsplashTest.Tests;

public class BookmarkFirstImageTest : BaseTest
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
    public async Task TestBookmarkFirstImage()
    {
        string username = ConfigurationUtils.GetConfigurationByKey("application:email");
        string password = ConfigurationUtils.GetConfigurationByKey("application:password");
        // Navigate to the Login Page from the Navigation Bar
        _homePage.navigationBar.GoToLoginPage();
        // Perform login with valid credentials
        _loginPage.Login(username, password);
        // Bookmark the first image in the grid and store the result
        bool isBookmarked = _homePage.BookmarkAnImageWithIndex(1);
        // Verify that the image was successfully bookmarked
        isBookmarked.Should().BeTrue();
    }

    [TearDown]
    public async Task PageTearDown()
    {
        // Remove the bookmark to clean up after the test
        _homePage.imagePopup.RemoveBookmark();
    }
}
