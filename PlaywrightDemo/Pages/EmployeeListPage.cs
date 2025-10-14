using Microsoft.Playwright;

namespace PlaywrightDemo.Pages;

public class EmployeeListPage(IPage page)
{
    ILocator btnCreate => page.GetByRole(AriaRole.Link, new() { Name = "Create New" });

    public async Task<CreateEmployeePage> CreateEmployeeAsync()
    {
        await btnCreate.ClickAsync();
        return new CreateEmployeePage(page);
    }
}
