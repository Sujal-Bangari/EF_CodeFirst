namespace One_Many.Migrations
{
    using One_Many.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<One_Many.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(One_Many.AppDbContext context)
        {
            //Insert only if no data exists
            if (!context.departments.Any())
            {
                var d = new Department
                {
                    DepartmentName = "IT",
                    Employees = new[]
                    {
                        new Employee {EmployeeName="Amit"},
                        new Employee{EmployeeName="Sumit"},
                        new Employee{EmployeeName="rani"}
                    }
                };
                context.departments.Add(d);
                context.SaveChanges();
            }
        }
    }
}
