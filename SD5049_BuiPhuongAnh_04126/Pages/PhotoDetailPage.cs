using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Unsplash.Automation.Tests.Pages;

public class PhotoDetailPage : BasePage
{
    public PhotoDetailPage(IWebDriver driver) : base(driver) { }

    private By userAvatar => By.CssSelector("div.TeO2Y img");
    private By followButton => By.XPath("//button[text()='Follow']");
    private By followingButton => By.XPath("//button[text()='Following']");

    public void HoverUserIcon()
    {
        Hover(userAvatar);
        wait.Until(d => d.FindElement(userAvatar).Displayed);
    }

    public void ClickFollowButton()
    {
        if (driver.FindElements(followingButton).Count > 0)
        {
           // Already following
           return;
        }

        wait.Until(ExpectedConditions.ElementToBeClickable(followButton)).Click();
        Thread.Sleep(1000); // Wait for API/UI update
    }

    public string GetFollowButtonText()
    {
        try 
        {
             return wait.Until(d => d.FindElement(followingButton)).Text;
        }
        catch (NoSuchElementException)
        {
             return wait.Until(d => d.FindElement(followButton)).Text;
        }
    }
    public void Download()
    {
        // Try multiple selectors
        // 1. Title "Download photo" (Main button usually)
        // 2. Link with text "Download free"
        // 3. Any link with download attribute as fallback
        
        try {
             var downloadBtn = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[@title='Download photo']")));
             downloadBtn.Click();
             Console.WriteLine("[DEBUG] Clicked Download by Title");
        }
        catch (WebDriverTimeoutException)
        {
             try {
                var btn = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//span[text()='Download free']/ancestor::a")));
                btn.Click();
                Console.WriteLine("[DEBUG] Clicked Download by Text");
             }
             catch (WebDriverTimeoutException)
             {
                 // Fallback to "small" download button sometimes present?
                 // Or just log current page source snippet?
                 Console.WriteLine("[DEBUG] Failed to find download button. trying generic a[download]");
                 var btn = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("a[download]")));
                 btn.Click();
             }
        }
    }
}
