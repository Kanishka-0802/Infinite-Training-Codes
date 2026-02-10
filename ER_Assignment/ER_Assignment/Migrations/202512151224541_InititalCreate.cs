namespace ER_Assignment.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InititalCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Employees",
                c => new
                    {
                        EmpId = c.String(nullable: false, maxLength: 128),
                        EmpName = c.String(),
                        DeptName = c.String(),
                        Salary = c.Int(nullable: false),
                        YearOfJoining = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.EmpId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Employees");
        }
    }
}
