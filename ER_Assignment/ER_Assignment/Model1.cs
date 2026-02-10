using System;
using System.Data.Entity;
using System.Linq;

namespace ER_Assignment
{
    public class Model1 : DbContext
    {
        public virtual DbSet<Employee> Employees { get; set; }
    }
}