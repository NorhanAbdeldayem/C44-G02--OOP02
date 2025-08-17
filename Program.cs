using System.Reflection.Emit;

namespace C44_G02__OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] EmpArr =
            {
                new Employee()
                {id=1, name="amr", 
                hireDate= new DateTime(1999, 5, 1),
                Gender= Gender.Male, salary=40_000 ,
                securityLevel= SecurityPrivilege.DBA},

                new Employee()
                {id=2, name="Osama",
                hireDate= new DateTime(2001, 9, 4),
                Gender= Gender.Male, salary=30_000 ,
                securityLevel= SecurityPrivilege.guest},

                new Employee()
                {id=3, name="Ali",
                hireDate= new DateTime(2005, 5, 20),
                Gender= Gender.Male, salary=10_000 ,
                securityLevel= SecurityPrivilege.secretary},
            };

            foreach (var emp in EmpArr)
            {
                Console.WriteLine(emp);
            }
        }
    }
}
