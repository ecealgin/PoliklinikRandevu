namespace HR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KullaniciNavigation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Randevus", "Kullanici_Id", c => c.String(maxLength: 128));
            CreateIndex("dbo.Randevus", "Kullanici_Id");
            AddForeignKey("dbo.Randevus", "Kullanici_Id", "dbo.AspNetUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Randevus", "Kullanici_Id", "dbo.AspNetUsers");
            DropIndex("dbo.Randevus", new[] { "Kullanici_Id" });
            DropColumn("dbo.Randevus", "Kullanici_Id");
        }
    }
}
