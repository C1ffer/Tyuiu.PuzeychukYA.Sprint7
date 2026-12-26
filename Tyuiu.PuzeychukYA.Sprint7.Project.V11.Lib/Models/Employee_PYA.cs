using System;

namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Models
{
    // Класс описывает одного сотрудника отдела кадров
    public class Employee_PYA
    {
        // Уникальный номер сотрудника
        public int Id { get; set; }

        // Фамилия, имя и отчество сотрудника
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string MiddleName { get; set; } = "";

        // Домашний адрес и номер телефона
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";

        // Дата рождения сотрудника
        public DateTime BirthDate { get; set; }

        // Должность и подразделение, в котором работает сотрудник
        public string Position { get; set; } = "";
        public string Department { get; set; } = "";

        // Дата зачисления сотрудника на работу
        public DateTime HireDate { get; set; }

        // Уровень образования сотрудника
        public string Education { get; set; } = "";

        // Размер ежемесячного оклада
        public decimal Salary { get; set; }
    }
}