using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class Company
    {
        public int Id { get; private set; }
        public string Name { get; set; }
        public List<Employee> Employees { get; set; }

        public Company(string name, int id)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя компании не может быть пустым.", nameof(name));

            Name = name.Trim();
            Id = id;
            Employees = new List<Employee>();
        }
    }
}