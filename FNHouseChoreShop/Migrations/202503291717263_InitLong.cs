namespace FNHouseChoreShop.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitLong : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Orders", "total_amount", c => c.Long(nullable: false));
            AlterColumn("dbo.OrderDetails", "price", c => c.Long(nullable: false));
            AlterColumn("dbo.Products", "price", c => c.Long(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Products", "price", c => c.Int(nullable: false));
            AlterColumn("dbo.OrderDetails", "price", c => c.Int(nullable: false));
            AlterColumn("dbo.Orders", "total_amount", c => c.Int(nullable: false));
        }
    }
}
