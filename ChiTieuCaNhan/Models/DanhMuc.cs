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
    [Table("DANHMUC")]
    public class DanhMuc
    {
        [Key]
        public int Id { get; set; }

        public string TenDanhMuc { get; set; }
        public string Loai { get; set; } // "Thu" hoặc "Chi"
        public string TrangThai { get; set; }
        public DateTime DateInsert { get; set; } = DateTime.Now;

        // --- Liên kết User ---
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Danh sách liên kết
        public virtual ICollection<ChiPhi> ChiPhis { get; set; }
        public virtual ICollection<ThuNhap> ThuNhaps { get; set; }
    }
}
