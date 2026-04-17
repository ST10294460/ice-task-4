using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeSystem
{
    // ================= Employee Details =================
    class edetails
    {
        public string Name { get; set; }
        public List<int> HoursWorked { get; set; }

        public edetails(string name)
        {
            Name = name;
            HoursWorked = new List<int>();
        }

        public void CaptureHours()
        {
            Console.WriteLine($"Enter hours worked for {Name} (5 days):");
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Day {i + 1}: ");
                HoursWorked.Add(int.Parse(Console.ReadLine()));
            }
        }

        public int GetTotalHours()
        {
            return HoursWorked.Sum(); // Lambda used here internally
        }
    }

    // ================= Pay =================
    class Pay
    {
        public double HourRate = 100; // Example rate

        public double CalculateSalary(int totalHours)
        {
            return totalHours * HourRate;
        }
    }

    // ================= Bonus =================
    class bonus
    {
        // Delegate
        public delegate double BonusCalc(double salary);

        public double CalculateBonus(int hours, double salary)
        {
            BonusCalc bonusCalc;

            if (hours > 50)
            {
                bonusCalc = s => s * 0.15; // Lambda
            }
            else if (hours > 45)
            {
                bonusCalc = s => s * 0.10; // Lambda
            }
            else
            {
                bonusCalc = s => 0;
            }

            return bonusCalc(salary);
        }
    }

    // ================= Printing =================
    class printing
    {
        public void PrintDetails(edetails emp, double salary, double bonusAmount)
        {
            Console.WriteLine("\n===== EMPLOYEE DETAILS =====");
            Console.WriteLine($"Name: {emp.Name}");
            Console.WriteLine($"Total Hours: {emp.GetTotalHours()}");
            Console.WriteLine($"Salary: R{salary}");

            if (bonusAmount > 0)
            {
                Console.WriteLine($"Bonus: R{bonusAmount}");
                Console.WriteLine($"Total Pay: R{salary + bonusAmount}");
            }
            else
            {
                Console.WriteLine("No Bonus Applied");
            }
        }
    }

    // ================= System Class (Main) =================
    class SystemClass
    {
        static void Main(string[] args)
        {
            List<edetails> employees = new List<edetails>();

            Console.Write("Enter number of employees: ");
            int n = int.Parse(Console.ReadLine());

            // Capture employees
            for (int i = 0; i < n; i++)
            {
                Console.Write($"\nEnter name of employee {i + 1}: ");
                string name = Console.ReadLine();

                edetails emp = new edetails(name);
                emp.CaptureHours();

                employees.Add(emp);
            }

            Pay pay = new Pay();
            bonus bonusObj = new bonus();
            printing printer = new printing();

            // Process each employee
            foreach (var emp in employees)
            {
                int totalHours = emp.GetTotalHours();
                double salary = pay.CalculateSalary(totalHours);
                double bonusAmount = bonusObj.CalculateBonus(totalHours, salary);

                printer.PrintDetails(emp, salary, bonusAmount);
            }
        }
    }
}