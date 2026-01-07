namespace Unsplash.Automation.Tests.Pages;

public class HomePage : BasePage
{
    public HomePage(IWebDriver driver) : base(driver) { }
    // private By photos => By.CssSelector("figure[itemprop='image']");
    // private By bookmarkButtonInPhoto =>By.CssSelector("button[aria-label='Bookmark']");
    private By photoCards = By.CssSelector("figure[itemprop='image']");
    private By bookmarkButtons = By.CssSelector("button[aria-label='Bookmark']");
    private By addToCollectionBtn = By.XPath(".//button[@aria-label='Add to Collection']");
    private By createCollectionBtn = By.CssSelector("button[class*='createCollectionButton']");
    private By nameInput = By.CssSelector("input[name='title']");
    private By privateCheckbox = By.CssSelector("input[name='privacy']");
    private By createSubmitBtn = By.XPath("//button[.//span[text()='Create collection']]");
    private By collectionOptions = By.XPath("//div[@role='option']");
    private By collectionsList = By.XPath("//div[@role='listbox' or @aria-label='Collections']");
    private By collectionSearchInput = By.CssSelector("input[placeholder*='Search']");
    public void Open()
    {
        driver.Navigate().GoToUrl("https://unsplash.com");
        wait.Until(d => d.Url.Contains("unsplash.com"));
        wait.Until(d => d.FindElements(photoCards).Count > 0);
    }

    public void OpenFirstPhoto()
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

        string? href = wait.Until(d =>
        {
            try
            {
                return (string?)((IJavaScriptExecutor)d).ExecuteScript(@"
                    const link = document.querySelector(""figure[itemprop='image'] a[href*='/photos/']"");
                    return link ? link.href : null;
                ");
            }
            catch
            {
                return null;
            }
        });

        if (string.IsNullOrEmpty(href))
            throw new Exception("Unable to retrieve the link to the first photo.");

        driver.Navigate().GoToUrl(href);

        wait.Until(d =>
        {
            if (d is not IJavaScriptExecutor js)
                return false;

            return js.ExecuteScript("return document.readyState")?.ToString() == "complete";
        });
    }

    public void BookmarkRandomPhotos(int count)
    {
        int bookmarked = 0;
        int safety = 0;

        while (bookmarked < count && safety < 50)
        {
            safety++;

            var photos = wait.Until(d => d.FindElements(photoCards));

            foreach (var photo in photos)
            {
                if (bookmarked >= count)
                    return;

                try
                {
                    // Scroll photo to center of screen
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript(
                            "arguments[0].scrollIntoView({block:'center'});",
                            photo
                        );

                    Thread.Sleep(300);

                    // Find bookmark button INSIDE photo
                    var bookmarkBtn = photo.FindElements(
                        By.CssSelector("button[aria-label='Bookmark']")
                    ).FirstOrDefault();

                    if (bookmarkBtn == null)
                        continue;

                    // JS click (DO NOT use Actions)
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", bookmarkBtn);

                    bookmarked++;
                    Thread.Sleep(600);
                }
                catch (StaleElementReferenceException)
                {
                    continue;
                }
            }

            // Scroll to load more photos
            ((IJavaScriptExecutor)driver)
                .ExecuteScript("window.scrollBy(0, window.innerHeight);");

            Thread.Sleep(800);
        }

        if (bookmarked < count)
            throw new Exception($"Only bookmarked {bookmarked}/{count} photos");
    }

public string CreateCollectionAndAddPhotos(string collectionName, int count)
{
    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
    string collectionId = null;

    for (int i = 0; i < count; i++)
    {
        // 🔹 Scroll photo vào giữa màn hình
        ((IJavaScriptExecutor)driver).ExecuteScript(@"
            const photos = document.querySelectorAll(""figure[itemprop='image']"");
            photos[arguments[0]].scrollIntoView({ block: 'center' });
        ", i);

        Thread.Sleep(600);

        // 🔹 Click Add to Collection
        ((IJavaScriptExecutor)driver).ExecuteScript(@"
            const photos = document.querySelectorAll(""figure[itemprop='image']"");
            photos[arguments[0]]
                .querySelector(""button[aria-label='Add to Collection']"")
                .click();
        ", i);

        // 🔹 Wait popup open
        var dialog = wait.Until(d =>
            d.FindElements(By.XPath("//div[@role='dialog']")).FirstOrDefault()
        );

        if (i == 0)
        {
            // 🔹 Create new collection
            wait.Until(ExpectedConditions.ElementToBeClickable(createCollectionBtn)).Click();
            Console.WriteLine($"[DEBUG] Clicked Create New Collection button");
            
            var input = wait.Until(ExpectedConditions.ElementIsVisible(nameInput));
            input.Click();
            input.SendKeys(collectionName);
            Console.WriteLine($"[DEBUG] Entered name: {collectionName}");
            
            driver.FindElement(privateCheckbox).Click();
            
            var btn = driver.FindElement(createSubmitBtn);
            Console.WriteLine($"[DEBUG] Create button enabled: {btn.Enabled}, Displayed: {btn.Displayed}");
            btn.Click();
            Console.WriteLine($"[DEBUG] Clicked Create button");

            // Wait for creation to complete
            // Wait for the "Create collection" view to go away or success
            Thread.Sleep(5000); // Increased wait even more
            
            // Verify creation by waiting for the new collection to appear in the list (if it switches back)
            // Or just trust it for now with the sleep.
        }
        else
        {
            // 🔹 Tick existing collection
            bool found = false;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                try 
                {
                    Console.WriteLine($"[DEBUG] Attempt {attempt+1} to find collection...");
                    
                    // Wait for list to load (soft wait)
                    try {
                        wait.Until(d => d.FindElements(collectionOptions).Count > 0);
                    } catch {}

                    // Search
                    var search = driver.FindElements(collectionSearchInput).FirstOrDefault();
                    if (search != null && search.Displayed)
                    {
                        search.Clear();
                        search.SendKeys(collectionName);
                        Thread.Sleep(2000); 
                    }

                    wait.Until(d => d.FindElements(collectionOptions).Any(c => c.Text.Contains(collectionName)));
                    
                    driver.FindElements(collectionOptions).First(c => c.Text.Contains(collectionName)).Click();
                    Console.WriteLine("[DEBUG] Clicked collection.");
                    found = true;
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[DEBUG] Attempt {attempt+1} failed: {ex.Message}");
                    // Close and reopen if possible? 
                    // Can't easily reopen for the SAME photo index without complex logic.
                    // Just Refresh list?
                    // Maybe close modal and reopen it?
                    CloseAddToCollectionModal();
                    Thread.Sleep(1000);
                    
                    // Re-open modal for the current photo index (i)
                    // We need 'i' here. But 'i' is from the loop.
                    // Instead of complex reopen, let's just wait longer?
                    // Or search again.
                    
                    // Re-opening logic:
                    ((IJavaScriptExecutor)driver).ExecuteScript(@"
                        const photos = document.querySelectorAll(""figure[itemprop='image']"");
                        photos[arguments[0]]
                            .querySelector(""button[aria-label='Add to Collection']"")
                            .click();
                    ", i);
                    Thread.Sleep(1000);
                }
            }
            
            if (!found) throw new Exception($"Failed to find collection {collectionName} after 3 attempts");
        }

        // ✅ BẮT BUỘC: ESC sau MỖI lần add
        CloseAddToCollectionModal();

        Thread.Sleep(800); // đảm bảo popup đóng hẳn trước vòng sau
    }

    return collectionId;
}

}