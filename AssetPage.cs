using Microsoft.Playwright;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AutomationScript.Pages
{
    public class AssetPage
    {
        private readonly IPage _page;
        public AssetPage(IPage page) => _page = page;

        // Locators
        private ILocator CreateNew_button => _page.Locator("xpath=/html/body/div[1]/header/nav/div[2]/ul/li[7]/a");
        private ILocator Asset_option => _page.Locator("xpath=/html/body/div[1]/header/nav/div[2]/ul/li[7]/ul/li[1]/a");
        private ILocator ModelDropdown => _page.Locator("//*[@id='select2-model_select_id-container']");
        private ILocator StatusDropdown => _page.Locator("//*[@id='select2-status_select_id-container']");
        private ILocator AssignedUserDropdown => _page.Locator("//*[@id='select2-assigned_user_select-container']");
        private ILocator SubmitButton => _page.Locator("//*[@id='submit_button']");
        
        
        // Navigate to "Create Asset" page
        public async Task NavigateToCreateAssetAsync()
        {
            await CreateNew_button.ClickAsync();
            await _page.WaitForSelectorAsync("text=Asset");
            await Asset_option.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task SelectDropdownOptionAsync(ILocator container, string optionText)
        {
            await container.ClickAsync();
            await _page.Locator("ul.select2-results__options").WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 });
            await _page.Locator("li.select2-results__option", new PageLocatorOptions {HasTextString = optionText}).ClickAsync();
        }

        // Select model using helper
        public async Task SelectModelAsync(string modelName) => await SelectDropdownOptionAsync(ModelDropdown, modelName);

        // Select status using helper
        public async Task SelectStatusAsync(string statusName) => await SelectDropdownOptionAsync(StatusDropdown, statusName);
        
        // Assign a random user
        public async Task AssignRandomUserAsync()
        {
            await AssignedUserDropdown.ClickAsync();
            var userOptions = _page.Locator("ul.select2-results__options li");
            var allUsers = await userOptions.AllAsync();
            var random = new Random();
            await allUsers[random.Next(allUsers.Count)].ClickAsync();
        }
        public async Task<(string AssignedUserDisplay, string AssetTag)> GetAssignedUserDetailsAsync()
        {
            string asset_tag = await _page.Locator("//*[@id='asset_tag']").InputValueAsync();

            // Save user value (text inside select2 container)
            string assignedUserFull = await _page.Locator("//*[@id='select2-assigned_user_select-container']").InnerTextAsync();

            // Remove the leading "×" if present
            assignedUserFull = assignedUserFull.Replace("×", "").Trim();

            // Split before "-" to discard ID part
            string beforeId = assignedUserFull.Split('-')[0].Trim();

            // Extract the name part before the "("
            string namePart = beforeId.Split('(')[0].Trim();

            // Split by comma and reformat as "Firstname Lastname"
            string[] parts = namePart.Split(',');
            string assignedUserDisplay = parts.Length == 2
                ? parts[1].Trim() + " " + parts[0].Trim()
                : namePart;
            return (assignedUserDisplay, asset_tag);
        }
        
        public async Task SubmitAssetAsync() => await SubmitButton.ClickAsync();
    }
}
