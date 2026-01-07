namespace Unsplash.Automation.Tests.Pages;
public class CollectionDetailPage : BasePage
{
    public CollectionDetailPage(IWebDriver driver) : base(driver) { }

    private By photos = By.CssSelector("figure[itemprop='image']");

    public int CountPhotos()
    {
        RefreshAndWait();
        driver.Navigate().Refresh(); // Ensure fresh state
        wait.Until(d => d.FindElements(photos).Count >= 0);
        return driver.FindElements(photos).Count;
    }

    public void RemoveAPhotoFromCollection(string collectionName)
    {
        var photoElements = wait.Until(d => d.FindElements(photos));
        if (photoElements.Count == 0) throw new Exception("No photos found in collection");

        bool removed = false;

        for (int i = 0; i < Math.Min(photoElements.Count, 5); i++)
        {
            // Refetch to avoid StaleElementReferenceException if DOM updated
            var currentPhotos = driver.FindElements(photos);
            if (i >= currentPhotos.Count) break;
            var photo = currentPhotos[i];
            
            // Hover to reveal controls
            new Actions(driver).MoveToElement(photo).Perform();
            Thread.Sleep(500);

            // Click "Add to Collection" button
            try {
                var manageBtn = photo.FindElement(By.CssSelector("button[aria-label='Add to Collection']"));
                manageBtn.Click();
            } catch {
                Console.WriteLine($"[DEBUG] Could not click manage button for photo {i}");
                continue;
            }

            // Wait for modal
            try {
                var modal = wait.Until(d => d.FindElement(By.XPath("//div[@role='dialog']")));
                
                // Find method matching our collection
                var collectionOption = wait.Until(d => 
                    d.FindElements(By.XPath("//div[@role='option']"))
                     .FirstOrDefault(c => c.Text.Contains(collectionName))
                );

                if (collectionOption != null)
                {
                     // Check if ticked (SVG presence)
                     bool isChecked = collectionOption.FindElements(By.TagName("svg")).Count > 0;
                     Console.WriteLine($"[DEBUG] Photo {i} in collection '{collectionName}'? {isChecked}");
                     
                     if (isChecked)
                     {
                         collectionOption.Click();
                         Console.WriteLine($"[DEBUG] Removed photo {i} from collection.");
                         removed = true;
                         // Close modal
                         new Actions(driver).SendKeys(Keys.Escape).Perform();
                         Thread.Sleep(1000);
                         break; // Done
                     }
                     else
                     {
                         Console.WriteLine($"[DEBUG] Photo {i} is NOT in collection (likely related photo). Skipping.");
                         // Close modal and continue
                         new Actions(driver).SendKeys(Keys.Escape).Perform();
                         Thread.Sleep(1000);
                     }
                }
                else
                {
                     Console.WriteLine($"[DEBUG] Collection {collectionName} not found in modal for photo {i}");
                     new Actions(driver).SendKeys(Keys.Escape).Perform();
                     Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] Error processing photo {i}: {ex.Message}");
                try { new Actions(driver).SendKeys(Keys.Escape).Perform(); } catch {}
            }
        }
        
        if (!removed) throw new Exception($"Failed to remove any photo from collection {collectionName}");
    }
}
