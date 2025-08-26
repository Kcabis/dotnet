using System;
using System.Linq;
using System.Collections.Generic;

namespace ConsoleApp1.Lab
{
    public class EmployeeModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }

        public EmployeeModel(int id, string name, double salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }
    }
    public class AddressModel
    {
        public int Id { get; set; }
        public string City { get; set; }
        public int EmployeeId { get; set; }
        public string StreetName { get; set; }

        public AddressModel(int id, string city, int employeeId, string streetName)
        {
            Id = id;
            City = city;
            EmployeeId = employeeId;
            StreetName = streetName;
        }
    }

    public class Linq
    {
        public static void LinqJoin()
        {
            List<EmployeeModel> employees = new List<EmployeeModel>
            {
                new EmployeeModel(1, "Abiskar", 39000),
                new EmployeeModel(2, "Amrita", 42000),
                new EmployeeModel(3, "Shakar", 28020),
                new EmployeeModel(4, "Nitish", 21000),
                new EmployeeModel(5, "Manisha", 29000)
            };

            // List of addresses
            List<AddressModel> employeeAddress = new List<AddressModel>
            {
                new AddressModel(101, "Dolakha", 1, "Jiri"),
                new AddressModel(102, "Kapilvastu", 2, "Bhanjyang"),
                new AddressModel(103, "Bharatpur", 3, "Narayantar"),
                new AddressModel(104, "Lalitpur", 4, "Gwarko"),
                new AddressModel(105, "Sunsari", 5, "Birtamod")
            };

            // LINQ join query
            var result = from emp in employees
                         join add in employeeAddress on emp.Id equals add.EmployeeId
                         where emp.Salary > 30000
                         select new { emp.Name, emp.Salary, add.City, add.StreetName };

            // Display results
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Name} earns {item.Salary} and lives in {item.StreetName}, {item.City}.");
            }
        }
    }

   
}
