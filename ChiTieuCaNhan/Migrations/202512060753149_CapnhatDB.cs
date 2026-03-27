namespace ChiTieuCaNhan.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CapnhatDB : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DANHMUC", "UserId", "dbo.Users");
            AlterColumn("dbo.CHIPHI", "MoTa", c => c.String());
            AlterColumn("dbo.DANHMUC", "TenDanhMuc", c => c.String());
            AlterColumn("dbo.DANHMUC", "Loai", c => c.String());
            AlterColumn("dbo.THUNHAP", "MoTa", c => c.String());
            AlterColumn("dbo.Users", "Username", c => c.String());
            AlterColumn("dbo.Users", "Password", c => c.String());
            AddForeignKey("dbo.DANHMUC", "UserId", "dbo.Users", "Id", cascadeDelete: true);
            DropColumn("dbo.CHIPHI", "DateInsert");
            DropColumn("dbo.DANHMUC", "DateInsert");
            DropColumn("dbo.THUNHAP", "DateInsert");
        }
        
        public override void Down()
        {
            AddColumn("dbo.THUNHAP", "DateInsert", c => c.DateTime(nullable: false));
            AddColumn("dbo.DANHMUC", "DateInsert", c => c.DateTime(nullable: false));
            AddColumn("dbo.CHIPHI", "DateInsert", c => c.DateTime(nullable: false));
            DropForeignKey("dbo.DANHMUC", "UserId", "dbo.Users");
            AlterColumn("dbo.Users", "Password", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Users", "Username", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.THUNHAP", "MoTa", c => c.String(maxLength: 200));
            AlterColumn("dbo.DANHMUC", "Loai", c => c.String(maxLength: 50));
            AlterColumn("dbo.DANHMUC", "TenDanhMuc", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.CHIPHI", "MoTa", c => c.String(maxLength: 200));
            AddForeignKey("dbo.DANHMUC", "UserId", "dbo.Users", "Id");
        }
    }
}
