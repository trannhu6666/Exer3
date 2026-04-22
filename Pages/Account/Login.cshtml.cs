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

        // 1. Đổi Username thành Email
        [BindProperty]
        public string Email { get; set; } = default!;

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
            // Cắt sạch khoảng trắng dư thừa lỡ gõ nhầm
            var inputEmail = Email?.Trim() ?? "";
            var inputPass = Password?.Trim() ?? "";

            if (string.IsNullOrEmpty(inputEmail) || string.IsNullOrEmpty(inputPass))
            {
                ErrorMessage = "Vui lòng nhập đầy đủ Email và Mật khẩu!";
                return Page();
            }

            // 2. Truy vấn bằng Email (Nhớ kiểm tra tên cột trong DB của bạn có đúng là 'Email' không nhé)
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.Trim() == inputEmail && u.Password.Trim() == inputPass);

            if (user == null)
            {
                ErrorMessage = "Email hoặc mật khẩu không đúng!";
                return Page();
            }

            // 3. Tạo thẻ chứng minh nhân dân (Gắn Tên hoặc Email lên thanh Menu)
            var claims = new List<Claim>
            {
                // Bạn có thể để u.Email hoặc u.FullName nếu DB bạn có cột Tên
                new Claim(ClaimTypes.Name, user.Email.Trim())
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