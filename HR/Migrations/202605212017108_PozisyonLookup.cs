namespace HR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PozisyonLookup : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Pozisyons",
                c => new
                    {
                        PozisyonId = c.Int(nullable: false, identity: true),
                        Ad = c.String(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.PozisyonId);
            
            AddColumn("dbo.Doktors", "PozisyonId", c => c.Int());
            CreateIndex("dbo.Doktors", "PozisyonId");
            AddForeignKey("dbo.Doktors", "PozisyonId", "dbo.Pozisyons", "PozisyonId");
            DropColumn("dbo.Doktors", "Pozisyon");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Doktors", "Pozisyon", c => c.String());
            DropForeignKey("dbo.Doktors", "PozisyonId", "dbo.Pozisyons");
            DropIndex("dbo.Doktors", new[] { "PozisyonId" });
            DropColumn("dbo.Doktors", "PozisyonId");
            DropTable("dbo.Pozisyons");
        }
    }
}
