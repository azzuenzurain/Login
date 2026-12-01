using Microsoft.Playwright;
using Reqnroll;
using Reqnroll.BoDi;

namespace Test1.StepDefinitions;

[Binding]
public class Hooks
{
    private readonly IObjectContainer _container;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public Hooks(IObjectContainer container)
    {
        _container = container;
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        _playwright = await Playwright.CreateAsync();

        _browser = await _playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false,
                Channel = "chrome",
                SlowMo = 500
            });

        var page = await _browser.NewPageAsync();

        _container.RegisterInstanceAs<IPage>(page);
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        if (_browser != null)
        {
            await Task.Delay(5000);

            if (_browser != null)
                await _browser.CloseAsync();

            _playwright?.Dispose();
        }
    }
}
