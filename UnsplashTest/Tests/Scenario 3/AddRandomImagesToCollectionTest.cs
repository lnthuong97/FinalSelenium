using FluentAssertions;
using Newtonsoft.Json;
using NUnit.Framework;
using UnsplashTest.Core.Shared;
using UnsplashTest.Core.Utilities;
using UnsplashTest.Models.Requests;
using UnsplashTest.Models.Responses;
using UnsplashTest.Pages;

namespace UnsplashTest.Tests;

[TestFixture]
public class AddRandomImagesToCollectionTest : BaseTest
{
    private HomePage _homePage;
    private LoginPage _loginPage;
    private ProfilePage _profilePage;
    private bool _createCollectionFlag;
    private string _token;

    [SetUp]
    public async Task PageSetup()
    {
        // Prepare the "Archived Likes" collection (delete if exists, recreate if needed)
        await PrepareCollection("Archived Likes");
        // Initialize page objects
        _homePage = new HomePage();
        _loginPage = new LoginPage();
        _profilePage = new ProfilePage();
        _token = ConfigurationUtils.GetConfigurationByKey("application:token");

    }

    [Test]
    public async Task TestAddRandomImagesToCollection()
    {
        string username = ConfigurationUtils.GetConfigurationByKey("application:email");
        string password = ConfigurationUtils.GetConfigurationByKey("application:password");
        // Navigate to Login page
        _homePage.navigationBar.GoToLoginPage();
        // Login
        _loginPage.Login(username, password);
        // Add 3 random images to the "Archived Likes" collection
        _homePage.AddImagesRandomly(3, "Archived Likes");
        // Retrieve the list of added images from data storage
        List<string> addedImages = DataStorage.Instance.Get<List<string>>("AddedImages");
        // Go to Profile page
        _homePage.navigationBar.GoToProfilePage();
        // Go to Collections tab
        _profilePage.AccessCollectionTab();
        // Open the "Archived Likes" collection
        _profilePage.AccessCollection("Archived Likes");
        // Get the list of images currently in the collection
        List<string> collectionImages = _profilePage.GetImagesInCollection();
        // Verify that the added images match the images in the collection
        addedImages.Should().BeEquivalentTo(collectionImages);
    }

    [TearDown]
    public async Task PageTearDown() 
    {
        await ResetUserCollection("Archived Likes");
    }

    public async Task PrepareCollection(string collectionName)
    {
        string targetedCollectionId = String.Empty;
       
        // Get existing collections for the user
        var collection = await UserService.GetUserCollection("huongle9197", _token);
        if (collection.Content != null)
        {
            // Deserialize collection response
            List<CollectionResponse> photosCollection = JsonConvert.DeserializeObject<List<CollectionResponse>>(collection.Content);
            // Find if the target collection already exists
            var matchedCollection = photosCollection?.FirstOrDefault(c =>
                    !string.IsNullOrEmpty(c.Title) &&
                    c.Title.Equals(collectionName, StringComparison.OrdinalIgnoreCase)); 
            // Get ID of the matched collection
            targetedCollectionId = matchedCollection?.Id ?? string.Empty;
        }
        
        // Determine if we need to recreate the collection
        if (targetedCollectionId.Equals(string.Empty))
        {
            _createCollectionFlag = false;
        }
        else
        {
            _createCollectionFlag = true;
        }
            // Delete the existing collection if found
            await CollectionService.DeleteCollection(targetedCollectionId, _token);
        
        // Create a new collection with the specified name
        CollectionRequest request = new CollectionRequest()
        {
            Title = collectionName
        };
        var createdCollectionResponse = await CollectionService.CreateCollection(request, _token);
        CollectionResponse createdCollection = new CollectionResponse();
        if (createdCollectionResponse.Content != null)
        {
             // Deserialize the response of created collection
            createdCollection = JsonConvert.DeserializeObject<CollectionResponse>(createdCollectionResponse.Content);
        }
        // Store the new collection ID
        DataStorage.Instance.Set("collectionId", createdCollection.Id);
    }

    public async Task ResetUserCollection(string collectionName)
    {
        // Get the ID of the created collection
        string targetedCollectionId = DataStorage.Instance.Get<string>("collectionId");
        // Delete the created collection
        await CollectionService.DeleteCollection(targetedCollectionId, _token);
        // If the collection existed before the test, recreate it to restore state
        if (_createCollectionFlag)
        {
            CollectionRequest request = new CollectionRequest()
            {
                Title = collectionName
            };
            await CollectionService.CreateCollection(request, _token);
        }
    }
}