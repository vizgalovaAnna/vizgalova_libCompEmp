using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class Repository : IRepository
    {
        private CEFactory? _factory;
        public ApplicationContext Context { get; }

        public Repository(ApplicationContext context)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void FactoryRegistration(CEFactory factory) => _factory = factory;

        public Company? AddCompany(string companyName) => _factory?.CreateCompany(companyName);

        public int AddCompanies(List<Company> companiesList)
        {
            if (companiesList == null) throw new ArgumentNullException(nameof(companiesList));
            Context.Companies.Clear();
            if (companiesList.Count == 0) return 0;

            foreach (var comp in companiesList)
            {
                _factory?.CreateCompany(comp.Name);
            }
            return Context.Companies.Count;
        }

        public Company? UpdateCompany(Company company)
        {
            if (company == null) throw new ArgumentNullException(nameof(company));
            var existing = GetCompany(company.Id);
            if (existing != null) existing.Name = company.Name;
            return existing;
        }

        public void RemoveCompany(Company company)
        {
            if (company == null) return;
            foreach (var employee in company.Employees) employee.Company = null;
            company.Employees.Clear();
            Context.Companies.Remove(company);
        }

        public IEnumerable<Company> GetCompanies() => Context.Companies;

        public Company? GetCompany(int id) => id <= 0 ? null : Context.Companies.FirstOrDefault(c => c.Id == id);

        public Employee? AddEmployee(string employeeName, Company company) => _factory?.CreateEmployee(employeeName, company);

        public Employee? AddEmployee(string employeeName, int companyId) => _factory?.CreateEmployee(employeeName, companyId);

        public int AddEmployees(List<Employee> emplist, Company company)
        {
            if (company == null) throw new ArgumentNullException(nameof(company));
            if (emplist == null) throw new ArgumentNullException(nameof(emplist));
            company.Employees.Clear();
            if (emplist.Count == 0) return 0;
            int count = 0;
            foreach (var emp in emplist) { _factory?.CreateEmployee(emp.Name, company); count++; }
            return count;
        }

        public Employee? UpdateEmployee(Employee employee, Company company)
        {
            if (employee == null) throw new ArgumentNullException(nameof(employee));
            if (company == null) throw new ArgumentNullException(nameof(company));
            var existing = GetEmployee(employee.Id, company.Id);
            if (existing != null) existing.Name = employee.Name;
            return existing;
        }

        public void RemoveEmployee(Employee employee, Company company)
        {
            if (employee == null || company == null) return;
            company.Employees.Remove(employee);
        }

        public IEnumerable<Employee> GetEmployees(Company company) => company == null ? Enumerable.Empty<Employee>() : company.Employees;

        public Employee? GetEmployee(int employeeId, int companyId)
        {
            if (employeeId <= 0 || companyId <= 0) return null;
            var company = GetCompany(companyId);
            if (company == null) return null;
            return company.Employees.FirstOrDefault(e => e.Id == employeeId);
        }
    }
}