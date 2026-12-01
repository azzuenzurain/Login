
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using System.Text.RegularExpressions;
using static Microsoft.Playwright.Assertions;


namespace PlaywrightBDD.Login;

    [Binding]
    public class SuccessLoginWithValidCredentialsStepDefinitions
    {
    private readonly IPage _page;

    // Inject the Playwright context/driver or IPage from your Hooks/DI container
    public SuccessLoginWithValidCredentialsStepDefinitions(IPage page)
    {
        _page = page;
    }

    [Given("that I access login page")]
        public async Task GivenThatIAccessLoginPage()
        {
            await _page.GotoAsync("https://qainterview.netlify.app/");
        }

        [When("enter valid username and password")]
        public async Task WhenEnterValidUsernameAndPassword()
        {
            await _page.FillAsync("#username", "Alice");
            await _page.FillAsync("#password", "Qwertyuiop123!");
        }

        [When("click on the login button")]
        public async Task WhenClickOnTheLoginButton()
        {
            await _page.Locator("button[type='submit']").ClickAsync();
        }

        [Then("it should be redirected to the dashboard page")]
        public async Task ThenItShouldBeRedirectedToTheDashboardPage()
        {
        // Wait until redirected to dashboard.html
        await Expect(_page).ToHaveURLAsync("https://qainterview.netlify.app/dashboard.html");

        // Verify the text on the #greeting element
        var greeting = _page.Locator("#greeting");
        await Expect(greeting).ToHaveTextAsync("Hi Alice!");
    }

    }

