
using Microsoft.Playwright;
using System.Reflection;
using System.Text.Json;

namespace PlaywrightDemo
{
    public class BasicTests
    {
        [Test]
        public async Task Test1()
        {
            //Playwright 
            using var playwright = await Playwright.CreateAsync();


            //Browser Launch Settings
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
                TracesDir = "C:\\Users\\karthik\\source\\repos\\PlaywrightDemo\\PlaywrightDemo"
            };


            //Browser
            await using var browser = await playwright.Chromium.LaunchAsync(browserSettings);

            //Page
            var context = await browser.NewContextAsync();


            await context.Tracing.StartAsync(new()
            {
                Title = "EAAppTracing",
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });

            var page = await context.NewPageAsync();


            //URL
            await page.GotoAsync("http://eaapp.somee.com");

            await page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" }).FillAsync("admin");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("password");
            await page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Log off" }).ClickAsync();

            await context.Tracing.StopAsync(new()
            {
                Path = "C:\\Users\\karthik\\source\\repos\\PlaywrightDemo\\PlaywrightDemo\\SavedTrace.zip"
            });
        }


        [Test]
        public async Task LocatorTestAsync()
        {
            //Playwright 
            using var playwright = await Playwright.CreateAsync();


            //Browser Launch Settings
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
            };


            //Browser
            await using var browser = await playwright.Chromium.LaunchAsync(browserSettings);

            //Page
            var context = await browser.NewContextAsync();

            var page = await context.NewPageAsync();


            //URL
            await page.GotoAsync("http://eaapp.somee.com");

            await page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" }).FillAsync("admin");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("password");
            await page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync(new()
            {
                Force = true
            });
            await page.GetByRole(AriaRole.Link, new() { Name = "Employee List" }).ClickAsync(new()
            {
                Force = true
            });
            //Way 1 - Classical with XPATH
            //await page.Locator("//tr[td[contains(text(),'Ramesh')]]//a[text()='Edit']").ClickAsync();

            //Way 2
            //await page
            //    .GetByRole(AriaRole.Row, new() { Name = "ramesh@executeautomation.com" })
            //    .GetByRole(AriaRole.Link, new() { Name = "Edit" })
            //    .ClickAsync();


            //Way 3
            //await page
            //    .GetByRole(AriaRole.Row, new() { Name = "ramesh@executeautomation.com" })
            //    .Last
            //    .GetByRole(AriaRole.Link, new() { Name = "Edit" })
            //    .ClickAsync();

            //Way 4
            //await page
            //    .GetByRole(AriaRole.Row, new() { Name = "ramesh@executeautomation.com" })
            //    .Filter(new() { HasText = "5000" })
            //    .GetByRole(AriaRole.Link, new() { Name = "Edit" })
            //    .ClickAsync();


            //Get all ramesh's
            //var getAllRamesh = await page
            //    .GetByRole(AriaRole.Row, new() { Name = "ramesh@executeautomation.com" })
            //    .AllAsync();


            ////Way 5
            //await page
            //        .GetByRole(AriaRole.Row, new() { Name = "ramesh@executeautomation.com" })
            //        .Filter(new() { Has = page.GetByText("5000") })
            //        .GetByRole(AriaRole.Link, new() { Name = "Edit" })
            //        .ClickAsync();


            ////Way 6
            //await page
            //        .GetByRole(AriaRole.Row, new() { Name = "ramesh@executeautomation.com" })
            //        .And(page.GetByRole(AriaRole.Row, new() { Name = "5000" }))
            //        .GetByRole(AriaRole.Link, new() { Name = "Edit" })
            //        .ClickAsync();


            await page.Locator("//tr[td[contains(text(),'Ramesh')]]//a[text()='Edit']").ClickAsync();

        }

        [Test]
        public async Task SwitchToWindowAsync()
        {
            //Playwright 
            using var playwright = await Playwright.CreateAsync();


            //Browser Launch Settings
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
            };


            //Browser
            await using var browser = await playwright.Chromium.LaunchAsync(browserSettings);

            //Page
            var context = await browser.NewContextAsync();

            var page = await context.NewPageAsync();


            //URL
            await page.GotoAsync("https://executeautomation.com");

            await page.GetByRole(AriaRole.Button, new() { Name = "AI Courses" }).ClickAsync();

            //Popup Window
            var popupWindow = await page.RunAndWaitForPopupAsync(async () =>
            {
                await page.GetByRole(AriaRole.Link, new() { Name = "Start First Course" }).First.ClickAsync();
            });

            await page.BringToFrontAsync();
            await popupWindow.BringToFrontAsync();


            await page.GetByRole(AriaRole.Button, new() { Name = "Automation Courses" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Automation Courses" }).ClickAsync();
            await page.GetByRole(AriaRole.Navigation).Locator("div").Filter(new() { HasText = "All CoursesBrowse automation" }).Nth(1).ClickAsync();
            await page.GetByText("Custom Reporting").ClickAsync();


        }



        [Test]
        public async Task WaitMechanismAsync()
        {
            //Playwright 
            using var playwright = await Playwright.CreateAsync();


            //Browser Launch Settings
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
            };


            //Browser
            await using var browser = await playwright.Chromium.LaunchAsync(browserSettings);

            //Page
            var context = await browser.NewContextAsync();

            var page = await context.NewPageAsync();


            //URL
            await page.GotoAsync("http://eaapp.somee.com", new()
            {
                WaitUntil = WaitUntilState.DOMContentLoaded
            });



            await page.GetByRole(AriaRole.Link, new() { Name = "Login" }).WaitForAsync(new()
            {
                State = WaitForSelectorState.Attached
            });

            await page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();

            await page.WaitForURLAsync(url => url.Contains("/Account/Login"));

            await page.WaitForSelectorAsync("#UserName");

            await page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" }).FillAsync("admin");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("password");
            await page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync(new()
            {
                Force = true
            });
            await page.GetByRole(AriaRole.Link, new() { Name = "Employee List" }).ClickAsync(new()
            {
                Force = true
            });

        }


        [Test]
        public async Task NetworkInterceptAsync()
        {
            //Playwright 
            using var playwright = await Playwright.CreateAsync();


            //Browser Launch Settings
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
                Devtools = true
            };


            //Browser
            await using var browser = await playwright.Chromium.LaunchAsync(browserSettings);

            //Page
            var context = await browser.NewContextAsync();



            var page = await context.NewPageAsync();

            await page.RouteAsync("**/*", async route =>
            {
                var resourceType = route.Request.ResourceType;
                if (resourceType == "image")
                    await route.AbortAsync();
                else
                    await route.ContinueAsync();
            });


            //URL
            await page.GotoAsync("https://amazon.in", new()
            {
                WaitUntil = WaitUntilState.DOMContentLoaded
            });

            await page.WaitForTimeoutAsync(5000);

            

        }


        [Test]
        public async Task NetworkInterceptREquestsAsync()
        {
            //Playwright 
            using var playwright = await Playwright.CreateAsync();


            //Browser Launch Settings
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
                Devtools = true
            };


            //Browser
            await using var browser = await playwright.Chromium.LaunchAsync(browserSettings);

            //Page
            var context = await browser.NewContextAsync();



            var page = await context.NewPageAsync();

            await page.RouteAsync("**/Product/List", async route =>
            {
                var mockData = new
                {
                    products = new[]
                    {
                        new {id = 1, name = "Asus Motherboard", Description = "Computer motherboard", Price = 150, ProductType="2"}
                    }
                };

                await route.FulfillAsync(new()
                {
                    Status = 200,
                    ContentType = "application/json",
                    Body = JsonSerializer.Serialize(mockData)
                });
            });


            //URL
            await page.GotoAsync("http://localhost:8000", new()
            {
                WaitUntil = WaitUntilState.DOMContentLoaded
            });

            await page.GetByRole(AriaRole.Link, new() { Name = "Product" }).ClickAsync();

            await page.WaitForTimeoutAsync(5000);

        }


        [Test]
        public async Task HARRecorderAsync()
        {
            //Playwright 
            using var playwright = await Playwright.CreateAsync();


            //Browser Launch Settings
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
               
              
            };


            //Browser
            await using var browser = await playwright.Chromium.LaunchAsync(browserSettings);

            //Page
            var context = await browser.NewContextAsync();


            var page = await browser.NewPageAsync(new()
            {
               
                RecordHarPath = $"{Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)}/eaapp.har",
            });

            await page.RouteFromHARAsync($"{Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)}/eaapp.har", new()
            {
                Update = false
            });

            //URL
            await page.GotoAsync("http://localhost:8000", new()
            {
                WaitUntil = WaitUntilState.DOMContentLoaded
            });


            await page.ScreenshotAsync();


            await page.GetByRole(AriaRole.Link, new() { Name = "Product" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Edit" }).First.ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Details" }).First.ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Back to List" }).ClickAsync();
            await page.GetByRole(AriaRole.Cell, new() { Name = "Edit Details Delete" }).Nth(1).ClickAsync();
            await page.GetByText("Name Mouse Description Gaming").ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Back to List" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Details" }).Nth(3).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Back to List" }).ClickAsync();


            await page.WaitForTimeoutAsync(2000);

            await page.CloseAsync();

        }



    }
}