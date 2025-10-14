using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightDemo.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page) {
            _page = page;
        }

        ILocator txtUserName => _page.GetByRole(AriaRole.Textbox, new() { Name = "UserName" });

        ILocator txtPassword => _page.GetByRole(AriaRole.Textbox, new() { Name = "Password" });

        ILocator btnButton => _page.GetByRole(AriaRole.Button, new() { Name = "Log in" });

        public async Task<HomePage> LoginAsync(string userName, string password)
        {

            //await txtUserName.FillAsync(userName);
            //await txtPassword.FillAsync(password);
            await btnButton.ClickAsync();
            await txtUserName.ClearAndFillElementAsync(userName);
            return new HomePage(_page);
        }

    }
}
