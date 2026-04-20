using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;
using System.Security.Claims;

namespace SaleManagementCore.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SaleManagementContext _context;

        public LoginModel(SaleManagementContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; } = default!;

        [BindProperty]
        public string Password { get; set; } = default!;

        public string ErrorMessage { get; set; } = default!;

        public void OnGet()
        {
            // Xóa session cũ nếu có lúc mở trang đăng nhập
            HttpContext.SignOutAsync("MyCookieAuth");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Truy vấn kiểm tra User trong Database
            // LƯU Ý: Nếu tên cột của bạn khác (ví dụ UserName, PassWord) thì sửa lại cho đúng nhé
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == Username && u.Password == Password);

            if (user == null)
            {
                ErrorMessage = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return Page();
            }

            // Tạo thẻ chứng minh nhân dân (Claims) cho User
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            // Cấp phát Cookie và Đăng nhập
            await HttpContext.SignInAsync("MyCookieAuth", principal);

            // Đăng nhập thành công thì đá về trang chủ
            return RedirectToPage("/Index");
        }
    }
}