using System;
using System.Windows.Forms;

using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Models;

namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11
{
    // Форма отвечает за добавление и редактирование сотрудника
    public partial class FormEmployeeEditor_PYA : Form
    {
        // Объект сотрудника, с которым работает форма
        public Employee_PYA Employee { get; private set; }

        // Конструктор формы
        public FormEmployeeEditor_PYA()
        {
            InitializeComponent();

            Employee = new Employee_PYA();

            // Назначаем кнопки для клавиш Enter (сохранение) и Escape (отмена)
            AcceptButton = buttonSaveEmployee_PYA;
            CancelButton = buttonCancelEmployee_PYA;

            // Устанавливаем начальные значения дат
            dateTimePickerBirthDate_PYA.Value = DateTime.Today.AddYears(-18);
            dateTimePickerHireDate_PYA.Value = DateTime.Today;

            if (comboBoxEducation_PYA.Items.Count > 0)
                comboBoxEducation_PYA.SelectedIndex = 0;
        }

        // Метод загружает данные существующего сотрудника в поля формы
        public void LoadEmployee(Employee_PYA employee)
        {
            Employee = new Employee_PYA
            {
                Id = employee.Id
            };

            textBoxLastName_PYA.Text = employee.LastName;
            textBoxFirstName_PYA.Text = employee.FirstName;
            textBoxMiddleName_PYA.Text = employee.MiddleName;
            textBoxAddress_PYA.Text = employee.Address;
            textBoxPhone_PYA.Text = employee.Phone;
            textBoxPosition_PYA.Text = employee.Position;
            textBoxDepartment_PYA.Text = employee.Department;

            dateTimePickerBirthDate_PYA.Value = employee.BirthDate;
            dateTimePickerHireDate_PYA.Value = employee.HireDate;

            if (comboBoxEducation_PYA.Items.Contains(employee.Education))
                comboBoxEducation_PYA.SelectedItem = employee.Education;
            else
                comboBoxEducation_PYA.SelectedIndex = 0;

            numericUpDownSalary_PYA.Value = employee.Salary;
        }

        // Обработчик кнопки сохранения
        private void buttonSaveEmployee_PYA_Click(object sender, EventArgs e)
        {
            // Проверяем обязательные текстовые поля
            if (string.IsNullOrWhiteSpace(textBoxLastName_PYA.Text) ||
                string.IsNullOrWhiteSpace(textBoxFirstName_PYA.Text) ||
                string.IsNullOrWhiteSpace(textBoxPosition_PYA.Text) ||
                string.IsNullOrWhiteSpace(textBoxDepartment_PYA.Text))
            {
                MessageBox.Show("Заполните фамилию, имя, должность и подразделение", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем дату рождения
            if (dateTimePickerBirthDate_PYA.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Дата рождения не может быть в будущем", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем дату приёма на работу
            if (dateTimePickerHireDate_PYA.Value.Date < dateTimePickerBirthDate_PYA.Value.Date)
            {
                MessageBox.Show("Дата приёма не может быть раньше даты рождения", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Формируем объект сотрудника из введённых данных
            Employee = new Employee_PYA
            {
                Id = Employee.Id,
                LastName = textBoxLastName_PYA.Text.Trim(),
                FirstName = textBoxFirstName_PYA.Text.Trim(),
                MiddleName = textBoxMiddleName_PYA.Text.Trim(),
                Address = textBoxAddress_PYA.Text.Trim(),
                Phone = textBoxPhone_PYA.Text.Trim(),
                BirthDate = dateTimePickerBirthDate_PYA.Value,
                Position = textBoxPosition_PYA.Text.Trim(),
                Department = textBoxDepartment_PYA.Text.Trim(),
                HireDate = dateTimePickerHireDate_PYA.Value,
                Education = comboBoxEducation_PYA.SelectedItem?.ToString() ?? "",
                Salary = numericUpDownSalary_PYA.Value
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        // Обработчик кнопки отмены
        private void buttonCancelEmployee_PYA_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}