using One_Many.Models;
using System;
using System.Data.Entity;

namespace One_Many
{
    public class AppDbContext:DbContext
    {
        public AppDbContext() : base("MyConnection") { }
        public DbSet<Department> departments { get; set; }
        public DbSet<Employee> employees { get; set; }
    }
}
