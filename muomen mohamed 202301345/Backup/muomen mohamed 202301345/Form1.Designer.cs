namespace muomen_mohamed_202301345
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvStudents = new DataGridView();
            lblId = new Label();
            txtStudentId = new TextBox();
            lblName = new Label();
            txtStudentName = new TextBox();
            lblMajor = new Label();
            txtMajor = new TextBox();
            lblDate = new Label();
            dtpEnrollmentDate = new DateTimePicker();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(300, 20);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(480, 400);
            dgvStudents.TabIndex = 0;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 30);
            lblId.Name = "lblId";
            lblId.Size = new Size(82, 20);
            lblId.TabIndex = 11;
            lblId.Text = "Student ID:";
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(120, 27);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(150, 27);
            txtStudentId.TabIndex = 10;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 70);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 9;
            lblName.Text = "Name:";
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(120, 67);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(150, 27);
            txtStudentName.TabIndex = 8;
            // 
            // lblMajor
            // 
            lblMajor.AutoSize = true;
            lblMajor.Location = new Point(20, 110);
            lblMajor.Name = "lblMajor";
            lblMajor.Size = new Size(51, 20);
            lblMajor.TabIndex = 7;
            lblMajor.Text = "Major:";
            // 
            // txtMajor
            // 
            txtMajor.Location = new Point(120, 107);
            txtMajor.Name = "txtMajor";
            txtMajor.Size = new Size(150, 27);
            txtMajor.TabIndex = 6;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(20, 150);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(84, 20);
            lblDate.TabIndex = 5;
            lblDate.Text = "Enrollment:";
            // 
            // dtpEnrollmentDate
            // 
            dtpEnrollmentDate.Format = DateTimePickerFormat.Short;
            dtpEnrollmentDate.Location = new Point(120, 147);
            dtpEnrollmentDate.Name = "dtpEnrollmentDate";
            dtpEnrollmentDate.Size = new Size(150, 27);
            dtpEnrollmentDate.TabIndex = 4;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(20, 200);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(120, 30);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Insert";
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(150, 200);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 30);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(20, 250);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 30);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(150, 250);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(120, 30);
            btnLoad.TabIndex = 0;
            btnLoad.Text = "Load Data";
            btnLoad.Click += btnLoad_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoad);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(dtpEnrollmentDate);
            Controls.Add(lblDate);
            Controls.Add(txtMajor);
            Controls.Add(lblMajor);
            Controls.Add(txtStudentName);
            Controls.Add(lblName);
            Controls.Add(txtStudentId);
            Controls.Add(lblId);
            Controls.Add(dgvStudents);
            Name = "Form1";
            Text = "Student Management System";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Label lblMajor;
        private System.Windows.Forms.TextBox txtMajor;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpEnrollmentDate;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoad;
    }
}
