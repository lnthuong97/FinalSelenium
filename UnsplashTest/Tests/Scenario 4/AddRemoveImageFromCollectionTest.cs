using FluentAssertions;
using Newtonsoft.Json;
using NUnit.Framework;
using UnsplashTest.Core.Shared;
using UnsplashTest.Core.Utilities;
using UnsplashTest.Models.Requests;
using UnsplashTest.Models.Responses;
using UnsplashTest.Pages;
using UnsplashTest.Services;

namespace UnsplashTest.Tests;

public class AddThenRemoveImageFromCollectionTest : BaseTest
{
    private HomePage _homePage;
    private LoginPage _loginPage;
    private ProfilePage _profilePage;
    private string _token;

    [SetUp]
    public async Task PageSetup()
    {
        // Initialize page objects
        _homePage = new HomePage();
        _loginPage = new LoginPage();
        _profilePage = new ProfilePage();
        _token = ConfigurationUtils.GetConfigurationByKey("application:token");
    }

    [Test]
    public async Task TestAddRemoveImageFromCollection()
    {
        string collectionTitle = "Mock Collection";
        string username = ConfigurationUtils.GetConfigurationByKey("application:email");
        string password = ConfigurationUtils.GetConfigurationByKey("application:password");
        
        // Go to Login page
        _homePage.navigationBar.GoToLoginPage();
        // Login
        _loginPage.Login(username, password);
        
        // Create a new private collection
        CollectionRequest request = new CollectionRequest()
        {
            Title = collectionTitle,
            Private = true
        };
        var createdCollectionResponse = await CollectionService.CreateCollection(request, _token);

        CollectionResponse collectionResponse = new CollectionResponse();

        string collectionId = string.Empty;
        if (createdCollectionResponse.Content != null)
        {
            // Store the ID of the newly created collection
            collectionResponse = JsonConvert.DeserializeObject<CollectionResponse>(createdCollectionResponse.Content);
            collectionId = collectionResponse.Id;
            DataStorage.Instance.Set("collectionId", collectionId);
        }

        // Add 2 random images to the new collection
        _homePage.AddImagesRandomly(2, collectionTitle);

        // Navigate to the collection on the profile page
        _homePage.navigationBar.GoToProfilePage();
        _profilePage.AccessCollectionTab();
        _profilePage.AccessCollection(collectionTitle);

        // Delete a random image from the collection
        var rnd = new Random();
        int index = rnd.Next(1, 3);
        _profilePage.DeleteImageFromCollection(collectionTitle, index);
        
        // Refresh/Navigate to collection URL to verify changes
        DriverUtils.GoToUrl($"https://unsplash.com/collections/{collectionId}");
        
        // Get remaining images in collection
        List<string> collectionImages = _profilePage.GetImagesInCollection();
        // Get the name of the deleted image
        string deletedImage = DataStorage.Instance.Get<string>("deletedImage");
        
        // Verify the deleted image is no longer in the collection
        collectionImages.Should().NotContain(deletedImage);
    }

    [TearDown]
    public async Task PageTearDown()
    {
        // Clean up: delete the collection created during the test
        string collectionId = DataStorage.Instance.Get<string>("collectionId");
        await CollectionService.DeleteCollection(collectionId, _token);
    }
}
