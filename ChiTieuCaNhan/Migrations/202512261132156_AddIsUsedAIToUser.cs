namespace ChiTieuCaNhan.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIsUsedAIToUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Users", "IsUsedAI", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Users", "IsUsedAI");
        }
    }
}
