namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11
{
    partial class FormMain_PYA
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ToolStripButton toolStripButtonEditEmployee_PYA;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_PYA));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            toolStripMain_PYA = new ToolStrip();
            toolStripButtonAddEmployee_PYA = new ToolStripButton();
            toolStripButtonDeleteEmployee_PYA = new ToolStripButton();
            toolStripDropDownButtonHelp_PYA = new ToolStripDropDownButton();
            toolStripMenuItemAboutToolbar_PYA = new ToolStripMenuItem();
            tabControlMain_PYA = new TabControl();
            tabPageEmployees_PYA = new TabPage();
            dataGridViewEmployees_PYA = new DataGridView();
            dataGridViewTextBoxColumnId_PYA = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnLastName_PYA = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnFirstName_PYA = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnMiddleName_PYA = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnPosition_PYA = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnDepartment_PYA = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnPhone_PYA = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnHireDate_PYA = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnSalary_PYA = new DataGridViewTextBoxColumn();
            panelSearchEmployees_PYA = new Panel();
            tableLayoutPanelSearch_PYA = new TableLayoutPanel();
            labelSearchEmployee_PYA = new Label();
            labelDepartmentFilter_PYA = new Label();
            labelSortField_PYA = new Label();
            labelSortDirection_PYA = new Label();
            textBoxSearchEmployee_PYA = new TextBox();
            comboBoxDepartmentFilter_PYA = new ComboBox();
            comboBoxSortEmployees_PYA = new ComboBox();
            comboBoxSortDirection_PYA = new ComboBox();
            tabPageStatistics_PYA = new TabPage();
            tableLayoutPanelStatistics_PYA = new TableLayoutPanel();
            flowLayoutPanelStatistics_PYA = new FlowLayoutPanel();
            panelEmployeeCount_PYA = new Panel();
            labelEmployeeCountValue_PYA = new Label();
            labelEmployeeCountTitle_PYA = new Label();
            panelTotalSalary_PYA = new Panel();
            labelTotalSalaryValue_PYA = new Label();
            labelTotalSalaryTitle_PYA = new Label();
            panelAverageSalary_PYA = new Panel();
            labelAverageSalaryValue_PYA = new Label();
            labelAverageSalaryTitle_PYA = new Label();
            panelMinSalary_PYA = new Panel();
            labelMinSalaryValue_PYA = new Label();
            labelMinSalaryTitle_PYA = new Label();
            panelMaxSalary_PYA = new Panel();
            labelMaxSalaryValue_PYA = new Label();
            labelMaxSalaryTitle_PYA = new Label();
            chartSalaryByDepartment_PYA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            toolTipMain_PYA = new ToolTip(components);
            toolStripButtonEditEmployee_PYA = new ToolStripButton();
            toolStripMain_PYA.SuspendLayout();
            tabControlMain_PYA.SuspendLayout();
            tabPageEmployees_PYA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees_PYA).BeginInit();
            panelSearchEmployees_PYA.SuspendLayout();
            tableLayoutPanelSearch_PYA.SuspendLayout();
            tabPageStatistics_PYA.SuspendLayout();
            tableLayoutPanelStatistics_PYA.SuspendLayout();
            flowLayoutPanelStatistics_PYA.SuspendLayout();
            panelEmployeeCount_PYA.SuspendLayout();
            panelTotalSalary_PYA.SuspendLayout();
            panelAverageSalary_PYA.SuspendLayout();
            panelMinSalary_PYA.SuspendLayout();
            panelMaxSalary_PYA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartSalaryByDepartment_PYA).BeginInit();
            SuspendLayout();
            // 
            // toolStripButtonEditEmployee_PYA
            // 
            toolStripButtonEditEmployee_PYA.BackColor = Color.FromArgb(255, 255, 192);
            toolStripButtonEditEmployee_PYA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEditEmployee_PYA.Image = (Image)resources.GetObject("toolStripButtonEditEmployee_PYA.Image");
            toolStripButtonEditEmployee_PYA.ImageTransparentColor = Color.LightSalmon;
            toolStripButtonEditEmployee_PYA.Name = "toolStripButtonEditEmployee_PYA";
            toolStripButtonEditEmployee_PYA.Size = new Size(82, 24);
            toolStripButtonEditEmployee_PYA.Text = "Изменить";
            toolStripButtonEditEmployee_PYA.ToolTipText = "Изменить данные выбранного сотрудника";
            toolStripButtonEditEmployee_PYA.Click += toolStripButtonEditEmployee_PYA_Click;
            // 
            // toolStripMain_PYA
            // 
            toolStripMain_PYA.ImageScalingSize = new Size(20, 20);
            toolStripMain_PYA.Items.AddRange(new ToolStripItem[] { toolStripButtonAddEmployee_PYA, toolStripButtonEditEmployee_PYA, toolStripButtonDeleteEmployee_PYA, toolStripDropDownButtonHelp_PYA });
            toolStripMain_PYA.Location = new Point(0, 0);
            toolStripMain_PYA.Name = "toolStripMain_PYA";
            toolStripMain_PYA.Size = new Size(1182, 27);
            toolStripMain_PYA.TabIndex = 1;
            toolStripMain_PYA.Text = "toolStrip1";
            // 
            // toolStripButtonAddEmployee_PYA
            // 
            toolStripButtonAddEmployee_PYA.BackColor = Color.FromArgb(192, 255, 192);
            toolStripButtonAddEmployee_PYA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAddEmployee_PYA.Image = (Image)resources.GetObject("toolStripButtonAddEmployee_PYA.Image");
            toolStripButtonAddEmployee_PYA.ImageTransparentColor = Color.Magenta;
            toolStripButtonAddEmployee_PYA.Name = "toolStripButtonAddEmployee_PYA";
            toolStripButtonAddEmployee_PYA.Size = new Size(80, 24);
            toolStripButtonAddEmployee_PYA.Text = "Добавить";
            toolStripButtonAddEmployee_PYA.ToolTipText = "Добавить нового сотрудника";
            toolStripButtonAddEmployee_PYA.Click += toolStripButtonAddEmployee_PYA_Click;
            // 
            // toolStripButtonDeleteEmployee_PYA
            // 
            toolStripButtonDeleteEmployee_PYA.BackColor = Color.FromArgb(255, 192, 192);
            toolStripButtonDeleteEmployee_PYA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDeleteEmployee_PYA.Image = (Image)resources.GetObject("toolStripButtonDeleteEmployee_PYA.Image");
            toolStripButtonDeleteEmployee_PYA.ImageTransparentColor = Color.Magenta;
            toolStripButtonDeleteEmployee_PYA.Name = "toolStripButtonDeleteEmployee_PYA";
            toolStripButtonDeleteEmployee_PYA.Size = new Size(69, 24);
            toolStripButtonDeleteEmployee_PYA.Text = "Удалить";
            toolStripButtonDeleteEmployee_PYA.ToolTipText = "Удалить выбранного сотрудника";
            toolStripButtonDeleteEmployee_PYA.Click += toolStripButtonDeleteEmployee_PYA_Click;
            // 
            // toolStripDropDownButtonHelp_PYA
            // 
            toolStripDropDownButtonHelp_PYA.BackColor = Color.FromArgb(192, 192, 255);
            toolStripDropDownButtonHelp_PYA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButtonHelp_PYA.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemAboutToolbar_PYA });
            toolStripDropDownButtonHelp_PYA.Image = (Image)resources.GetObject("toolStripDropDownButtonHelp_PYA.Image");
            toolStripDropDownButtonHelp_PYA.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButtonHelp_PYA.Name = "toolStripDropDownButtonHelp_PYA";
            toolStripDropDownButtonHelp_PYA.Size = new Size(81, 24);
            toolStripDropDownButtonHelp_PYA.Text = "Справка";
            // 
            // toolStripMenuItemAboutToolbar_PYA
            // 
            toolStripMenuItemAboutToolbar_PYA.Name = "toolStripMenuItemAboutToolbar_PYA";
            toolStripMenuItemAboutToolbar_PYA.Size = new Size(204, 26);
            toolStripMenuItemAboutToolbar_PYA.Text = "О разработчике";
            toolStripMenuItemAboutToolbar_PYA.Click += toolStripMenuItemAboutToolbar_PYA_Click;
            // 
            // tabControlMain_PYA
            // 
            tabControlMain_PYA.Controls.Add(tabPageEmployees_PYA);
            tabControlMain_PYA.Controls.Add(tabPageStatistics_PYA);
            tabControlMain_PYA.Dock = DockStyle.Fill;
            tabControlMain_PYA.Location = new Point(0, 27);
            tabControlMain_PYA.Name = "tabControlMain_PYA";
            tabControlMain_PYA.SelectedIndex = 0;
            tabControlMain_PYA.Size = new Size(1182, 676);
            tabControlMain_PYA.TabIndex = 2;
            // 
            // tabPageEmployees_PYA
            // 
            tabPageEmployees_PYA.Controls.Add(dataGridViewEmployees_PYA);
            tabPageEmployees_PYA.Controls.Add(panelSearchEmployees_PYA);
            tabPageEmployees_PYA.Location = new Point(4, 29);
            tabPageEmployees_PYA.Name = "tabPageEmployees_PYA";
            tabPageEmployees_PYA.Padding = new Padding(3);
            tabPageEmployees_PYA.Size = new Size(1174, 643);
            tabPageEmployees_PYA.TabIndex = 0;
            tabPageEmployees_PYA.Text = "Сотрудники";
            tabPageEmployees_PYA.UseVisualStyleBackColor = true;
            // 
            // dataGridViewEmployees_PYA
            // 
            dataGridViewEmployees_PYA.AllowUserToAddRows = false;
            dataGridViewEmployees_PYA.AllowUserToDeleteRows = false;
            dataGridViewEmployees_PYA.AllowUserToResizeRows = false;
            dataGridViewEmployees_PYA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees_PYA.BackgroundColor = Color.White;
            dataGridViewEmployees_PYA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees_PYA.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumnId_PYA, dataGridViewTextBoxColumnLastName_PYA, dataGridViewTextBoxColumnFirstName_PYA, dataGridViewTextBoxColumnMiddleName_PYA, dataGridViewTextBoxColumnPosition_PYA, dataGridViewTextBoxColumnDepartment_PYA, dataGridViewTextBoxColumnPhone_PYA, dataGridViewTextBoxColumnHireDate_PYA, dataGridViewTextBoxColumnSalary_PYA });
            dataGridViewEmployees_PYA.Dock = DockStyle.Fill;
            dataGridViewEmployees_PYA.EditMode = DataGridViewEditMode.EditProgrammatically;
            dataGridViewEmployees_PYA.Location = new Point(3, 93);
            dataGridViewEmployees_PYA.MultiSelect = false;
            dataGridViewEmployees_PYA.Name = "dataGridViewEmployees_PYA";
            dataGridViewEmployees_PYA.ReadOnly = true;
            dataGridViewEmployees_PYA.RowHeadersVisible = false;
            dataGridViewEmployees_PYA.RowHeadersWidth = 51;
            dataGridViewEmployees_PYA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees_PYA.Size = new Size(1168, 547);
            dataGridViewEmployees_PYA.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumnId_PYA
            // 
            dataGridViewTextBoxColumnId_PYA.DataPropertyName = "Id";
            dataGridViewTextBoxColumnId_PYA.HeaderText = "ID";
            dataGridViewTextBoxColumnId_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnId_PYA.Name = "dataGridViewTextBoxColumnId_PYA";
            dataGridViewTextBoxColumnId_PYA.ReadOnly = true;
            dataGridViewTextBoxColumnId_PYA.Visible = false;
            // 
            // dataGridViewTextBoxColumnLastName_PYA
            // 
            dataGridViewTextBoxColumnLastName_PYA.DataPropertyName = "LastName\n";
            dataGridViewTextBoxColumnLastName_PYA.HeaderText = "Фамилия";
            dataGridViewTextBoxColumnLastName_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnLastName_PYA.Name = "dataGridViewTextBoxColumnLastName_PYA";
            dataGridViewTextBoxColumnLastName_PYA.ReadOnly = true;
            dataGridViewTextBoxColumnLastName_PYA.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumnFirstName_PYA
            // 
            dataGridViewTextBoxColumnFirstName_PYA.DataPropertyName = "FirstName";
            dataGridViewTextBoxColumnFirstName_PYA.HeaderText = "Имя";
            dataGridViewTextBoxColumnFirstName_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnFirstName_PYA.Name = "dataGridViewTextBoxColumnFirstName_PYA";
            dataGridViewTextBoxColumnFirstName_PYA.ReadOnly = true;
            dataGridViewTextBoxColumnFirstName_PYA.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumnMiddleName_PYA
            // 
            dataGridViewTextBoxColumnMiddleName_PYA.DataPropertyName = "MiddleName";
            dataGridViewTextBoxColumnMiddleName_PYA.HeaderText = "Отчество";
            dataGridViewTextBoxColumnMiddleName_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnMiddleName_PYA.Name = "dataGridViewTextBoxColumnMiddleName_PYA";
            dataGridViewTextBoxColumnMiddleName_PYA.ReadOnly = true;
            dataGridViewTextBoxColumnMiddleName_PYA.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumnPosition_PYA
            // 
            dataGridViewTextBoxColumnPosition_PYA.DataPropertyName = "Position";
            dataGridViewTextBoxColumnPosition_PYA.HeaderText = "Должность";
            dataGridViewTextBoxColumnPosition_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnPosition_PYA.Name = "dataGridViewTextBoxColumnPosition_PYA";
            dataGridViewTextBoxColumnPosition_PYA.ReadOnly = true;
            dataGridViewTextBoxColumnPosition_PYA.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumnDepartment_PYA
            // 
            dataGridViewTextBoxColumnDepartment_PYA.DataPropertyName = "Department";
            dataGridViewTextBoxColumnDepartment_PYA.HeaderText = "Подразделение";
            dataGridViewTextBoxColumnDepartment_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnDepartment_PYA.Name = "dataGridViewTextBoxColumnDepartment_PYA";
            dataGridViewTextBoxColumnDepartment_PYA.ReadOnly = true;
            dataGridViewTextBoxColumnDepartment_PYA.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumnPhone_PYA
            // 
            dataGridViewTextBoxColumnPhone_PYA.DataPropertyName = "Phone";
            dataGridViewTextBoxColumnPhone_PYA.HeaderText = "Телефон";
            dataGridViewTextBoxColumnPhone_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnPhone_PYA.Name = "dataGridViewTextBoxColumnPhone_PYA";
            dataGridViewTextBoxColumnPhone_PYA.ReadOnly = true;
            dataGridViewTextBoxColumnPhone_PYA.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumnHireDate_PYA
            // 
            dataGridViewTextBoxColumnHireDate_PYA.DataPropertyName = "HireDate";
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            dataGridViewTextBoxColumnHireDate_PYA.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewTextBoxColumnHireDate_PYA.HeaderText = "Дата приёма";
            dataGridViewTextBoxColumnHireDate_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnHireDate_PYA.Name = "dataGridViewTextBoxColumnHireDate_PYA";
            dataGridViewTextBoxColumnHireDate_PYA.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumnSalary_PYA
            // 
            dataGridViewTextBoxColumnSalary_PYA.DataPropertyName = "Salary";
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewTextBoxColumnSalary_PYA.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewTextBoxColumnSalary_PYA.HeaderText = "Оклад (руб.)";
            dataGridViewTextBoxColumnSalary_PYA.MinimumWidth = 6;
            dataGridViewTextBoxColumnSalary_PYA.Name = "dataGridViewTextBoxColumnSalary_PYA";
            dataGridViewTextBoxColumnSalary_PYA.ReadOnly = true;
            // 
            // panelSearchEmployees_PYA
            // 
            panelSearchEmployees_PYA.BackColor = Color.White;
            panelSearchEmployees_PYA.Controls.Add(tableLayoutPanelSearch_PYA);
            panelSearchEmployees_PYA.Dock = DockStyle.Top;
            panelSearchEmployees_PYA.Location = new Point(3, 3);
            panelSearchEmployees_PYA.Name = "panelSearchEmployees_PYA";
            panelSearchEmployees_PYA.Size = new Size(1168, 90);
            panelSearchEmployees_PYA.TabIndex = 0;
            // 
            // tableLayoutPanelSearch_PYA
            // 
            tableLayoutPanelSearch_PYA.ColumnCount = 4;
            tableLayoutPanelSearch_PYA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanelSearch_PYA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tableLayoutPanelSearch_PYA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tableLayoutPanelSearch_PYA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tableLayoutPanelSearch_PYA.Controls.Add(labelSearchEmployee_PYA, 0, 0);
            tableLayoutPanelSearch_PYA.Controls.Add(labelDepartmentFilter_PYA, 1, 0);
            tableLayoutPanelSearch_PYA.Controls.Add(labelSortField_PYA, 2, 0);
            tableLayoutPanelSearch_PYA.Controls.Add(labelSortDirection_PYA, 3, 0);
            tableLayoutPanelSearch_PYA.Controls.Add(textBoxSearchEmployee_PYA, 0, 1);
            tableLayoutPanelSearch_PYA.Controls.Add(comboBoxDepartmentFilter_PYA, 1, 1);
            tableLayoutPanelSearch_PYA.Controls.Add(comboBoxSortEmployees_PYA, 2, 1);
            tableLayoutPanelSearch_PYA.Controls.Add(comboBoxSortDirection_PYA, 3, 1);
            tableLayoutPanelSearch_PYA.Dock = DockStyle.Fill;
            tableLayoutPanelSearch_PYA.Location = new Point(0, 0);
            tableLayoutPanelSearch_PYA.Name = "tableLayoutPanelSearch_PYA";
            tableLayoutPanelSearch_PYA.RowCount = 2;
            tableLayoutPanelSearch_PYA.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelSearch_PYA.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelSearch_PYA.Size = new Size(1168, 90);
            tableLayoutPanelSearch_PYA.TabIndex = 0;
            // 
            // labelSearchEmployee_PYA
            // 
            labelSearchEmployee_PYA.Anchor = AnchorStyles.Left;
            labelSearchEmployee_PYA.AutoSize = true;
            labelSearchEmployee_PYA.Location = new Point(3, 12);
            labelSearchEmployee_PYA.Name = "labelSearchEmployee_PYA";
            labelSearchEmployee_PYA.Size = new Size(135, 20);
            labelSearchEmployee_PYA.TabIndex = 0;
            labelSearchEmployee_PYA.Text = "Поиск сотрудника";
            // 
            // labelDepartmentFilter_PYA
            // 
            labelDepartmentFilter_PYA.Anchor = AnchorStyles.Left;
            labelDepartmentFilter_PYA.AutoSize = true;
            labelDepartmentFilter_PYA.Location = new Point(400, 12);
            labelDepartmentFilter_PYA.Name = "labelDepartmentFilter_PYA";
            labelDepartmentFilter_PYA.Size = new Size(119, 20);
            labelDepartmentFilter_PYA.TabIndex = 1;
            labelDepartmentFilter_PYA.Text = "Подразделение";
            // 
            // labelSortField_PYA
            // 
            labelSortField_PYA.Anchor = AnchorStyles.Left;
            labelSortField_PYA.AutoSize = true;
            labelSortField_PYA.Location = new Point(656, 12);
            labelSortField_PYA.Name = "labelSortField_PYA";
            labelSortField_PYA.Size = new Size(121, 20);
            labelSortField_PYA.TabIndex = 2;
            labelSortField_PYA.Text = "Сортировать по";
            // 
            // labelSortDirection_PYA
            // 
            labelSortDirection_PYA.Anchor = AnchorStyles.Left;
            labelSortDirection_PYA.AutoSize = true;
            labelSortDirection_PYA.Location = new Point(912, 12);
            labelSortDirection_PYA.Name = "labelSortDirection_PYA";
            labelSortDirection_PYA.Size = new Size(156, 20);
            labelSortDirection_PYA.TabIndex = 3;
            labelSortDirection_PYA.Text = "Порядок сортировки";
            // 
            // textBoxSearchEmployee_PYA
            // 
            textBoxSearchEmployee_PYA.Dock = DockStyle.Fill;
            textBoxSearchEmployee_PYA.Font = new Font("Microsoft Sans Serif", 8.25F);
            textBoxSearchEmployee_PYA.Location = new Point(3, 48);
            textBoxSearchEmployee_PYA.MaxLength = 100;
            textBoxSearchEmployee_PYA.Name = "textBoxSearchEmployee_PYA";
            textBoxSearchEmployee_PYA.Size = new Size(391, 23);
            textBoxSearchEmployee_PYA.TabIndex = 4;
            // 
            // comboBoxDepartmentFilter_PYA
            // 
            comboBoxDepartmentFilter_PYA.Dock = DockStyle.Fill;
            comboBoxDepartmentFilter_PYA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDepartmentFilter_PYA.FormattingEnabled = true;
            comboBoxDepartmentFilter_PYA.Items.AddRange(new object[] { "Все подразделения" });
            comboBoxDepartmentFilter_PYA.Location = new Point(400, 48);
            comboBoxDepartmentFilter_PYA.Name = "comboBoxDepartmentFilter_PYA";
            comboBoxDepartmentFilter_PYA.Size = new Size(250, 28);
            comboBoxDepartmentFilter_PYA.TabIndex = 5;
            // 
            // comboBoxSortEmployees_PYA
            // 
            comboBoxSortEmployees_PYA.Dock = DockStyle.Fill;
            comboBoxSortEmployees_PYA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortEmployees_PYA.FormattingEnabled = true;
            comboBoxSortEmployees_PYA.Items.AddRange(new object[] { "Фамилия", "Оклад", "Дата приёма" });
            comboBoxSortEmployees_PYA.Location = new Point(656, 48);
            comboBoxSortEmployees_PYA.Name = "comboBoxSortEmployees_PYA";
            comboBoxSortEmployees_PYA.Size = new Size(250, 28);
            comboBoxSortEmployees_PYA.TabIndex = 6;
            // 
            // comboBoxSortDirection_PYA
            // 
            comboBoxSortDirection_PYA.Dock = DockStyle.Fill;
            comboBoxSortDirection_PYA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortDirection_PYA.FormattingEnabled = true;
            comboBoxSortDirection_PYA.Items.AddRange(new object[] { "По возрастанию", "По убыванию" });
            comboBoxSortDirection_PYA.Location = new Point(912, 48);
            comboBoxSortDirection_PYA.Name = "comboBoxSortDirection_PYA";
            comboBoxSortDirection_PYA.Size = new Size(253, 28);
            comboBoxSortDirection_PYA.TabIndex = 7;
            // 
            // tabPageStatistics_PYA
            // 
            tabPageStatistics_PYA.Controls.Add(tableLayoutPanelStatistics_PYA);
            tabPageStatistics_PYA.Location = new Point(4, 29);
            tabPageStatistics_PYA.Name = "tabPageStatistics_PYA";
            tabPageStatistics_PYA.Padding = new Padding(3);
            tabPageStatistics_PYA.Size = new Size(1174, 643);
            tabPageStatistics_PYA.TabIndex = 1;
            tabPageStatistics_PYA.Text = "Статистика";
            tabPageStatistics_PYA.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanelStatistics_PYA
            // 
            tableLayoutPanelStatistics_PYA.AutoSize = true;
            tableLayoutPanelStatistics_PYA.BackColor = Color.WhiteSmoke;
            tableLayoutPanelStatistics_PYA.ColumnCount = 1;
            tableLayoutPanelStatistics_PYA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelStatistics_PYA.Controls.Add(flowLayoutPanelStatistics_PYA, 0, 0);
            tableLayoutPanelStatistics_PYA.Controls.Add(chartSalaryByDepartment_PYA, 0, 1);
            tableLayoutPanelStatistics_PYA.Dock = DockStyle.Fill;
            tableLayoutPanelStatistics_PYA.Font = new Font("Microsoft Sans Serif", 8.25F);
            tableLayoutPanelStatistics_PYA.Location = new Point(3, 3);
            tableLayoutPanelStatistics_PYA.Name = "tableLayoutPanelStatistics_PYA";
            tableLayoutPanelStatistics_PYA.Padding = new Padding(10);
            tableLayoutPanelStatistics_PYA.RowCount = 2;
            tableLayoutPanelStatistics_PYA.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanelStatistics_PYA.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            tableLayoutPanelStatistics_PYA.Size = new Size(1168, 637);
            tableLayoutPanelStatistics_PYA.TabIndex = 0;
            // 
            // flowLayoutPanelStatistics_PYA
            // 
            flowLayoutPanelStatistics_PYA.AutoScroll = true;
            flowLayoutPanelStatistics_PYA.Controls.Add(panelEmployeeCount_PYA);
            flowLayoutPanelStatistics_PYA.Controls.Add(panelTotalSalary_PYA);
            flowLayoutPanelStatistics_PYA.Controls.Add(panelAverageSalary_PYA);
            flowLayoutPanelStatistics_PYA.Controls.Add(panelMinSalary_PYA);
            flowLayoutPanelStatistics_PYA.Controls.Add(panelMaxSalary_PYA);
            flowLayoutPanelStatistics_PYA.Dock = DockStyle.Fill;
            flowLayoutPanelStatistics_PYA.Location = new Point(13, 13);
            flowLayoutPanelStatistics_PYA.Name = "flowLayoutPanelStatistics_PYA";
            flowLayoutPanelStatistics_PYA.Padding = new Padding(5);
            flowLayoutPanelStatistics_PYA.Size = new Size(1142, 148);
            flowLayoutPanelStatistics_PYA.TabIndex = 0;
            flowLayoutPanelStatistics_PYA.WrapContents = false;
            // 
            // panelEmployeeCount_PYA
            // 
            panelEmployeeCount_PYA.BackColor = Color.White;
            panelEmployeeCount_PYA.Controls.Add(labelEmployeeCountValue_PYA);
            panelEmployeeCount_PYA.Controls.Add(labelEmployeeCountTitle_PYA);
            panelEmployeeCount_PYA.Location = new Point(11, 11);
            panelEmployeeCount_PYA.Margin = new Padding(6);
            panelEmployeeCount_PYA.Name = "panelEmployeeCount_PYA";
            panelEmployeeCount_PYA.Size = new Size(180, 105);
            panelEmployeeCount_PYA.TabIndex = 0;
            // 
            // labelEmployeeCountValue_PYA
            // 
            labelEmployeeCountValue_PYA.AutoSize = true;
            labelEmployeeCountValue_PYA.BackColor = Color.Transparent;
            labelEmployeeCountValue_PYA.Font = new Font("Microsoft Sans Serif", 8.25F);
            labelEmployeeCountValue_PYA.ForeColor = Color.Black;
            labelEmployeeCountValue_PYA.Location = new Point(10, 48);
            labelEmployeeCountValue_PYA.Name = "labelEmployeeCountValue_PYA";
            labelEmployeeCountValue_PYA.Size = new Size(16, 17);
            labelEmployeeCountValue_PYA.TabIndex = 1;
            labelEmployeeCountValue_PYA.Text = "0";
            labelEmployeeCountValue_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelEmployeeCountTitle_PYA
            // 
            labelEmployeeCountTitle_PYA.AutoSize = true;
            labelEmployeeCountTitle_PYA.BackColor = Color.Transparent;
            labelEmployeeCountTitle_PYA.ForeColor = Color.DimGray;
            labelEmployeeCountTitle_PYA.Location = new Point(10, 15);
            labelEmployeeCountTitle_PYA.Name = "labelEmployeeCountTitle_PYA";
            labelEmployeeCountTitle_PYA.Size = new Size(173, 17);
            labelEmployeeCountTitle_PYA.TabIndex = 0;
            labelEmployeeCountTitle_PYA.Text = "Количество сотрудников\n";
            labelEmployeeCountTitle_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelTotalSalary_PYA
            // 
            panelTotalSalary_PYA.BackColor = Color.White;
            panelTotalSalary_PYA.Controls.Add(labelTotalSalaryValue_PYA);
            panelTotalSalary_PYA.Controls.Add(labelTotalSalaryTitle_PYA);
            panelTotalSalary_PYA.Location = new Point(203, 11);
            panelTotalSalary_PYA.Margin = new Padding(6);
            panelTotalSalary_PYA.Name = "panelTotalSalary_PYA";
            panelTotalSalary_PYA.Size = new Size(180, 105);
            panelTotalSalary_PYA.TabIndex = 1;
            // 
            // labelTotalSalaryValue_PYA
            // 
            labelTotalSalaryValue_PYA.AutoSize = true;
            labelTotalSalaryValue_PYA.BackColor = Color.Transparent;
            labelTotalSalaryValue_PYA.Font = new Font("Microsoft Sans Serif", 8.25F);
            labelTotalSalaryValue_PYA.ForeColor = Color.Black;
            labelTotalSalaryValue_PYA.Location = new Point(10, 48);
            labelTotalSalaryValue_PYA.Name = "labelTotalSalaryValue_PYA";
            labelTotalSalaryValue_PYA.Size = new Size(16, 17);
            labelTotalSalaryValue_PYA.TabIndex = 1;
            labelTotalSalaryValue_PYA.Text = "0";
            labelTotalSalaryValue_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelTotalSalaryTitle_PYA
            // 
            labelTotalSalaryTitle_PYA.AutoSize = true;
            labelTotalSalaryTitle_PYA.BackColor = Color.Transparent;
            labelTotalSalaryTitle_PYA.ForeColor = Color.DimGray;
            labelTotalSalaryTitle_PYA.Location = new Point(10, 15);
            labelTotalSalaryTitle_PYA.Name = "labelTotalSalaryTitle_PYA";
            labelTotalSalaryTitle_PYA.Size = new Size(140, 17);
            labelTotalSalaryTitle_PYA.TabIndex = 0;
            labelTotalSalaryTitle_PYA.Text = "Фонд оплаты труда\n";
            labelTotalSalaryTitle_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelAverageSalary_PYA
            // 
            panelAverageSalary_PYA.BackColor = Color.White;
            panelAverageSalary_PYA.Controls.Add(labelAverageSalaryValue_PYA);
            panelAverageSalary_PYA.Controls.Add(labelAverageSalaryTitle_PYA);
            panelAverageSalary_PYA.Location = new Point(395, 11);
            panelAverageSalary_PYA.Margin = new Padding(6);
            panelAverageSalary_PYA.Name = "panelAverageSalary_PYA";
            panelAverageSalary_PYA.Size = new Size(180, 105);
            panelAverageSalary_PYA.TabIndex = 2;
            // 
            // labelAverageSalaryValue_PYA
            // 
            labelAverageSalaryValue_PYA.AutoSize = true;
            labelAverageSalaryValue_PYA.BackColor = Color.Transparent;
            labelAverageSalaryValue_PYA.Font = new Font("Microsoft Sans Serif", 8.25F);
            labelAverageSalaryValue_PYA.ForeColor = Color.Black;
            labelAverageSalaryValue_PYA.Location = new Point(10, 48);
            labelAverageSalaryValue_PYA.Name = "labelAverageSalaryValue_PYA";
            labelAverageSalaryValue_PYA.Size = new Size(16, 17);
            labelAverageSalaryValue_PYA.TabIndex = 1;
            labelAverageSalaryValue_PYA.Text = "0";
            labelAverageSalaryValue_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelAverageSalaryTitle_PYA
            // 
            labelAverageSalaryTitle_PYA.AutoSize = true;
            labelAverageSalaryTitle_PYA.BackColor = Color.Transparent;
            labelAverageSalaryTitle_PYA.ForeColor = Color.DimGray;
            labelAverageSalaryTitle_PYA.Location = new Point(10, 15);
            labelAverageSalaryTitle_PYA.Name = "labelAverageSalaryTitle_PYA";
            labelAverageSalaryTitle_PYA.Size = new Size(108, 17);
            labelAverageSalaryTitle_PYA.TabIndex = 0;
            labelAverageSalaryTitle_PYA.Text = "Средний оклад\n";
            labelAverageSalaryTitle_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelMinSalary_PYA
            // 
            panelMinSalary_PYA.BackColor = Color.White;
            panelMinSalary_PYA.Controls.Add(labelMinSalaryValue_PYA);
            panelMinSalary_PYA.Controls.Add(labelMinSalaryTitle_PYA);
            panelMinSalary_PYA.Location = new Point(587, 11);
            panelMinSalary_PYA.Margin = new Padding(6);
            panelMinSalary_PYA.Name = "panelMinSalary_PYA";
            panelMinSalary_PYA.Size = new Size(180, 105);
            panelMinSalary_PYA.TabIndex = 3;
            // 
            // labelMinSalaryValue_PYA
            // 
            labelMinSalaryValue_PYA.AutoSize = true;
            labelMinSalaryValue_PYA.BackColor = Color.Transparent;
            labelMinSalaryValue_PYA.Font = new Font("Microsoft Sans Serif", 8.25F);
            labelMinSalaryValue_PYA.ForeColor = Color.Black;
            labelMinSalaryValue_PYA.Location = new Point(10, 48);
            labelMinSalaryValue_PYA.Name = "labelMinSalaryValue_PYA";
            labelMinSalaryValue_PYA.Size = new Size(16, 17);
            labelMinSalaryValue_PYA.TabIndex = 1;
            labelMinSalaryValue_PYA.Text = "0";
            labelMinSalaryValue_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelMinSalaryTitle_PYA
            // 
            labelMinSalaryTitle_PYA.AutoSize = true;
            labelMinSalaryTitle_PYA.BackColor = Color.Transparent;
            labelMinSalaryTitle_PYA.ForeColor = Color.DimGray;
            labelMinSalaryTitle_PYA.Location = new Point(10, 15);
            labelMinSalaryTitle_PYA.Name = "labelMinSalaryTitle_PYA";
            labelMinSalaryTitle_PYA.Size = new Size(144, 17);
            labelMinSalaryTitle_PYA.TabIndex = 0;
            labelMinSalaryTitle_PYA.Text = "Минимальный оклад\n";
            labelMinSalaryTitle_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelMaxSalary_PYA
            // 
            panelMaxSalary_PYA.BackColor = Color.White;
            panelMaxSalary_PYA.Controls.Add(labelMaxSalaryValue_PYA);
            panelMaxSalary_PYA.Controls.Add(labelMaxSalaryTitle_PYA);
            panelMaxSalary_PYA.Location = new Point(779, 11);
            panelMaxSalary_PYA.Margin = new Padding(6);
            panelMaxSalary_PYA.Name = "panelMaxSalary_PYA";
            panelMaxSalary_PYA.Size = new Size(180, 105);
            panelMaxSalary_PYA.TabIndex = 4;
            // 
            // labelMaxSalaryValue_PYA
            // 
            labelMaxSalaryValue_PYA.AutoSize = true;
            labelMaxSalaryValue_PYA.BackColor = Color.Transparent;
            labelMaxSalaryValue_PYA.Font = new Font("Microsoft Sans Serif", 8.25F);
            labelMaxSalaryValue_PYA.ForeColor = Color.Black;
            labelMaxSalaryValue_PYA.Location = new Point(10, 48);
            labelMaxSalaryValue_PYA.Name = "labelMaxSalaryValue_PYA";
            labelMaxSalaryValue_PYA.Size = new Size(16, 17);
            labelMaxSalaryValue_PYA.TabIndex = 1;
            labelMaxSalaryValue_PYA.Text = "0";
            labelMaxSalaryValue_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelMaxSalaryTitle_PYA
            // 
            labelMaxSalaryTitle_PYA.AutoSize = true;
            labelMaxSalaryTitle_PYA.BackColor = Color.Transparent;
            labelMaxSalaryTitle_PYA.ForeColor = Color.DimGray;
            labelMaxSalaryTitle_PYA.Location = new Point(10, 15);
            labelMaxSalaryTitle_PYA.Name = "labelMaxSalaryTitle_PYA";
            labelMaxSalaryTitle_PYA.Size = new Size(150, 17);
            labelMaxSalaryTitle_PYA.TabIndex = 0;
            labelMaxSalaryTitle_PYA.Text = "Максимальный оклад\n";
            labelMaxSalaryTitle_PYA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chartSalaryByDepartment_PYA
            // 
            chartArea1.Name = "ChartArea1";
            chartSalaryByDepartment_PYA.ChartAreas.Add(chartArea1);
            chartSalaryByDepartment_PYA.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartSalaryByDepartment_PYA.Legends.Add(legend1);
            chartSalaryByDepartment_PYA.Location = new Point(13, 167);
            chartSalaryByDepartment_PYA.Name = "chartSalaryByDepartment_PYA";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartSalaryByDepartment_PYA.Series.Add(series1);
            chartSalaryByDepartment_PYA.Size = new Size(1142, 457);
            chartSalaryByDepartment_PYA.TabIndex = 1;
            chartSalaryByDepartment_PYA.Text = "chart1";
            // 
            // FormMain_PYA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 703);
            Controls.Add(tabControlMain_PYA);
            Controls.Add(toolStripMain_PYA);
            MinimumSize = new Size(1000, 650);
            Name = "FormMain_PYA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Кадровый учёт — отдел кадров";
            toolStripMain_PYA.ResumeLayout(false);
            toolStripMain_PYA.PerformLayout();
            tabControlMain_PYA.ResumeLayout(false);
            tabPageEmployees_PYA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees_PYA).EndInit();
            panelSearchEmployees_PYA.ResumeLayout(false);
            tableLayoutPanelSearch_PYA.ResumeLayout(false);
            tableLayoutPanelSearch_PYA.PerformLayout();
            tabPageStatistics_PYA.ResumeLayout(false);
            tabPageStatistics_PYA.PerformLayout();
            tableLayoutPanelStatistics_PYA.ResumeLayout(false);
            flowLayoutPanelStatistics_PYA.ResumeLayout(false);
            panelEmployeeCount_PYA.ResumeLayout(false);
            panelEmployeeCount_PYA.PerformLayout();
            panelTotalSalary_PYA.ResumeLayout(false);
            panelTotalSalary_PYA.PerformLayout();
            panelAverageSalary_PYA.ResumeLayout(false);
            panelAverageSalary_PYA.PerformLayout();
            panelMinSalary_PYA.ResumeLayout(false);
            panelMinSalary_PYA.PerformLayout();
            panelMaxSalary_PYA.ResumeLayout(false);
            panelMaxSalary_PYA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartSalaryByDepartment_PYA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStrip toolStripMain_PYA;
        private ToolStripButton toolStripButtonAddEmployee_PYA;
        private ToolStripButton toolStripButtonDeleteEmployee_PYA;
        private TabControl tabControlMain_PYA;
        private TabPage tabPageEmployees_PYA;
        private TabPage tabPageStatistics_PYA;
        private ToolTip toolTipMain_PYA;
        private Panel panelSearchEmployees_PYA;
        private TableLayoutPanel tableLayoutPanelSearch_PYA;
        private Label labelSearchEmployee_PYA;
        private Label labelDepartmentFilter_PYA;
        private Label labelSortField_PYA;
        private Label labelSortDirection_PYA;
        private TextBox textBoxSearchEmployee_PYA;
        private ComboBox comboBoxDepartmentFilter_PYA;
        private ComboBox comboBoxSortEmployees_PYA;
        private ComboBox comboBoxSortDirection_PYA;
        private TableLayoutPanel tableLayoutPanelStatistics_PYA;
        private FlowLayoutPanel flowLayoutPanelStatistics_PYA;
        private Panel panelEmployeeCount_PYA;
        private Panel panelTotalSalary_PYA;
        private Panel panelAverageSalary_PYA;
        private Panel panelMinSalary_PYA;
        private Panel panelMaxSalary_PYA;
        private Label labelEmployeeCountTitle_PYA;
        private Label labelEmployeeCountValue_PYA;
        private Label labelTotalSalaryValue_PYA;
        private Label labelTotalSalaryTitle_PYA;
        private Label labelAverageSalaryValue_PYA;
        private Label labelAverageSalaryTitle_PYA;
        private Label labelMinSalaryValue_PYA;
        private Label labelMinSalaryTitle_PYA;
        private Label labelMaxSalaryValue_PYA;
        private Label labelMaxSalaryTitle_PYA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSalaryByDepartment_PYA;
        private DataGridView dataGridViewEmployees_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnId_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnLastName_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnFirstName_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnMiddleName_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnPosition_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnDepartment_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnPhone_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnHireDate_PYA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnSalary_PYA;
        private ToolStripDropDownButton toolStripDropDownButtonHelp_PYA;
        private ToolStripMenuItem toolStripMenuItemAboutToolbar_PYA;
    }
}
