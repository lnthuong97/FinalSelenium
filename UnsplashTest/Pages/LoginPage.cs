using OpenQA.Selenium;
using UnsplashTest.Core.Elements;

namespace UnsplashTest.Pages;

/// <summary>
/// Represents the login page.
/// </summary>
public class LoginPage : BasePage
{
    private Element _emailField = new Element(By.CssSelector("input[name='email']"));
    private Element _passwordField = new Element(By.CssSelector("input[name='password']"));
    private Element _loginButton = new Element(By.XPath("//button[@type='submit' and normalize-space(text())='Login']"));

    public LoginPage(): base() { }
    /// <summary>
    /// Enters the email address.
    /// </summary>
    /// <param name="email">The email address.</param>
    public void EnterEmail(string email)
    {
        _emailField.EnterText(email);
    }

    /// <summary>
    /// Enters the password.
    /// </summary>
    /// <param name="password">The password.</param>
    public void EnterPassword(string password)
    {
        _passwordField.EnterText(password);
    }

    /// <summary>
    /// Clicks the login button.
    /// </summary>
    public void ClickLoginButton()
    {
        _loginButton.Click();
    }

    /// <summary>
    /// Performs the full login action with email and password.
    /// </summary>
    /// <param name="email">The email address.</param>
    /// <param name="password">The password.</param>
    public void Login(string email, string password)
    {
        EnterEmail(email);
        EnterPassword(password);
        ClickLoginButton();
    }
}
