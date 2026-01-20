using OpenQA.Selenium;

namespace UnsplashTest.Core.Elements;

public class Element
{
    public By by { get; set; }
    public int TimeOut { get; set; }
    private static int _timeOut = 15;
    public Element(By by, int timeout)
    {
        this.by = by;
        TimeOut = timeout;
    }

    public Element(By by) : this(by, _timeOut) { }
}
