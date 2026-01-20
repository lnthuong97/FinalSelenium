using Bogus;
using FluentAssertions;
using NUnit.Framework;
using UnsplashTest.Core.Utilities;
using UnsplashTest.Models.Requests;
using UnsplashTest.Pages;
using UnsplashTest.Services;

namespace UnsplashTest.Tests;

public class EditUsernameTest : BaseTest
{
    private HomePage _homePage;
    private LoginPage _loginPage;
    private ProfilePage _profilePage;
    private EditProfilePage _editProfilePage;
    private string _token; 

    [SetUp]
    public async Task PageSetup()
    {
        // Initialize page objects
        _homePage = new HomePage();
        _loginPage = new LoginPage();
        _profilePage = new ProfilePage();
        _editProfilePage = new EditProfilePage();
        _token = ConfigurationUtils.GetConfigurationByKey("application:token");
    }
    [Test]
    public async Task TestEditUsername()
    {
        string username = ConfigurationUtils.GetConfigurationByKey("application:email");
        string password = ConfigurationUtils.GetConfigurationByKey("application:password");
        // Initialize Faker to generate random data
        var faker = new Faker();
        // Go to Login page
        _homePage.navigationBar.GoToLoginPage();
        // Login with credentials
        _loginPage.Login(username, password);
        // Navigate to Profile page
        _homePage.navigationBar.GoToProfilePage();
        // Click to edit profile
        _profilePage.GoToEditProfilePage();
        // Generate a random username
        string generatedUsername =$"{faker.Name.FirstName()}{faker.Name.LastName()}{faker.Random.Number(1, 99)}".ToLower();
        // Update the profile with the new username
        _editProfilePage.UpdateProfileUsername(generatedUsername);
        // Navigate to the user's new profile URL
        DriverUtils.GoToUrl($"https://unsplash.com/@{generatedUsername}");
        // Get the full name displayed on the profile
        string actualUserFullName = _profilePage.GetUserFullname();
        string expectedUserFullName = "Huong Le";
        // Verify that the full name matches the expected value
        actualUserFullName.Should().BeEquivalentTo(expectedUserFullName);
    }

    [TearDown]
    public async Task PageTearDown()
    {
        // Create a request to reset the username to the original value
        UserProfileRequest request = new UserProfileRequest()
        {
            Username = "huongle9197"
        };
        // Call the API to update the user profile
        await UserService.UpdateUserProfile(request, _token);
    }
}
