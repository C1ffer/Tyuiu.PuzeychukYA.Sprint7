using System;
using System.Collections.Generic;

using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Models;

namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Services
{
    // Класс отвечает за расчёт статистики по сотрудникам
    public class StatisticsService_PYA
    {
        // Метод определяет количество сотрудников
        public int GetEmployeeCount(List<Employee_PYA> employees)
        {
            return employees.Count;
        }

        // Метод рассчитывает общую сумму всех окладов
        public decimal GetTotalSalary(List<Employee_PYA> employees)
        {
            decimal totalSalary = 0;

            foreach (Employee_PYA employee in employees)
            {
                totalSalary += employee.Salary;
            }

            return totalSalary;
        }

        // Метод рассчитывает средний оклад сотрудников
        public decimal GetAverageSalary(List<Employee_PYA> employees)
        {
            if (employees.Count == 0)
                return 0;

            return GetTotalSalary(employees) / employees.Count;
        }

        // Метод определяет минимальный оклад
        public decimal GetMinSalary(List<Employee_PYA> employees)
        {
            if (employees.Count == 0)
                return 0;

            decimal minSalary = employees[0].Salary;

            foreach (Employee_PYA employee in employees)
            {
                if (employee.Salary < minSalary)
                    minSalary = employee.Salary;
            }

            return minSalary;
        }

        // Метод определяет максимальный оклад
        public decimal GetMaxSalary(List<Employee_PYA> employees)
        {
            if (employees.Count == 0)
                return 0;

            decimal maxSalary = employees[0].Salary;

            foreach (Employee_PYA employee in employees)
            {
                if (employee.Salary > maxSalary)
                    maxSalary = employee.Salary;
            }

            return maxSalary;
        }

        // Метод рассчитывает фонд оплаты труда каждого подразделения
        public Dictionary<string, decimal> GetSalaryByDepartment(List<Employee_PYA> employees)
        {
            Dictionary<string, decimal> result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (Employee_PYA employee in employees)
            {
                string department = employee.Department.Trim();

                if (string.IsNullOrWhiteSpace(department))
                    department = "Не указано";

                if (result.ContainsKey(department))
                {
                    result[department] += employee.Salary;
                }
                else
                {
                    result.Add(department, employee.Salary);
                }
            }

            return result;
        }
    }
}