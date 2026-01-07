using Unsplash.Automation.Tests.Pages;
using Unsplash.Automation.Tests.Utils;

namespace Unsplash.Automation.Tests.Tests;

[TestFixture]
public class Scenario04_RemovePhotosFromCollectionTests : BaseTest
{
    private UnsplashApiClient apiClient;
    private string collectionId;

    // Setup is handled by BaseTest and in-test Login


    [Test]
    public async Task Remove_Photo_From_Collection_Success()
    {
        // 1. Log in
        new LoginPage(driver).Login(TestConfig.Email, TestConfig.Password);

        // Init API client for teardown
        var cookies = driver.Manage().Cookies.AllCookies;
        var cookieString = string.Join("; ", cookies.Select(c => $"{c.Name}={c.Value}"));
        // Try get CSRF just in case teardown needs it
        string? csrfToken = null;
        try { csrfToken = (string)((IJavaScriptExecutor)driver).ExecuteScript("return document.querySelector('meta[name=\"csrf-token\"]')?.content;"); } catch { }
        apiClient = new UnsplashApiClient(cookieString, csrfToken);

        // 2. Create private collection & Add photos via UI
        var title = "TC_" + DateTime.Now.Ticks.ToString()[^6..];
        var home = new HomePage(driver);
        home.Open();

        // Add 2 photos (creates collection on first, adds to it on second)
        home.CreateCollectionAndAddPhotos(title, 2);

        // 3. Navigate to collection to get ID and remove photo
        var collectionsPage = new CollectionsPage(driver);
        collectionsPage.OpenCollections();
        collectionsPage.OpenCollection(title);

        collectionId = collectionsPage.GetCurrentCollectionId();

        var collectionDetail = new CollectionDetailPage(driver);

        // Verify we see 2 photos initially (wait for sync)
        int initialCount = 0;

        initialCount = collectionDetail.CountPhotos();
        Assert.That(initialCount, Is.GreaterThanOrEqualTo(2), "Initial photo count should be at least 2");

        collectionDetail.RemoveAPhotoFromCollection(title);

        // 5. Verify removal
        // Refresh to be sure
        driver.Navigate().Refresh();
        var finalCount = collectionDetail.CountPhotos();
        Assert.That(finalCount, Is.LessThan(initialCount), "Photo count should decrease (related photos may also disappear)");
        Assert.That(finalCount, Is.GreaterThanOrEqualTo(1), "Should still have at least 1 photo left");
    }

    [TearDown]
    public async Task TearDown()
    {
        if (collectionId != null)
        {
            try
            {
                await apiClient.DeleteCollection(collectionId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Failed to clean up collection {collectionId}: {ex.Message}");
            }
        }
    }
}
