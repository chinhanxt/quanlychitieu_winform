using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using ChiTieuCaNhan.Models;

namespace ChiTieuCaNhan.Data
{
   

    public class MyDbContext : DbContext
    {
        // Lưu ý: "DBTEST" phải trùng tên trong App.config
        public MyDbContext() : base("name=DB_ChiTieuCaNhan")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<ChiPhi> ChiPhis { get; set; }
        public DbSet<ThuNhap> ThuNhaps { get; set; }

        // CẤU HÌNH ĐẶC BIỆT ĐỂ CHỐNG LỖI XOÁ VÒNG LẶP
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Khi xóa User -> Không tự động xóa ChiPhi (Tránh xung đột với DanhMuc)
            modelBuilder.Entity<ChiPhi>()
                .HasRequired(c => c.User)
                .WithMany(u => u.ChiPhis)
                .HasForeignKey(c => c.UserId)
                .WillCascadeOnDelete(false);

            // 2. Khi xóa User -> Không tự động xóa ThuNhap
            modelBuilder.Entity<ThuNhap>()
                .HasRequired(t => t.User)
                .WithMany(u => u.ThuNhaps)
                .HasForeignKey(t => t.UserId)
                .WillCascadeOnDelete(false);

         
        }
    }
}
