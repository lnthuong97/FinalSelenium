using NUnit.Framework;
using UnsplashTest.Core.Utilities;

namespace UnsplashTest.Tests;

[SetUpFixture]
public class Hooks
{
    const string AppSettingsPath = "appsettings.json";

    [OneTimeSetUp]
    public void GlobalSetup()
    {
        ConfigurationUtils.InitConfiguration(AppSettingsPath);
    }

}
