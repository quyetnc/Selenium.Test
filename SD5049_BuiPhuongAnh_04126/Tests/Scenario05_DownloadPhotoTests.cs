using Unsplash.Automation.Tests.Pages;
using Unsplash.Automation.Tests.Utils;

namespace Unsplash.Automation.Tests.Tests;

[TestFixture]
public class Scenario05_DownloadPhotoTests : BaseTest
{
    [Test]
    public void Download_Photo_Success()
    {
        // 1. Log in
        new LoginPage(driver).Login(TestConfig.Email, TestConfig.Password);

        // 2. Open a random photo
        var home = new HomePage(driver);
        home.Open();
        home.OpenFirstPhoto();

        var photoPage = new PhotoDetailPage(driver);
        
        // 3. Prepare for download verification
        string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        
        // Cleanup specific files if we can predict the name, but Unsplash names are random strings.
        // We'll check for *new* files.
        // Get snapshot of current files
        var beforeFiles = Directory.GetFiles(downloadsPath);

        // 4. Download
        photoPage.Download();
        
        // 5. Wait for file to appear
        string? downloadedFile = null;
        for (int i = 0; i < 20; i++) // Wait up to 20s
        {
            Thread.Sleep(1000);
            var currentFiles = Directory.GetFiles(downloadsPath);
            var newFiles = currentFiles.Except(beforeFiles).ToList();
            
            if (newFiles.Any())
            {
                // Check if any ending in .crdownload (partial chrome download) are present?
                if (newFiles.Any(f => f.EndsWith(".crdownload") || f.EndsWith(".tmp")))
                {
                    continue; // Still downloading
                }

                // Assume the new valid file is our download
                downloadedFile = newFiles.FirstOrDefault(f => f.EndsWith(".jpg") || f.EndsWith(".jpeg") || f.EndsWith(".png"));
                if (downloadedFile != null) break;
            }
        }

        Assert.That(downloadedFile, Is.Not.Null, "File was not downloaded successfully");
        Assert.That(File.Exists(downloadedFile), Is.True, "Downloaded file does not exist");
        
        Console.WriteLine($"[DEBUG] Downloaded file: {downloadedFile}");

        // Cleanup
        try
        {
            if (downloadedFile != null) File.Delete(downloadedFile);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WARNING] Failed to clean up file {downloadedFile}: {ex.Message}");
        }
    }
}
