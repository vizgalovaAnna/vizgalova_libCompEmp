using System;
using libCompEmp;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole
{
    public static class ViewUtils
    {
        public static void PrintHeader(string title)
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine($"  {title}");
            Console.WriteLine("========================================");
        }

        public static void PrintCompanyInfo(Company company)
        {
            Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
            foreach (var emp in company.Employees)
            {
                PrintEmployeeInfo(emp, company);
            }
        }

        public static void PrintEmployeeInfo(Employee employee, Company company)
        {
            Console.WriteLine($"    [Emp.ID: {employee.Id}] {employee.Name} -> Компания: [{company.Name}]");
        }

        public static void PrintSeparator()
        {
            Console.WriteLine("----------------------------------------");
        }

        public static void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }

        public static void PrintError(string message)
        {
            Console.WriteLine($"ОШИБКА: {message}");
        }
    }
}