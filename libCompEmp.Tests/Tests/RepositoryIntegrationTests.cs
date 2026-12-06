using System;
using libCompEmp;
using Xunit;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp.Tests.Tests
{
    public class RepositoryIntegrationTests
    {
        [Fact]
        public void IntegrationScenario_FullFlow_WorksCorrectly()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));

            var comp1 = repo.AddCompany("Company 1")!;
            var comp2 = repo.AddCompany("Company 2")!;

            var emp1 = repo.AddEmployee("Emp 1", comp1)!;
            var emp2 = repo.AddEmployee("Emp 2", comp1)!;
            var emp3 = repo.AddEmployee("Emp 3", comp2)!;

            Assert.Equal(2, ctx.Companies.Count);
            Assert.Contains(comp1, ctx.Companies);
            Assert.Contains(comp2, ctx.Companies);
            Assert.Equal(comp1, repo.GetCompany(comp1.Id));
            Assert.Equal(emp1, repo.GetEmployee(emp1.Id, comp1.Id));
            Assert.Equal(2, repo.GetEmployees(comp1).Count());
        }

        [Fact]
        public void IntegrationScenario_RemoveCompany_RemovesEmployees()
        {
            var ctx = new ApplicationContext();
            var repo = new Repository(ctx);
            repo.FactoryRegistration(new CEFactory(repo));

            var comp = repo.AddCompany("CascadeCompany")!;
            var emp1 = repo.AddEmployee("Employee 1", comp)!;
            var emp2 = repo.AddEmployee("Employee 2", comp)!;

            repo.RemoveCompany(comp);

            Assert.Null(repo.GetCompany(comp.Id));
            Assert.Null(repo.GetEmployee(emp1.Id, comp.Id));
            Assert.Null(emp1.Company);
            Assert.Null(emp2.Company);
        }
    }
}