using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace One_Many
{
    internal class MyApp
    {
        static void Main(string[] args)
        {
            using(var db=new AppDbContext())
            {
                var dept = db.departments.Include("Employees").ToList();
                
                foreach (var i in dept)
                {
                    Console.WriteLine("Department: "+i.DepartmentName);
                    Console.WriteLine("Employees:");
                    foreach (var j in i.Employees)
                    {
                        Console.WriteLine(j.EmployeeName);
                    }
                }
            }
        }
    }
}
