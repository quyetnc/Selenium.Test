using Unsplash.Automation.Tests.Pages;
using Unsplash.Automation.Tests.Utils;

namespace Unsplash.Automation.Tests.Tests;

[TestFixture]
public class Scenario01_ViewPhotographerProfileTests : BaseTest
{
[Test]
public void View_Photographer_Profile_Success()
{
    new LoginPage(driver)
        .Login(TestConfig.Email, TestConfig.Password);

    var home = new HomePage(driver);
    home.Open();
    home.OpenFirstPhoto();

    var photo = new PhotoDetailPage(driver);
    photo.HoverUserIcon();
    
    // Check if already following, if so unfollow to test follow or handle appropriately? 
    // Requirement says just "Click Follow button" and "observe button text turn into Following"
    // Assuming for this test we start with not following or just click follow.
    // The method ClickFollowButton handles 'Already following' by returning, but we need to verify text is 'Following'
    
    photo.ClickFollowButton();

    Assert.That(photo.GetFollowButtonText(), Is.EqualTo("Following"), 
        "Button text did not change to 'Following'");
}

}
