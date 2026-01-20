using OpenQA.Selenium;
using UnsplashTest.Core.Elements;

namespace UnsplashTest.Components;

/// <summary>
/// Represents the navigation bar component.
/// </summary>
public class NavigationBar
{
    private Element _loginIcon = new Element(By.XPath("//a[@aria-label='Log in / Sign up' and contains(@href, '/login')]"));

    private Element _profileIcon = new Element(By.CssSelector("button[aria-label='Profile']"));

    private Element _profileLink = new Element(By.CssSelector("a[class^='profileLink']"));

    /// <summary>
    /// Navigates to the login page.
    /// </summary>
    public void GoToLoginPage()
    {
        _loginIcon.Click();
    }

    /// <summary>
    /// Navigates to the user profile page.
    /// </summary>
    public void GoToProfilePage()
    {
        _profileIcon.Click();
        _profileLink.Click();
    }

}
