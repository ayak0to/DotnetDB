namespace DotnetDB
{
    partial class Form1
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
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnSearch = new Button();
            txtFullName = new TextBox();
            txtSearch = new TextBox();
            btnReportGrades = new Button();
            btnReportGroups = new Button();
            dtpBirthDate = new DateTimePicker();
            lbl1 = new Label();
            lbl4 = new Label();
            cmbGroups = new ComboBox();
            lbl2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(102, 21);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(444, 368);
            dataGridView1.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 21);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(552, 21);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(102, 394);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(100, 23);
            txtFullName.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(552, 50);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(75, 23);
            txtSearch.TabIndex = 3;
            // 
            // btnReportGrades
            // 
            btnReportGrades.Location = new Point(12, 50);
            btnReportGrades.Name = "btnReportGrades";
            btnReportGrades.Size = new Size(75, 39);
            btnReportGrades.TabIndex = 2;
            btnReportGrades.Text = "Grades report";
            btnReportGrades.UseVisualStyleBackColor = true;
            btnReportGrades.Click += btnReportGrades_Click;
            // 
            // btnReportGroups
            // 
            btnReportGroups.Location = new Point(12, 95);
            btnReportGroups.Name = "btnReportGroups";
            btnReportGroups.Size = new Size(75, 38);
            btnReportGroups.TabIndex = 2;
            btnReportGroups.Text = "Groups report";
            btnReportGroups.UseVisualStyleBackColor = true;
            btnReportGroups.Click += btnReportGroups_Click;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Location = new Point(346, 394);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(200, 23);
            dtpBirthDate.TabIndex = 4;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(103, 424);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(59, 15);
            lbl1.TabIndex = 5;
            lbl1.Text = "Full name";
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(346, 424);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(55, 15);
            lbl4.TabIndex = 5;
            lbl4.Text = "Birthdate";
            // 
            // cmbGroups
            // 
            cmbGroups.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroups.FormattingEnabled = true;
            cmbGroups.Location = new Point(210, 395);
            cmbGroups.Name = "cmbGroups";
            cmbGroups.Size = new Size(121, 23);
            cmbGroups.TabIndex = 6;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(210, 424);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(40, 15);
            lbl2.TabIndex = 5;
            lbl2.Text = "Group";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 536);
            Controls.Add(cmbGroups);
            Controls.Add(lbl2);
            Controls.Add(lbl4);
            Controls.Add(lbl1);
            Controls.Add(dtpBirthDate);
            Controls.Add(txtSearch);
            Controls.Add(txtFullName);
            Controls.Add(btnReportGroups);
            Controls.Add(btnReportGrades);
            Controls.Add(btnSearch);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnSearch;
        private TextBox txtFullName;
        private TextBox txtSearch;
        private Button btnReportGrades;
        private Button btnReportGroups;
        private DateTimePicker dtpBirthDate;
        private Label lbl1;
        private Label lbl4;
        private ComboBox cmbGroups;
        private Label lbl2;
    }
}
