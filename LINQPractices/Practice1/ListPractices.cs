using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQPractices.Practice1
{
    internal class ListPractices
    {
        internal class Employee{
            public int Id { get; set; }
            public string Name { get; set; }
            public int Salary { get; set; }
            public string City { get; set; }
        }
        
        public static void practiceWithList()
        {
            List<int> nums = new List<int>();
            nums.Add(1);
            nums.Add(2);
            nums.Add(3);
            nums.Add(4);
            nums.Add(5);
            nums.Add(600);
            nums.Add(7);
            var oddList=nums.Where(x=>x%2==1).ToList();

            int Count=nums.Where(x=>x%2==0).Count();
            foreach (int x in oddList)
            Console.WriteLine(x);
            Console.WriteLine($"The Elements in list is {Count}");

            var item=nums.First(x=>x>10);   
            Console.WriteLine(item);

            List<Employee> employees = new List<Employee> { new Employee { Id = 1, Name = "A", Salary = 5000, City = "Chennai" } ,
                                                          new Employee{Id=2,Name="B",Salary=8000,City="Chennai"},
                                                            new Employee{Id=3,Name="C",Salary=6000,City="Bangalore"}
            };

            var EmployeeNames=employees.Select(e=>e.Name).ToList();  
            foreach (string name in EmployeeNames)
            Console.WriteLine(name);

            var ChennaiEmployee = employees.Where(e => e.City == "Chennai").ToList();

            Console.WriteLine(employees.First(e=>e.City=="Chennai").Name);
            foreach(Employee e in ChennaiEmployee)
            Console.WriteLine(e.Name);
            Console.WriteLine(nums.Where(X => X % 2 == 0).Sum());
            var groupedEmployees = employees.GroupBy(e => e.City);
            foreach (var group in groupedEmployees)
            {
                Console.WriteLine($"Department: {group.Key}");
                foreach (var emp in group) 
                {
                    Console.WriteLine($" - {emp.Name}");
                }
            }
            List<int> sortedList=nums.OrderByDescending(x=>x).ToList();

            foreach(int  x in sortedList) Console.Write(x+" ");
        }
    }
}
