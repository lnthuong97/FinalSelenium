using OpenQA.Selenium;
using UnsplashTest.Core.Elements;

namespace UnsplashTest.Components;

/// <summary>
/// Represents the image popup component that appears when an image is clicked.
/// </summary>
public class ImagePopup
{
    private Element _closeButton = new Element(By.CssSelector("div[class^='dismiss'] button"));

    private Element _addToCollectionButton = new Element(By.CssSelector("div[class^='stickyHeader'] button[aria-label='Add to Collection']"));

    private Element _imageName = new Element(By.CssSelector("button[class^='imageButton'] img"));

    private Element _createCollectionButton = new Element(By.CssSelector("button[class^='createCollection']"));

    private Element _collectionNameTextBox = new Element(By.CssSelector("input[name='title']"));

    private Element _privateCheckbox = new Element(By.CssSelector("input[name='privacy']"));

    private Element _submitCreatedCollectionButton = new Element(By.CssSelector("button[class^='submit']"));

    private Element _bookmarkButton = new Element(By.CssSelector("div[class^='stickyHeader'] button[aria-label='Bookmark']"));

    private Element _removeBookmarkButton = new Element(By.CssSelector("div[class^='stickyHeader'] button[aria-label='Remove Bookmark']"));

    private Element _downloadButton = new Element(By.XPath("//div[contains(@class, 'stickyHeader')]//a[contains(@data-testid, 'non-sponsor')]"));

    /// <summary>
    /// Closes the image popup.
    /// </summary>
    public void CloseImagePopup()
    {
        _closeButton.Click();
    }

    /// <summary>
    /// Adds the current image to a specific collection.
    /// </summary>
    /// <param name="collectionName">The name of the collection.</param>
    public void AddToSelectedCollection(string collectionName)
    {
        _addToCollectionButton.Click();
        Element selectedCollection = new Element(By.XPath($"//div[@role='option' and .//h4[normalize-space(text())='{collectionName}']]"));
        selectedCollection.Click();
        _addToCollectionButton.Click();
    }

    /// <summary>
    /// Gets the name (alt text) of the current image.
    /// </summary>
    /// <returns>The name of the image.</returns>
    public string GetImageName()
    {
        _imageName.WaitForElementToBeVisible();
        string imageName = _imageName.GetAttributeFromElement("alt");
        return imageName;
    }

    /// <summary>
    /// Creates a new collection and adds the current image to it.
    /// </summary>
    /// <param name="collectionName">The name of the new collection.</param>
    /// <param name="isPrivateCollection">Whether the collection should be private.</param>
    public void CreateCollectionAndAddCurrentImage(string collectionName, bool isPrivateCollection)
    {
        _addToCollectionButton.Click();
        _createCollectionButton.Click();
        _collectionNameTextBox.EnterText(collectionName);
        if (isPrivateCollection ) _privateCheckbox.Click();
        _submitCreatedCollectionButton.Click();
        _addToCollectionButton.Click();
    }
    
    /// <summary>
    /// Removes the current image from a specific collection.
    /// </summary>
    /// <param name="collectionName">The name of the collection.</param>
    public void RemoveFromCollection(string collectionName)
    {
        _addToCollectionButton.Click();
        Element selectedCollection = new Element(By.XPath($"//div[@role='option' and .//h4[normalize-space(text())='{collectionName}']]"));
        selectedCollection.Click();
        _addToCollectionButton.Click();
    }
    /// <summary>
    /// Bookmarks the current image.
    /// </summary>
    public void BookmarkImage()
    {
        _bookmarkButton.Click();
    }

    /// <summary>
    /// Checks if the image is currently bookmarked.
    /// </summary>
    /// <returns>True if bookmarked, otherwise false.</returns>
    public bool IsImageBookmarked()
    {
        return _removeBookmarkButton.IsDisplayed();
    }

    /// <summary>
    /// Removes the bookmark from the current image.
    /// </summary>
    public void RemoveBookmark()
    {
        _removeBookmarkButton.Click();
    }

    /// <summary>
    /// Checks if the image can be downloaded.
    /// </summary>
    /// <returns>True if downloadable, otherwise false.</returns>
    public bool IsDownloadable()
    {
        return _downloadButton.IsDisplayed();
    }

    /// <summary>
    /// Downloads the current image.
    /// </summary>
    public void DownloadImage()
    {
        _downloadButton.Click();
    }
}
