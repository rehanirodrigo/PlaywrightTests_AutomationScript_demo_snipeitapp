# Snipe-IT Asset Automation using .NET 9 and Playwright

This project demonstrates how to automate the creation and verification of an asset in the [Snipe‑IT](https://snipeitapp.com/) demo environment using C#, .NET 9 and Microsoft Playwright. The test logs into the demo site, creates a new **MacBook Pro 13"** asset with a **Ready to Deploy** status, assigns it to a random user, then verifies that the asset appears in the list and the details page reflects the values entered.

## Prerequisites

* [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download) installed on your machine. You can verify your installation by running:

  ```bash
  dotnet --version
  ```

* Playwright browsers. When you run the tests for the first time, Playwright will download the required browser binaries automatically. If you want to install them ahead of time, you can run:

  ```bash
  dotnet tool install --global Microsoft.Playwright.CLI
  playwright install
  ```

## Running the tests

1. Restore the NuGet packages and build the project:

   ```bash
   dotnet build
   ```

2. Execute the tests. The first run will download the browsers used by Playwright. Subsequent runs will reuse the downloaded binaries:

   ```bash
   dotnet test
   ```

3. The `CreateAndValidateAssetTest` test case will open a Chromium browser window (non‑headless), perform all actions, and assert that the asset was created correctly. After the test completes, the browser will close automatically.

## Project structure

* LoginPage.cs` – Encapsulates the login functionality.
* AssetPage.cs` – Encapsulates interactions with the asset creation page (model selection, status selection, assigning a user, etc.).
* AssetDetailsPage.cs` – Provides helpers for searching and verifying asset details on the asset list/details pages.
* UnitTest1.cs` – Contains the end‑to‑end test that ties the page objects together.

## Notes

* The test uses `Ready to Deploy` as the status. If the status names change in the Snipe‑IT demo, update the call to `SelectStatusAsync` accordingly.
* The automation is designed for the demo instance (`https://demo.snipeitapp.com`). Running it against another instance may require adjustments to selectors or test data.

Feel free to fork this repository and adapt it to your own asset management automation needs.
