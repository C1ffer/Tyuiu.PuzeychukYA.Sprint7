namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11
{
    partial class FormAbout_PYA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelProgramName_PYA = new Label();
            labelProgramDescription_PYA = new Label();
            SuspendLayout();
            // 
            // labelProgramName_PYA
            // 
            labelProgramName_PYA.AutoSize = true;
            labelProgramName_PYA.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Bold);
            labelProgramName_PYA.ForeColor = Color.Navy;
            labelProgramName_PYA.Location = new Point(12, 9);
            labelProgramName_PYA.Name = "labelProgramName_PYA";
            labelProgramName_PYA.Size = new Size(270, 39);
            labelProgramName_PYA.TabIndex = 0;
            labelProgramName_PYA.Text = "Кадровый учёт";
            // 
            // labelProgramDescription_PYA
            // 
            labelProgramDescription_PYA.Font = new Font("Segoe UI", 10F);
            labelProgramDescription_PYA.Location = new Point(12, 70);
            labelProgramDescription_PYA.Name = "labelProgramDescription_PYA";
            labelProgramDescription_PYA.Size = new Size(420, 210);
            labelProgramDescription_PYA.TabIndex = 1;
            labelProgramDescription_PYA.Text = "Настольное приложение для отдела кадров\n";
            // 
            // FormAbout_PYA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 303);
            Controls.Add(labelProgramDescription_PYA);
            Controls.Add(labelProgramName_PYA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(500, 350);
            Name = "FormAbout_PYA";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelProgramName_PYA;
        private Label labelProgramDescription_PYA;
    }
}