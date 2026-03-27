using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChiTieuCaNhan.Data;

namespace ChiTieuCaNhan
{
    public class UsedAI
    {
        public static void MarkUserAsAIUser(int userId)
        {
            try
            {
                using (var db = new MyDbContext()) // Khởi tạo kết nối EF
                {
                    // 1. Tìm user trong DB
                    var user = db.Users.FirstOrDefault(u => u.Id == userId);

                    // 2. Kiểm tra: Nếu user tồn tại VÀ chưa từng được đánh dấu (đang là false)
                    if (user != null && user.IsUsedAI == false)
                    {
                        user.IsUsedAI = true; // Bật cờ lên
                        db.SaveChanges();     // Lưu xuống DB

                        // (Tùy chọn) Console.WriteLine("Đã ghi nhận User này sử dụng AI.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu cần thiết, nhưng không nên hiện MessageBox làm phiền user ở bước ngầm này
                System.Diagnostics.Debug.WriteLine("Lỗi cập nhật trạng thái AI: " + ex.Message);
            }
        }
    }

}
