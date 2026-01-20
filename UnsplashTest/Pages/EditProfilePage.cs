using OpenQA.Selenium;
using UnsplashTest.Core.Elements;

namespace UnsplashTest.Pages;

/// <summary>
/// Represents the edit profile page.
/// </summary>
public class EditProfilePage
{
    private Element _usernameInput = new Element(By.Id("user_username"));

    private Element _updateProfileButton = new Element(By.CssSelector("input[type='submit'][value='Update account']"));

    /// <summary>
    /// Enters a new username into the input field.
    /// </summary>
    /// <param name="username">The new username.</param>
    public void EnterUsername(string username)
    {
        _usernameInput.EnterText(username);
    }

    /// <summary>
    /// Clicks the button to confirm the profile update.
    /// </summary>
    public void ConfirmUpdateProfile()
    {
        _updateProfileButton.Click();
    }
    
    /// <summary>
    /// Updates the user's username by entering the new name and confirming.
    /// </summary>
    /// <param name="username">The new username.</param>
    public void UpdateProfileUsername(string username)
    {
        EnterUsername(username);
        ConfirmUpdateProfile();
    }
}