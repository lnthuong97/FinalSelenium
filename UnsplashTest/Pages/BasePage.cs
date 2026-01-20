using UnsplashTest.Components;

namespace UnsplashTest.Pages;

/// <summary>
/// Base page class that includes common components like the navigation bar.
/// </summary>
public class BasePage
{
    public NavigationBar navigationBar;
    public BasePage() {
        navigationBar = new NavigationBar();
    }
}
