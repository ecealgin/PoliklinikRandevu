namespace HR.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PozisyonEkle : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Doktors", "Pozisyon", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Doktors", "Pozisyon");
        }
    }
}
