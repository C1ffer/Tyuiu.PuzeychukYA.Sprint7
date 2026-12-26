using System;
using System.IO;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Models;
using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Services;


namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11.Test
{
    // Класс содержит тесты для проверки работы DataService
    [TestClass]
    public class DataServiceTest_PYA
    {
        private string _filePath_PYA = "";

        private DataService_PYA _dataService_PYA = null!;

        // Метод выполняется перед каждым тестом
        [TestInitialize]
        public void SetUp_PYA()
        {
            _filePath_PYA = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".csv");

            _dataService_PYA = new DataService_PYA(_filePath_PYA);
        }

        // Метод выполняется после каждого теста
        [TestCleanup]
        public void CleanUp_PYA()
        {
            if (File.Exists(_filePath_PYA))
                File.Delete(_filePath_PYA);
        }

        // Метод создаёт тестового сотрудника
        private Employee_PYA CreateEmployee(string lastName, string firstName, string department, decimal salary)
        {
            return new Employee_PYA
            {
                LastName = lastName,
                FirstName = firstName,
                MiddleName = "Иванович",

                Address = "г. Тюмень",
                Phone = "+79000000001",

                BirthDate = new DateTime(1995, 5, 15),

                Position = "Специалист",
                Department = department,

                HireDate = new DateTime(2020, 1, 10),

                Education = "Высшее",

                Salary = salary
            };
        }

        // Тест проверяет добавление сотрудника
        [TestMethod]
        public void AddEmployeeTest_PYA()
        {
            _dataService_PYA.Add(CreateEmployee("Иванов", "Иван", "IT", 65000));

            var employees = _dataService_PYA.GetAll();

            Assert.AreEqual(1, employees.Count);
            Assert.AreEqual("Иванов", employees[0].LastName);
        }

        // Тест проверяет редактирование сотрудника
        [TestMethod]
        public void UpdateEmployeeTest_PYA()
        {
            _dataService_PYA.Add(CreateEmployee("Иванов", "Иван", "IT", 65000));

            Employee_PYA employee = _dataService_PYA.GetAll()[0];
            employee.LastName = "Петров";

            bool updated = _dataService_PYA.Update(employee);

            Assert.IsTrue(updated);
            Assert.AreEqual("Петров", _dataService_PYA.GetAll()[0].LastName);
        }

        // Тест проверяет удаление сотрудника
        [TestMethod]
        public void DeleteEmployeeTest_PYA()
        {
            _dataService_PYA.Add(CreateEmployee("Иванов", "Иван", "IT", 65000));

            int id = _dataService_PYA.GetAll()[0].Id;

            bool deleted = _dataService_PYA.Delete(id);

            Assert.IsTrue(deleted);
            Assert.AreEqual(0, _dataService_PYA.GetAll().Count);
        }

        // Тест проверяет поиск сотрудников
        [TestMethod]
        public void SearchEmployeeTest_PYA()
        {
            _dataService_PYA.Add(CreateEmployee("Иванов", "Иван", "IT", 65000));
            _dataService_PYA.Add(CreateEmployee("Петров", "Пётр", "Продажи", 75000));

            var result = _dataService_PYA.Search("Петров");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Петров", result[0].LastName);
        }

        // Тест проверяет фильтрацию по подразделению
        [TestMethod]
        public void FilterDepartmentTest_PYA()
        {
            _dataService_PYA.Add(CreateEmployee("Иванов", "Иван", "IT", 65000));
            _dataService_PYA.Add(CreateEmployee("Петров", "Пётр", "Продажи", 75000));

            var result = _dataService_PYA.Filter("IT");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("IT", result[0].Department);
        }

        // Тест проверяет сортировку сотрудников по окладу
        [TestMethod]
        public void SortEmployeesTest_PYA()
        {
            _dataService_PYA.Add(CreateEmployee("Иванов", "Иван", "IT", 50000));
            _dataService_PYA.Add(CreateEmployee("Петров", "Пётр", "Продажи", 75000));

            var result = _dataService_PYA.Sort("Оклад", false);

            Assert.AreEqual(75000m, result[0].Salary);
            Assert.AreEqual(50000m, result[1].Salary);
        }

        // Тест проверяет сохранение и повторную загрузку CSV
        [TestMethod]
        public void SaveLoadCsvTest_PYA()
        {
            _dataService_PYA.Add(CreateEmployee("Иванов", "Иван", "IT", 65000));

            DataService_PYA loadedService = new DataService_PYA(_filePath_PYA);

            Assert.AreEqual(1, loadedService.GetAll().Count);
            Assert.AreEqual("Иванов", loadedService.GetAll()[0].LastName);
        }
    }
}