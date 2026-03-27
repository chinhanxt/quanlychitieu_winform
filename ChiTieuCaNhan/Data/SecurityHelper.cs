using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ChiTieuCaNhan
{
    public static class SecurityHelper
    {
        // Hàm băm mật khẩu bằng SHA256
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                // Chuyển chuỗi thành mảng byte
                byte[] bytes = Encoding.UTF8.GetBytes(password);

                // Băm dữ liệu
                byte[] hash = sha256.ComputeHash(bytes);

                // Chuyển mảng byte ngược lại thành chuỗi Hex
                StringBuilder result = new StringBuilder();
                foreach (byte b in hash)
                {
                    result.Append(b.ToString("x2")); // x2 để ra định dạng Hex (ví dụ: a4, 5b...)
                }
                return result.ToString();
            }
        }
    }
}
