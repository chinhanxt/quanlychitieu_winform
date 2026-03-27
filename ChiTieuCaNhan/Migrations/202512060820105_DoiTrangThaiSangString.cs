namespace ChiTieuCaNhan.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DoiTrangThaiSangString : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DANHMUC", "TrangThai", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DANHMUC", "TrangThai", c => c.Boolean(nullable: false));
        }
    }
}
