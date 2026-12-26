using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Models;
using Tyuiu.PuzeychukYA.Sprint7.Project.V11.Lib.Services;

namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11
{
    // Главная форма приложения для управления сотрудниками
    public partial class FormMain_PYA : Form
    {
        private DataService_PYA _dataService_PYA;
        private StatisticsService_PYA _statisticsService_PYA;
        private bool _isUpdatingDepartments_PYA = false;

        // Конструктор главной формы
        public FormMain_PYA()
        {
            InitializeComponent();

            dataGridViewEmployees_PYA.AutoGenerateColumns = false;

            // Определяем путь к CSV-файлу
            string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
            string filePath = Path.Combine(dataFolder, "Employees.csv");

            _dataService_PYA = new DataService_PYA(filePath);
            _statisticsService_PYA = new StatisticsService_PYA();

            // Загружаем подразделения и устанавливаем начальные значения
            LoadDepartments();

            comboBoxSortEmployees_PYA.SelectedIndex = 0;
            comboBoxSortDirection_PYA.SelectedIndex = 0;

            // Подключаем обработчики событий
            textBoxSearchEmployee_PYA.TextChanged += textBoxSearchEmployee_PYA_TextChanged;
            comboBoxDepartmentFilter_PYA.SelectedIndexChanged += comboBoxDepartmentFilter_PYA_SelectedIndexChanged;
            comboBoxSortEmployees_PYA.SelectedIndexChanged += comboBoxSortEmployees_PYA_SelectedIndexChanged;
            comboBoxSortDirection_PYA.SelectedIndexChanged += comboBoxSortDirection_PYA_SelectedIndexChanged;

            RefreshData();
        }

        // Обработчик кнопки добавления сотрудника
        private void toolStripButtonAddEmployee_PYA_Click(object sender, EventArgs e)
        {
            using (FormEmployeeEditor_PYA editor = new FormEmployeeEditor_PYA())
            {
                if (editor.ShowDialog(this) == DialogResult.OK)
                {
                    _dataService_PYA.Add(editor.Employee);
                    RefreshData();
                }
            }
        }

        // Обработчик кнопки редактирования сотрудника
        private void toolStripButtonEditEmployee_PYA_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees_PYA.CurrentRow == null)
            {
                MessageBox.Show("Сначала выберите сотрудника", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee_PYA? selectedEmployee = dataGridViewEmployees_PYA.CurrentRow.DataBoundItem as Employee_PYA;

            if (selectedEmployee == null)
            {
                MessageBox.Show("Не удалось получить данные сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (FormEmployeeEditor_PYA editor = new FormEmployeeEditor_PYA())
            {
                editor.LoadEmployee(selectedEmployee);

                if (editor.ShowDialog(this) == DialogResult.OK)
                {
                    _dataService_PYA.Update(editor.Employee);
                    RefreshData();
                }
            }
        }

        // Обработчик кнопки удаления сотрудника
        private void toolStripButtonDeleteEmployee_PYA_Click(object sender, EventArgs e)
        {
            Employee_PYA? selectedEmployee = dataGridViewEmployees_PYA.SelectedRows[0].DataBoundItem as Employee_PYA;

            if (selectedEmployee == null)
            {
                MessageBox.Show("Не удалось получить данные сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить сотрудника?" + selectedEmployee.LastName + " " + selectedEmployee.FirstName + "?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            bool deleted = _dataService_PYA.Delete(selectedEmployee.Id);

            if (deleted)
            {
                RefreshData();
                MessageBox.Show("Сотрудник успешно удалён", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Не удалось удалить сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчики поиска, фильтрации и сортировки
        private void textBoxSearchEmployee_PYA_TextChanged(object? sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void comboBoxDepartmentFilter_PYA_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isUpdatingDepartments_PYA)
                LoadEmployees();
        }

        private void comboBoxSortEmployees_PYA_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void comboBoxSortDirection_PYA_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadEmployees();
        }

        // Обработчики открытия информации о разработчике
        private void toolStripMenuItemAboutToolbar_PYA_Click(object? sender, EventArgs e)
        {
            using (FormAbout_PYA about = new FormAbout_PYA())
            {
                about.ShowDialog(this);
            }
        }

        // Метод обновляет таблицу, подразделения и статистику
        private void RefreshData()
        {
            LoadDepartments();
            LoadEmployees();
            UpdateStatistics();
        }

        // Метод загружает подразделения в выпадающий список
        private void LoadDepartments()
        {
            string selectedDepartment = comboBoxDepartmentFilter_PYA.SelectedItem?.ToString() ?? "Все подразделения";

            _isUpdatingDepartments_PYA = true;
            comboBoxDepartmentFilter_PYA.Items.Clear();
            comboBoxDepartmentFilter_PYA.Items.Add("Все подразделения");

            List<Employee_PYA> employees = _dataService_PYA.GetAll();

            foreach (Employee_PYA employee in employees)
            {
                string department = employee.Department.Trim();

                if (!string.IsNullOrWhiteSpace(department) && !comboBoxDepartmentFilter_PYA.Items.Contains(department))
                    comboBoxDepartmentFilter_PYA.Items.Add(department);
            }

            if (comboBoxDepartmentFilter_PYA.Items.Contains(selectedDepartment))
                comboBoxDepartmentFilter_PYA.SelectedItem = selectedDepartment;
            else
                comboBoxDepartmentFilter_PYA.SelectedIndex = 0;

            _isUpdatingDepartments_PYA = false;
        }

        // Метод загружает, фильтрует и сортирует сотрудников в таблице
        private void LoadEmployees()
        {
            string searchText = textBoxSearchEmployee_PYA.Text;
            string department = comboBoxDepartmentFilter_PYA.SelectedItem?.ToString() ?? "Все подразделения";
            string sortField = comboBoxSortEmployees_PYA.SelectedItem?.ToString() ?? "Фамилия";
            bool ascending = comboBoxSortDirection_PYA.SelectedIndex == 0;

            List<Employee_PYA> employees = _dataService_PYA.GetEmployees(searchText, department, sortField, ascending);

            dataGridViewEmployees_PYA.AutoGenerateColumns = false;

            DataGridViewColumn? lastNameColumn = dataGridViewEmployees_PYA.Columns["dataGridViewTextBoxColumnLastName_PYA"];

            if (lastNameColumn == null)
            {
                MessageBox.Show("Столбец фамилии не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lastNameColumn.DataPropertyName = nameof(Employee_PYA.LastName);

            dataGridViewEmployees_PYA.DataSource = null;
            dataGridViewEmployees_PYA.DataSource = employees;
        }

        // Метод обновляет статистические показатели
        private void UpdateStatistics()
        {
            List<Employee_PYA> employees = _dataService_PYA.GetAll();
            CultureInfo culture = CultureInfo.GetCultureInfo("ru-RU");

            labelEmployeeCountValue_PYA.Text = _statisticsService_PYA.GetEmployeeCount(employees).ToString();
            labelTotalSalaryValue_PYA.Text = _statisticsService_PYA.GetTotalSalary(employees).ToString("N0", culture) + " ₽";
            labelAverageSalaryValue_PYA.Text = _statisticsService_PYA.GetAverageSalary(employees).ToString("N0", culture) + " ₽";
            labelMinSalaryValue_PYA.Text = _statisticsService_PYA.GetMinSalary(employees).ToString("N0", culture) + " ₽";
            labelMaxSalaryValue_PYA.Text = _statisticsService_PYA.GetMaxSalary(employees).ToString("N0", culture) + " ₽";

            UpdateChart(employees);
        }

        // Метод строит диаграмму фонда оплаты труда по подразделениям
        private void UpdateChart(List<Employee_PYA> employees)
        {
            chartSalaryByDepartment_PYA.Series.Clear();
            chartSalaryByDepartment_PYA.ChartAreas.Clear();
            chartSalaryByDepartment_PYA.Titles.Clear();

            // Создаём область диаграммы
            ChartArea chartArea = new ChartArea("MainArea");

            chartArea.AxisX.Title = "Подразделения";
            chartArea.AxisY.Title = "Фонд оплаты труда, руб.";

            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LabelStyle.Angle = -30;

            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisY.LabelStyle.Format = "N0";
            chartArea.AxisY.IsStartedFromZero = true;

            chartSalaryByDepartment_PYA.ChartAreas.Add(chartArea);

            // Создаём столбчатую диаграмму
            Series series = new Series("Фонд оплаты труда");

            series.ChartType = SeriesChartType.Column;
            series.ChartArea = "MainArea";
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "N0";
            series.IsXValueIndexed = true;

            Dictionary<string, decimal> salaryByDepartment = _statisticsService_PYA.GetSalaryByDepartment(employees);

            foreach (KeyValuePair<string, decimal> item in salaryByDepartment)
            {
                DataPoint point = new DataPoint();

                point.AxisLabel = item.Key;
                point.YValues = new double[] { Convert.ToDouble(item.Value) };
                point.Label = item.Value.ToString("N0", CultureInfo.GetCultureInfo("ru-RU"));

                series.Points.Add(point);
            }

            chartSalaryByDepartment_PYA.Series.Add(series);
            chartSalaryByDepartment_PYA.Titles.Add("Фонд оплаты труда по подразделениям");
        }
    }
}