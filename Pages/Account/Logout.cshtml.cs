using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SaleManagementCore.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync()
        {
            // Thu hồi Cookie
            await HttpContext.SignOutAsync("MyCookieAuth");
            // Đá về lại trang đăng nhập
            return RedirectToPage("/Account/Login");
        }
    }
}