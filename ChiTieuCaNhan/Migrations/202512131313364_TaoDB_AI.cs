namespace ChiTieuCaNhan.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TaoDB_AI : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CHIPHI", "DanhMucAI", c => c.String(maxLength: 100));
            AddColumn("dbo.THUNHAP", "DanhMucAI", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            DropColumn("dbo.THUNHAP", "DanhMucAI");
            DropColumn("dbo.CHIPHI", "DanhMucAI");
        }
    }
}
