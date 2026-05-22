namespace HR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IliskiDuzelt : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Randevus", new[] { "Kullanici_Id" });
            DropColumn("dbo.Randevus", "UserId");
            RenameColumn(table: "dbo.Randevus", name: "Kullanici_Id", newName: "UserId");
            AlterColumn("dbo.Randevus", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.Randevus", "UserId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Randevus", new[] { "UserId" });
            AlterColumn("dbo.Randevus", "UserId", c => c.String());
            RenameColumn(table: "dbo.Randevus", name: "UserId", newName: "Kullanici_Id");
            AddColumn("dbo.Randevus", "UserId", c => c.String());
            CreateIndex("dbo.Randevus", "Kullanici_Id");
        }
    }
}
