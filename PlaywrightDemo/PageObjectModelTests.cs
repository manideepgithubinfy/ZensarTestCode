using Microsoft.Playwright;
using PlaywrightDemo.Pages;

namespace PlaywrightDemo
{
    [TestFixture]
    public class PageObjectModelTests
    {

        private IPage _page;


        [SetUp]
        public async Task SetupPlaywright()
        {

            //Playwright 
            var playwright = await Playwright.CreateAsync();

            //Browser Launch Settings
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
            };

            //Browser
            var browser = await playwright.Chromium.LaunchAsync(browserSettings);

            //Page
            var context = await browser.NewContextAsync();

            _page = await context.NewPageAsync();

            //URL
            await _page.GotoAsync("http://eaapp.somee.com");
        }

        [Test]
        public async Task CreateNewEmployeeAsync()
        {
            HomePage homePage = new HomePage(_page);
            await homePage.ClickLoginAsync();

            var loginPage = new LoginPage(_page);
            await loginPage.LoginAsync("admin", "password");

            await homePage.ClickEmployeeListAsync();

            var employeeList = new EmployeeListPage(_page);
            await employeeList.CreateEmployeeAsync();

            var createEmployee = new CreateEmployeePage(_page);
            await createEmployee.CreateEmployeeAsync("Jacob", "2000", "30", "Senior", "jacob@g.com");
        }

        [Test]
        public async Task CreateNewEmployeeWithPageNavigationAsync()
        {
            HomePage homePage = new HomePage(_page);
            var loginPage = await homePage.ClickLoginAsync();

            await loginPage.LoginAsync("admin", "password");

            var employeeList = await homePage.ClickEmployeeListAsync();

            var createEmployee = await employeeList.CreateEmployeeAsync();

            await createEmployee.CreateEmployeeAsync("Jacob", "2000", "30", "Senior", "jacob@g.com");
        }



        [TearDown]
        public async Task ClosePlaywright() => await _page.CloseAsync();

    }
}
