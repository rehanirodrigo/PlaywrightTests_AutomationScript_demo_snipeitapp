using NUnit.Framework;
using Microsoft.Playwright;
using System.Threading.Tasks;
using AutomationScript.Pages;
using NUnitAssert = NUnit.Framework.Assert;

namespace AutomationScript.Tests
{
    public class Tests
    {
        private IBrowser _browser;
        private IPage _page;
        private IPlaywright _playwright;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1280, Height = 720 }
            });
            _page = await context.NewPageAsync();
        }

        [TearDown]
        public async Task Teardown()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Test]
        public async Task CreateAndValidateAssetTest()
        {
            var loginPage = new LoginPage(_page);
            var assetPage = new AssetPage(_page);
            var assetDetailsPage = new AssetDetailsPage(_page);

            // Login
            await loginPage.LoginAsync("admin", "password");
            System.Console.WriteLine("Login Successfull");

            //Create a new Macbook Pro 13" asset with the ready to deploy status and checked out to a random user
            // Navigate to Create Asset
            await assetPage.NavigateToCreateAssetAsync();
            
            // Fill asset details using helper methods
            await assetPage.SelectModelAsync("MacBook Pro 13");
            await assetPage.SelectStatusAsync("Deploy");
            await assetPage.AssignRandomUserAsync();
            var (assignedUserDisplay, assetTag) = await assetPage.GetAssignedUserDetailsAsync();

            // Submit asset
            await assetPage.SubmitAssetAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            //Find the asset you just created in the assets list to verify it was created successfully
            // Search for asset
            await assetDetailsPage.SearchAssetAsync(assetTag);

            var result = _page.Locator($"//*[contains(text(), '{assetTag}')]");
            await result.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 });

            //Navigate to the asset page from the list and validate relevant details from the asset creation
            // Navigate to asset details
            await result.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Validate asset details using assertions
            string status = await assetDetailsPage.GetStatusAsync();
            string simplifiedStatus = status.Contains("Ready to Deploy") ? "Ready to Deploy" : status.Trim();
            string assignedUser = await assetDetailsPage.GetAssignedUserAsync();
            
            NUnitAssert.That(status, Does.Contain("Ready to Deploy"));
            NUnitAssert.That(assignedUser, Is.EqualTo(assignedUserDisplay));

            System.Console.WriteLine($"Asset '{assetTag}' created with Status: '{simplifiedStatus}' and Assigned User: '{assignedUser}'");
        }
    }
}
