using System;
using libCompEmp;
using Xunit;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp.Tests.Tests
{
    public class CompanyTests
    {
        [Fact]
        public void AddCompany_WithoutFactory_ReturnsNull()
        {
            var repo = new Repository(new ApplicationContext());
            Assert.Null(repo.AddCompany("Test"));
        }

        [Fact]
        public void AddCompany_WithFactory_AddsToContext()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));

            var company = repo.AddCompany("Test");
            Assert.NotNull(company);
            Assert.Equal(1, company.Id);
            Assert.Contains(company, ctx.Companies);
        }

        [Fact]
        public void AddCompanies_List_AddsAllAndGeneratesIds()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));

            var list = new List<Company> { new("A", 1), new("B", 2), new("C", 3) };
            int count = repo.AddCompanies(list);

            Assert.Equal(3, count);
            Assert.Equal(3, ctx.Companies.Count);
            Assert.Equal(1, ctx.Companies[0].Id);
            Assert.Equal(2, ctx.Companies[1].Id);
            Assert.Equal(3, ctx.Companies[2].Id);
        }

        [Fact]
        public void GetCompanies_ReturnsAll()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            repo.AddCompany("A");
            repo.AddCompany("B");

            var result = repo.GetCompanies();
            Assert.NotNull(result);
            Assert.Equal(2, System.Linq.Enumerable.Count(result));
        }

        [Fact]
        public void GetCompany_ById_ReturnsSame()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("A")!;

            var found = repo.GetCompany(comp.Id);
            Assert.Equal(comp, found);
        }

        [Fact]
        public void GetCompany_InvalidId_ReturnsNull()
        {
            var repo = new Repository(new ApplicationContext());
            Assert.Null(repo.GetCompany(0));
            Assert.Null(repo.GetCompany(-1));
        }

        [Fact]
        public void UpdateCompany_ChangesNameAndKeepsId()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("Old Name")!;

            var updatedComp = new Company("New Name", comp.Id);
            var result = repo.UpdateCompany(updatedComp);

            Assert.NotNull(result);
            Assert.Equal("New Name", result.Name);
            Assert.Equal(comp.Id, result.Id);
        }

        [Fact]
        public void RemoveCompany_RemovesAndDetachesEmployees()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));
            var comp = repo.AddCompany("To Delete")!;
            var emp = repo.AddEmployee("John", comp)!;

            repo.RemoveCompany(comp);

            Assert.Empty(ctx.Companies);
            Assert.Null(repo.GetCompany(comp.Id));
            Assert.Null(repo.GetEmployee(emp.Id, comp.Id));
            Assert.Null(emp.Company);
        }
    }
}