using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightDemo.Pages
{
    public class CreateEmployeePage(IPage page)
    {
        ILocator txtName => page.GetByRole(AriaRole.Textbox, new() { Name = "Name" });
        ILocator txtSalary => page.GetByRole(AriaRole.Textbox, new() { Name = "Salary" });
        ILocator txtDurationWorked => page.GetByRole(AriaRole.Spinbutton, new() { Name = "DurationWorked" });
        ILocator txtGrade => page.GetByLabel("Grade");
        ILocator txtEmail => page.GetByRole(AriaRole.Textbox, new() { Name = "Email" });
        ILocator btnCreate => page.GetByRole(AriaRole.Button, new() { Name = "Create" });

        public async Task CreateEmployeeAsync(string name, string salary, string durarationWorked, string grade, string email)
        {
            await txtName.FillAsync(name);
            await txtSalary.FillAsync(salary);
            await txtDurationWorked.FillAsync(durarationWorked);
            await txtGrade.SelectOptionAsync(grade);
            await txtEmail.FillAsync(email);
            await btnCreate.ClickAsync();
        }
    }
}
