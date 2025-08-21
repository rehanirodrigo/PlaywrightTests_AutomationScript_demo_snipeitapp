using Microsoft.Playwright;
using System.Threading.Tasks;

namespace AutomationScript.Pages
{
    public class AssetDetailsPage
    {
        private readonly IPage _page;
        public AssetDetailsPage(IPage page) => _page = page;
        
        private ILocator SearchInput => _page.Locator("xpath=//*[@id='webui']/div/div/div/div/div/div/div[1]/div[1]/div[3]/div/input");
        private ILocator StatusDiv => _page.Locator("xpath=//div[@class='col-md-3']/strong[text()='Status']/parent::div/following-sibling::div");
        private ILocator UserLink => StatusDiv.Locator("xpath=.//a");
        
        public async Task SearchAssetAsync(string assetTag)
        {
            await SearchInput.FillAsync(assetTag);
            await SearchInput.PressAsync("Enter");
        }
        
        public async Task<string> GetStatusAsync()
        {
            string status = await StatusDiv.InnerTextAsync();
            return status.Trim();
        }
        
        public async Task<string> GetAssignedUserAsync() => (await UserLink.InnerTextAsync()).Trim();
    }
}