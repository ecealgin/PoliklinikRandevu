namespace HR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class DuzeltMe : DbMigration
    {
        public override void Up()
        {
            DropTable("dbo.Uzmanliks");
        }

        public override void Down()
        {
            CreateTable(
                "dbo.Uzmanliks",
                c => new
                {
                    UzmanlikId = c.Int(nullable: false, identity: true),
                    Ad = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.UzmanlikId);
        }
    }
}