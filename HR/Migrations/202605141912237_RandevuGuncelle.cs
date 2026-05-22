namespace HR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RandevuGuncelle : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Randevus", "IptalNedeni", c => c.String());
            AddColumn("dbo.Randevus", "Notlar", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Randevus", "Notlar");
            DropColumn("dbo.Randevus", "IptalNedeni");
        }
    }
}
