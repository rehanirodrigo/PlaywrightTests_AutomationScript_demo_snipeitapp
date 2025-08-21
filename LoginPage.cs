using Microsoft.Playwright;
using System.Threading.Tasks;

namespace AutomationScript.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        public LoginPage(IPage page) => _page = page;

        private ILocator Username => _page.Locator("input[name='username']");
        private ILocator Password => _page.Locator("input[name='password']");
        private ILocator LoginButton => _page.Locator("button[type='submit']");

        public async Task LoginAsync(string username, string password)
        {
            await _page.GotoAsync("https://demo.snipeitapp.com/login");
            await Username.FillAsync(username);
            await Password.FillAsync(password);
            await LoginButton.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }
}