namespace ChiTieuCaNhan.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TaoDB_EF_ChiTieuCaNhan : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CHIPHI",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SoTien = c.Double(nullable: false),
                        MoTa = c.String(maxLength: 200),
                        DateChiPhi = c.DateTime(nullable: false),
                        DateInsert = c.DateTime(nullable: false),
                        UserId = c.Int(nullable: false),
                        DanhMucId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DANHMUC", t => t.DanhMucId, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.DanhMucId);
            
            CreateTable(
                "dbo.DANHMUC",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenDanhMuc = c.String(nullable: false, maxLength: 100),
                        Loai = c.String(maxLength: 50),
                        TrangThai = c.Boolean(nullable: false),
                        DateInsert = c.DateTime(nullable: false),
                        UserId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.THUNHAP",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SoTien = c.Double(nullable: false),
                        MoTa = c.String(maxLength: 200),
                        DateThuNhap = c.DateTime(nullable: false),
                        DateInsert = c.DateTime(nullable: false),
                        UserId = c.Int(nullable: false),
                        DanhMucId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DANHMUC", t => t.DanhMucId, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.DanhMucId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Username = c.String(nullable: false, maxLength: 50),
                        Password = c.String(nullable: false, maxLength: 100),
                        DateCreate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CHIPHI", "UserId", "dbo.Users");
            DropForeignKey("dbo.DANHMUC", "UserId", "dbo.Users");
            DropForeignKey("dbo.THUNHAP", "UserId", "dbo.Users");
            DropForeignKey("dbo.THUNHAP", "DanhMucId", "dbo.DANHMUC");
            DropForeignKey("dbo.CHIPHI", "DanhMucId", "dbo.DANHMUC");
            DropIndex("dbo.THUNHAP", new[] { "DanhMucId" });
            DropIndex("dbo.THUNHAP", new[] { "UserId" });
            DropIndex("dbo.DANHMUC", new[] { "UserId" });
            DropIndex("dbo.CHIPHI", new[] { "DanhMucId" });
            DropIndex("dbo.CHIPHI", new[] { "UserId" });
            DropTable("dbo.Users");
            DropTable("dbo.THUNHAP");
            DropTable("dbo.DANHMUC");
            DropTable("dbo.CHIPHI");
        }
    }
}
