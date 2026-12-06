using System;
using libCompEmp;
using Xunit;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp.Tests.Tests
{
    public class EmployeeTests
    {
        [Fact]
        public void AddEmployee_WithoutFactory_ReturnsNull()
        {
            var repo = new Repository(new ApplicationContext());
            var comp = new Company("Test", 1);
            Assert.Null(repo.AddEmployee("John", comp));
        }

        [Fact]
        public void AddEmployee_ByObject_AddsToCompany()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("IT")!;

            var emp = repo.AddEmployee("Ivan", comp);
            Assert.NotNull(emp);
            Assert.Equal(comp.Id, emp.CompanyId);
            Assert.Equal(comp, emp.Company);
            Assert.Contains(emp, comp.Employees);
        }

        [Fact]
        public void AddEmployee_ById_AddsToCompany()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("IT")!;

            var emp = repo.AddEmployee("Petrov", comp.Id);
            Assert.NotNull(emp);
            Assert.Equal(comp, emp.Company);
        }

        [Fact]
        public void AddEmployees_List_AddsAll()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("IT")!;

            var list = new List<Employee> { new("A", 0, comp.Id), new("B", 0, comp.Id) };
            int count = repo.AddEmployees(list, comp);

            Assert.Equal(2, count);
            Assert.Equal(1, comp.Employees[0].Id);
            Assert.Equal(2, comp.Employees[1].Id);
        }

        [Fact]
        public void GetEmployees_ReturnsAll()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("IT")!;
            repo.AddEmployee("A", comp);
            repo.AddEmployee("B", comp);

            var result = repo.GetEmployees(comp);
            Assert.Equal(2, System.Linq.Enumerable.Count(result));
        }

        [Fact]
        public void GetEmployee_ById_ReturnsFound()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("IT")!;
            var emp = repo.AddEmployee("A", comp)!;

            var found = repo.GetEmployee(emp.Id, comp.Id);
            Assert.NotNull(found);
        }

        [Fact]
        public void GetEmployee_InvalidId_ReturnsNull()
        {
            var repo = new Repository(new ApplicationContext());
            Assert.Null(repo.GetEmployee(0, 1));
            Assert.Null(repo.GetEmployee(1, 0));
            Assert.Null(repo.GetEmployee(-1, -1));
        }

        [Fact]
        public void UpdateEmployee_ChangesNameAndKeepsId()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("IT")!;
            var emp = repo.AddEmployee("Old", comp)!;

            var updatedEmp = new Employee("New", emp.Id, comp);
            var result = repo.UpdateEmployee(updatedEmp, comp);

            Assert.NotNull(result);
            Assert.Equal("New", result.Name);
            Assert.Equal(emp.Id, result.Id);
        }

        [Fact]
        public void RemoveEmployee_RemovesFromCollection()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("IT")!;
            var emp = repo.AddEmployee("John", comp)!;

            repo.RemoveEmployee(emp, comp);
            Assert.Empty(comp.Employees);
        }
    }
}