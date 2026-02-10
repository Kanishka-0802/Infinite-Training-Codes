using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ER_Assignment
{
    
        public class Employee
        {
            [Key]
           public string EmpId { get; set; }
            public string EmpName { get; set; }
            public string DeptName { get; set; }
             public int Salary { get; set; }
             public int YearOfJoining { get; set; }
        
   
}
}
