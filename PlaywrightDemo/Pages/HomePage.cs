using Microsoft.Playwright;

namespace PlaywrightDemo.Pages;

public class HomePage
{
    private readonly IPage _page;

    public HomePage(IPage page)
    {
        _page = page;
    }

    ILocator lnkLogin => _page.GetByRole(AriaRole.Link, new() { Name = "Login" });
    ILocator lnkEmployeeList => _page.GetByRole(AriaRole.Link, new() { Name = "Employee List" });

    public async Task<LoginPage> ClickLoginAsync()
    {
        await lnkLogin.ClickAsync();
        return new LoginPage(_page);
    }

    public async Task<EmployeeListPage> ClickEmployeeListAsync()
    {
        await lnkEmployeeList.ClickAsync();
        return new EmployeeListPage(_page);
    }
}