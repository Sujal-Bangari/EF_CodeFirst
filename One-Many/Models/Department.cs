using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace One_Many.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        [Required]
        public string DepartmentName { get; set; }
        //One department many employees
        public virtual ICollection<Employee> Employees { get; set; }
    }
}
