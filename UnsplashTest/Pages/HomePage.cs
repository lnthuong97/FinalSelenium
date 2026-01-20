using OpenQA.Selenium;
using UnsplashTest.Components;
using UnsplashTest.Core.Elements;
using UnsplashTest.Core.Shared;

namespace UnsplashTest.Pages;

/// <summary>
/// Represents the home/search page of Unsplash.
/// </summary>
public class HomePage : BasePage
{
    public ImagePopup imagePopup;
    public HomePage() : base()
    {
        imagePopup = new ImagePopup();
    }

    /// <summary>
    /// Clicks on an image at a specific index in the masonry grid.
    /// </summary>
    /// <param name="index">The 1-based index of the image.</param>
    public void ClickImageWithIndex(int index)
    {
        Element image = new Element(By.CssSelector($"figure[data-masonryposition='{index}']"));
        image.Click();
    }

    /// <summary>
    /// Finds and downloads a random image that is downloadable.
    /// </summary>
    public void DownloadRandomDownloadableImage()
    {
        var rnd = new Random();
        int index = rnd.Next(1, 21);
        bool isDownloadable = false;
        while (isDownloadable == false)
        {
            Element image = new Element(By.CssSelector($"figure[data-masonryposition='{index}']"));
            image.Click();
            if (imagePopup.IsDownloadable())
            {
                isDownloadable = true;
                imagePopup.DownloadImage();
            }
            imagePopup.CloseImagePopup();
            index = rnd.Next(1, 21);
        }
    }

    /// <summary>
    /// Randomly selects and adds a specified number of images to a collection.
    /// </summary>
    /// <param name="number">The number of images to add.</param>
    /// <param name="collectionName">The target collection name.</param>
    public void AddImagesRandomly(int number, string collectionName)
    {
        var rnd = new Random();
        var indexes = Enumerable.Range(1, 20)
                                .OrderBy(_ => rnd.Next())
                                .Take(number)
                                .ToList();
        List<string> imagesName = new List<string>();
        foreach (var index in indexes)
        {
            ClickImageWithIndex(index);
            imagePopup.AddToSelectedCollection(collectionName);
            string imageName = imagePopup.GetImageName();
            imagesName.Add(imageName);
            imagePopup.CloseImagePopup();
        }
        DataStorage.Instance.Set("AddedImages", imagesName);
    }

    /// <summary>
    /// Bookmarks an image at a specific index.
    /// </summary>
    /// <param name="index">The 1-based index of the image.</param>
    /// <returns>True if the image is successfully bookmarked.</returns>
    public bool BookmarkAnImageWithIndex(int index)
    {
        ClickImageWithIndex(index);
        imagePopup.BookmarkImage();
        return imagePopup.IsImageBookmarked();
    }
}
