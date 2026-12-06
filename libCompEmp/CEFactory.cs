using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class CEFactory : IDisposable
    {
        private readonly Repository _repo;
        private bool _disposed;

        public CEFactory(Repository repository)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public Company CreateCompany(string companyName)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
            int newId = _repo.Context.Companies.Any() ? _repo.Context.Companies.Max(c => c.Id) + 1 : 1;
            var company = new Company(companyName, newId);
            _repo.Context.Companies.Add(company);
            return company;
        }

        public Employee? CreateEmployee(string employeeName, int companyId)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
            var company = _repo.GetCompany(companyId);
            return company == null ? null : CreateEmployee(employeeName, company);
        }

        public Employee? CreateEmployee(string employeeName, Company company)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
            if (company == null) return null;

            if (!_repo.Context.Companies.Contains(company))
            {
                var existing = _repo.GetCompany(company.Id);
                if (existing == null) _repo.Context.Companies.Add(company);
                else company = existing;
            }

            int newId = company.Employees.Any() ? company.Employees.Max(e => e.Id) + 1 : 1;
            var employee = new Employee(employeeName, newId, company);
            company.Employees.Add(employee);
            return employee;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}