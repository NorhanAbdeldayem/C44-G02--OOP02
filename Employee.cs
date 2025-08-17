using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C44_G02__OOP02
{
    internal class Employee
    {
       // ID, Name, security level, salary, hire date and Gender
        public int id { get; set; }
        public string name { get; set; }
        public decimal salary { get; set; }
        public DateTime hireDate { get; set; }
        public Gender Gender { get; set; }
        public SecurityPrivilege securityLevel { get; set; }



        public override string ToString()
        {
            return $"Salary of {name} ={salary:c}";
        }

    }
}
