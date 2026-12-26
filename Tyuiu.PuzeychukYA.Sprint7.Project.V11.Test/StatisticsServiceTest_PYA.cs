using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Models;
using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Services;


namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11.Test
{
    // Класс содержит тесты для проверки статистики сотрудников
    [TestClass]
    public class StatisticsServiceTest_PYA
    {
        private StatisticsService_PYA _statisticsService_PYA = new StatisticsService_PYA();

        // Метод создаёт тестового сотрудника
        private Employee_PYA CreateEmployee(string department, decimal salary)
        {
            return new Employee_PYA
            {
                Department = department,
                Salary = salary
            };
        }

        // Тест проверяет количество сотрудников
        [TestMethod]
        public void GetEmployeeCountTest_PYA()
        {
            List<Employee_PYA> employees = new List<Employee_PYA>
            {
                CreateEmployee("Бухгалтерия", 65000),
                CreateEmployee("Продажи", 75000),
                CreateEmployee("IT", 85000)
            };

            int result = _statisticsService_PYA.GetEmployeeCount(employees);

            Assert.AreEqual(3, result);
        }

        // Тест проверяет общую сумму окладов
        [TestMethod]
        public void GetTotalSalaryTest_PYA()
        {
            List<Employee_PYA> employees = new List<Employee_PYA>
            {
                CreateEmployee("Бухгалтерия", 65000),
                CreateEmployee("Продажи", 75000),
                CreateEmployee("IT", 85000)
            };

            decimal result = _statisticsService_PYA.GetTotalSalary(employees);

            Assert.AreEqual(225000m, result);
        }

        // Тест проверяет средний оклад
        [TestMethod]
        public void GetAverageSalaryTest_PYA()
        {
            List<Employee_PYA> employees = new List<Employee_PYA>
            {
                CreateEmployee("Бухгалтерия", 65000),
                CreateEmployee("Продажи", 75000),
                CreateEmployee("IT", 85000)
            };

            decimal result = _statisticsService_PYA.GetAverageSalary(employees);

            Assert.AreEqual(75000m, result);
        }

        // Тест проверяет минимальный оклад
        [TestMethod]
        public void GetMinSalaryTest_PYA()
        {
            List<Employee_PYA> employees = new List<Employee_PYA>
            {
                CreateEmployee("Бухгалтерия", 65000),
                CreateEmployee("Продажи", 75000),
                CreateEmployee("IT", 85000)
            };

            decimal result = _statisticsService_PYA.GetMinSalary(employees);

            Assert.AreEqual(65000m, result);
        }

        // Тест проверяет максимальный оклад
        [TestMethod]
        public void GetMaxSalaryTest_PYA()
        {
            List<Employee_PYA> employees = new List<Employee_PYA>
            {
                CreateEmployee("Бухгалтерия", 65000),
                CreateEmployee("Продажи", 75000),
                CreateEmployee("IT", 85000)
            };

            decimal result = _statisticsService_PYA.GetMaxSalary(employees);

            Assert.AreEqual(85000m, result);
        }

        // Тест проверяет фонд оплаты труда по подразделениям
        [TestMethod]
        public void GetSalaryByDepartmentTest_PYA()
        {
            List<Employee_PYA> employees = new List<Employee_PYA>
            {
                CreateEmployee("Бухгалтерия", 50000),
                CreateEmployee("Бухгалтерия", 60000),
                CreateEmployee("Продажи", 75000),
                CreateEmployee("IT", 85000)
            };

            Dictionary<string, decimal> result = _statisticsService_PYA.GetSalaryByDepartment(employees);

            Assert.AreEqual(3, result.Count);
            Assert.AreEqual(110000m, result["Бухгалтерия"]);
            Assert.AreEqual(75000m, result["Продажи"]);
            Assert.AreEqual(85000m, result["IT"]);
        }

        // Тест проверяет расчёты при отсутствии сотрудников
        [TestMethod]
        public void EmptyEmployeeListTest_PYA()
        {
            List<Employee_PYA> employees = new List<Employee_PYA>();

            Assert.AreEqual(0, _statisticsService_PYA.GetEmployeeCount(employees));
            Assert.AreEqual(0m, _statisticsService_PYA.GetTotalSalary(employees));
            Assert.AreEqual(0m, _statisticsService_PYA.GetAverageSalary(employees));
            Assert.AreEqual(0m, _statisticsService_PYA.GetMinSalary(employees));
            Assert.AreEqual(0m, _statisticsService_PYA.GetMaxSalary(employees));
        }
    }
}