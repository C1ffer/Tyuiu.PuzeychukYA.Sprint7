using System;
using System.Collections.Generic;

using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Models;
using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Repositories;


namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Services
{
    // Класс отвечает за обработку и управление данными сотрудников
    public class DataService_PYA
    {
        private List<Employee_PYA> _employees_PYA;
        private EmployeeCsvRepository_PYA _repository_PYA;

        // При создании объекта загружаем сотрудников из файла
        public DataService_PYA(string filePath)
        {
            _repository_PYA = new EmployeeCsvRepository_PYA(filePath);
            _employees_PYA = _repository_PYA.Load();
        }

        // Метод возвращает список всех сотрудников
        public List<Employee_PYA> GetAll()
        {
            // Создаём новый список, чтобы не изменять основной список напрямую
            List<Employee_PYA> employees = new List<Employee_PYA>();

            foreach (Employee_PYA employee in _employees_PYA)
            {
                employees.Add(CopyEmployee(employee));
            }

            return employees;
        }

        // Метод добавляет нового сотрудника
        public void Add(Employee_PYA employee)
        {
            int newId = 1;

            foreach (Employee_PYA item in _employees_PYA)
            {
                if (item.Id >= newId)
                    newId = item.Id + 1;
            }

            employee.Id = newId;
            _employees_PYA.Add(CopyEmployee(employee));

            Save();
        }

        // Метод изменяет данные существующего сотрудника
        public bool Update(Employee_PYA employee)
        {
            for (int i = 0; i < _employees_PYA.Count; i++)
            {
                if (_employees_PYA[i].Id == employee.Id)
                {
                    _employees_PYA[i] = CopyEmployee(employee);
                    Save();

                    return true;
                }
            }

            return false;
        }

        // Метод удаляет сотрудника по его идентификатору
        public bool Delete(int id)
        {
            for (int i = 0; i < _employees_PYA.Count; i++)
            {
                if (_employees_PYA[i].Id == id)
                {
                    _employees_PYA.RemoveAt(i);
                    Save();

                    return true;
                }
            }

            return false;
        }

        // Метод выполняет поиск сотрудников по ФИО, телефону, должности и подразделению
        public List<Employee_PYA> Search(string searchText)
        {
            List<Employee_PYA> result = GetAll();

            if (string.IsNullOrWhiteSpace(searchText))
                return result;

            searchText = searchText.Trim();
            result = new List<Employee_PYA>();

            foreach (Employee_PYA employee in _employees_PYA)
            {
                string fullName = employee.LastName + " " +
                                  employee.FirstName + " " +
                                  employee.MiddleName;

                if (fullName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    employee.Phone.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    employee.Position.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    employee.Department.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(CopyEmployee(employee));
                }
            }

            return result;
        }

        // Метод фильтрует сотрудников по подразделению
        public List<Employee_PYA> Filter(string department)
        {
            if (string.IsNullOrWhiteSpace(department) ||
                department == "Все подразделения")
            {
                return GetAll();
            }

            List<Employee_PYA> result = new List<Employee_PYA>();

            foreach (Employee_PYA employee in _employees_PYA)
            {
                if (string.Equals(employee.Department, department,
                    StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(CopyEmployee(employee));
                }
            }

            return result;
        }

        // Метод выполняет поиск, фильтрацию и сортировку сотрудников
        public List<Employee_PYA> GetEmployees(string searchText, string department, string sortField, bool ascending)
        {
            searchText = searchText.Trim();
            List<Employee_PYA> result = new List<Employee_PYA>();

            foreach (Employee_PYA employee in _employees_PYA)
            {
                string fullName = employee.LastName + " " + employee.FirstName + " " + employee.MiddleName;

                bool matchesSearch = string.IsNullOrWhiteSpace(searchText) ||
                    fullName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    employee.Phone.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    employee.Position.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    employee.Department.Contains(searchText, StringComparison.OrdinalIgnoreCase);

                bool matchesDepartment = string.IsNullOrWhiteSpace(department) ||
                    department == "Все подразделения" ||
                    string.Equals(employee.Department, department, StringComparison.OrdinalIgnoreCase);

                if (matchesSearch && matchesDepartment)
                    result.Add(CopyEmployee(employee));
            }

            switch (sortField)
            {
                case "Фамилия":
                    result.Sort((a, b) => StringComparer.CurrentCultureIgnoreCase.Compare(a.LastName, b.LastName));
                    break;

                case "Оклад":
                    result.Sort((a, b) => a.Salary.CompareTo(b.Salary));
                    break;

                case "Дата приёма":
                    result.Sort((a, b) => a.HireDate.CompareTo(b.HireDate));
                    break;
            }

            if (!ascending)
                result.Reverse();

            return result;
        }

        // Метод сортирует сотрудников по выбранному параметру
        public List<Employee_PYA> Sort(string sortField, bool ascending = true)
        {
            List<Employee_PYA> employees = GetAll();

            switch (sortField)
            {
                case "Фамилия":
                    employees.Sort((a, b) =>
                        StringComparer.CurrentCultureIgnoreCase.Compare(a.LastName, b.LastName));
                    break;

                case "Оклад":
                    employees.Sort((a, b) =>
                        a.Salary.CompareTo(b.Salary));
                    break;

                case "Дата приёма":
                    employees.Sort((a, b) =>
                        a.HireDate.CompareTo(b.HireDate));
                    break;

                default:
                    employees.Sort((a, b) =>
                        StringComparer.CurrentCultureIgnoreCase.Compare(a.LastName, b.LastName));
                    break;
            }

            if (!ascending)
                employees.Reverse();

            return employees;
        }

        // Метод сохраняет текущий список сотрудников в CSV
        public void Save()
        {
            _repository_PYA.Save(_employees_PYA);
        }

        // Метод создаёт копию объекта сотрудника
        private Employee_PYA CopyEmployee(Employee_PYA employee)
        {
            return new Employee_PYA
            {
                Id = employee.Id,
                LastName = employee.LastName,
                FirstName = employee.FirstName,
                MiddleName = employee.MiddleName,
                Address = employee.Address,
                Phone = employee.Phone,
                BirthDate = employee.BirthDate,
                Position = employee.Position,
                Department = employee.Department,
                HireDate = employee.HireDate,
                Education = employee.Education,
                Salary = employee.Salary
            };
        }
    }
}