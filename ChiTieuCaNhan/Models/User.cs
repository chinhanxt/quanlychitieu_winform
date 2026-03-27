using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChiTieuCaNhan.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }
        public DateTime DateCreate { get; set; } = DateTime.Now;
        public string Role { get; set; } = "User";

        // --- THÊM DÒNG NÀY ---
        public bool IsLocked { get; set; } = false; // Mặc định là false (không khóa)

        public bool IsUsedAI { get; set; } = false;

        public string Email { get; set; }


        // Danh sách liên kết (Để EF hiểu quan hệ 1-nhiều)
        public virtual ICollection<DanhMuc> DanhMucs { get; set; }
        public virtual ICollection<ChiPhi> ChiPhis { get; set; }
        public virtual ICollection<ThuNhap> ThuNhaps { get; set; }
    }
}
