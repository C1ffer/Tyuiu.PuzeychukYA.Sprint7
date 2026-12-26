using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Models;

namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Repositories
{
    // Класс отвечает за чтение и сохранение сотрудников в CSV-файл
    public class EmployeeCsvRepository_PYA
    {
        // Путь к файлу, в котором хранятся сотрудники
        private readonly string _filePath_PYA;

        // Получаем путь к CSV-файлу при создании объекта
        public EmployeeCsvRepository_PYA(string filePath)
        {
            _filePath_PYA = filePath;
        }

        // Метод загружает сотрудников из CSV-файла
        public List<Employee_PYA> Load()
        {
            List<Employee_PYA> employees = new List<Employee_PYA>();

            // Если файла нет, создаём его с заголовком
            if (!File.Exists(_filePath_PYA))
            {
                Save(employees);
                return employees;
            }

            string[] lines = File.ReadAllLines(_filePath_PYA, Encoding.UTF8);

            // Начинаем со второй строки, так как первая содержит заголовки
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                string[] parts = lines[i].Split(';');

                // Проверяем, что строка содержит все 12 полей
                if (parts.Length != 12)
                    continue;

                // Преобразуем текстовые значения в нужные типы данных
                if (!int.TryParse(parts[0], out int id))
                    continue;

                if (!DateTime.TryParseExact(parts[6], "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate))
                    continue;

                if (!DateTime.TryParseExact(parts[9], "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime hireDate))
                    continue;

                if (!decimal.TryParse(parts[11], NumberStyles.Number,
                    CultureInfo.InvariantCulture, out decimal salary))
                    continue;

                Employee_PYA employee = new Employee_PYA
                {
                    Id = id,
                    LastName = parts[1],
                    FirstName = parts[2],
                    MiddleName = parts[3],
                    Address = parts[4],
                    Phone = parts[5],
                    BirthDate = birthDate,
                    Position = parts[7],
                    Department = parts[8],
                    HireDate = hireDate,
                    Education = parts[10],
                    Salary = salary
                };

                employees.Add(employee);
            }

            return employees;
        }

        // Метод сохраняет список сотрудников в CSV-файл
        public void Save(List<Employee_PYA> employees)
        {
            string? directory = Path.GetDirectoryName(_filePath_PYA);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            List<string> lines = new List<string>();
            lines.Add("Id;LastName;FirstName;MiddleName;Address;Phone;BirthDate;Position;Department;HireDate;Education;Salary");

            foreach (Employee_PYA employee in employees)
            {
                string line = string.Join(";",
                    employee.Id.ToString(CultureInfo.InvariantCulture),
                    employee.LastName,
                    employee.FirstName,
                    employee.MiddleName,
                    employee.Address,
                    employee.Phone,
                    employee.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    employee.Position,
                    employee.Department,
                    employee.HireDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    employee.Education,
                    employee.Salary.ToString(CultureInfo.InvariantCulture)
                );

                lines.Add(line);
            }

            // Записываем все строки в CSV-файл в кодировке UTF-8
            File.WriteAllLines(_filePath_PYA, lines, Encoding.UTF8);
        }
    }
}