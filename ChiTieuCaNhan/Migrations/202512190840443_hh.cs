namespace ChiTieuCaNhan.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hh : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Users", "Role");
            DropColumn("dbo.Users", "IsLocked");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Users", "IsLocked", c => c.Boolean(nullable: false));
            AddColumn("dbo.Users", "Role", c => c.String());
        }
    }
}
