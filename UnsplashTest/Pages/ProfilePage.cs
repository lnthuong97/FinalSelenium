using OpenQA.Selenium;
using UnsplashTest.Components;
using UnsplashTest.Core.Elements;
using UnsplashTest.Core.Shared;

namespace UnsplashTest.Pages;

/// <summary>
/// Represents the user profile page.
/// </summary>
public class ProfilePage
{
    private ImagePopup imagePopup;
    private Element _collectionsTab = new Element(By.CssSelector("a[data-testid=user-nav-link-collections]"));
    private Element _editProfileButton = new Element(By.CssSelector("div[class^='controls'] a"));
    private Element _fullnameText = new Element(By.CssSelector("div[class^='nameAndControls'] div[class^='name']"));
    public ProfilePage() : base() { }

    /// <summary>
    /// Navigates to the collections tab.
    /// </summary>
    public void AccessCollectionTab()
    {
        _collectionsTab.Click();
        imagePopup = new ImagePopup();
    }

    /// <summary>
    /// Navigates to the edit profile page.
    /// </summary>
    public void GoToEditProfilePage()
    {
        _editProfileButton.Click();
    }

    /// <summary>
    /// Opens a specific collection by name.
    /// </summary>
    /// <param name="collectionName">The name of the collection.</param>
    public void AccessCollection(string collectionName)
    {
        Element selectedCollection = new Element(By.XPath($"//div[normalize-space(.)='{collectionName}']/ancestor::div[contains(@class,'collectionContainer')]"));
        selectedCollection.Click();
    }

    /// <summary>
    /// Retrieves the names (alt text) of all images in the current collection view.
    /// </summary>
    /// <returns>A list of image names.</returns>
    public List<string> GetImagesInCollection()
    {
        List<string> collectionImages = new List<string>();
        Element images = new Element(By.CssSelector("img[data-testid='asset-grid-masonry-img']"));
        collectionImages = images.GetAttributeFromElements("alt");
        return collectionImages;
    }

    /// <summary>
    /// Clicks an image at a specific index.
    /// </summary>
    /// <param name="index">The 1-based index of the image.</param>
    public async Task ClickImageWithIndex(int index)
    {
        Element image = new Element(By.CssSelector($"figure[data-masonryposition='{index}']"));
        image.Click();
    }

    /// <summary>
    /// Removes an image from a collection.
    /// </summary>
    /// <param name="collectionName">The collection name.</param>
    /// <param name="index">The index of the image to remove.</param>
    public async Task DeleteImageFromCollection(string collectionName, int index)
    {
        ClickImageWithIndex(index);
        imagePopup.RemoveFromCollection(collectionName);
        imagePopup.CloseImagePopup();
        string imageName = imagePopup.GetImageName();
        DataStorage.Instance.Set("deletedImage", imageName);
    }

    /// <summary>
    /// Gets the full name of the user from the profile header.
    /// </summary>
    /// <returns>The user's full name.</returns>
    public string GetUserFullname()
    {
        return _fullnameText.GetTextFromElement();
    }
}
