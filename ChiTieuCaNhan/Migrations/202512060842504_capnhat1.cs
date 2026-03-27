namespace ChiTieuCaNhan.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class capnhat1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CHIPHI", "DateInsert", c => c.DateTime(nullable: false));
            AddColumn("dbo.THUNHAP", "DateInsert", c => c.DateTime(nullable: false));
            AlterColumn("dbo.CHIPHI", "SoTien", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.THUNHAP", "SoTien", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.THUNHAP", "SoTien", c => c.Double(nullable: false));
            AlterColumn("dbo.CHIPHI", "SoTien", c => c.Double(nullable: false));
            DropColumn("dbo.THUNHAP", "DateInsert");
            DropColumn("dbo.CHIPHI", "DateInsert");
        }
    }
}
