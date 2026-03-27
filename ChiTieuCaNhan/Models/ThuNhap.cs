using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChiTieuCaNhan.Models
{
    [Table("THUNHAP")]
    public class ThuNhap
    {
        [Key]
        public int Id { get; set; }

        
        public decimal SoTien { get; set; }

        [StringLength(100)]
        public string DanhMucAI { get; set; }

        public string MoTa { get; set; }
        public DateTime DateThuNhap { get; set; }
        public DateTime DateInsert { get; set; } = DateTime.Now;

        // --- Liên kết 1: User ---
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // --- Liên kết 2: DanhMuc ---
        public int DanhMucId { get; set; }
        [ForeignKey("DanhMucId")]
        public virtual DanhMuc DanhMuc { get; set; }
    }
}
