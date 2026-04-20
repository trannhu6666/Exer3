using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // 1. BẮT BUỘC PHẢI THÊM DÒNG NÀY

namespace SaleManagementCore.Models
{
    public partial class Users
    {
        [Key] // 2. THÊM DÒNG NÀY ĐỂ BÁO ĐÂY LÀ KHÓA CHÍNH
        public int UserId { get; set; }

        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool? Lock { get; set; }
    }
}