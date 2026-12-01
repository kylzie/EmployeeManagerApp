using System;
using EmployeeManagerApp.Models;
using NUnit.Framework;

namespace EmployeeManagerApp.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercent()
        {
            var employee = new Employee { Salary = 60000m };

            decimal bonus = employee.CalculateAnnualBonus();

          
            Assert.That(bonus, Is.EqualTo(6000m));
        }

        [Test]
        public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
        {
        
            var employee = new Employee { Salary = -5000m };

            
            Assert.Throws<ArgumentException>(() => employee.CalculateAnnualBonus());
        }
    }
}