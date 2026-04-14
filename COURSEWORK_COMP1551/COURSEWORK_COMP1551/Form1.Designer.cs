namespace COURSEWORK_COMP1551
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
            lblName = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblRole = new Label();
            lblSpecific1 = new Label();
            lblSpecific2 = new Label();
            lblSpecific3 = new Label();
            txtName = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtSpecific1 = new TextBox();
            txtSpecific2 = new TextBox();
            txtSpecific3 = new TextBox();
            cmbRole = new ComboBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnViewAll = new Button();
            btnViewRole = new Button();
            lstPersons = new ListBox();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(23, 31);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Name:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(23, 71);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(53, 20);
            lblPhone.TabIndex = 1;
            lblPhone.Text = "Phone:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(23, 111);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email:";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(23, 151);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(42, 20);
            lblRole.TabIndex = 3;
            lblRole.Text = "Role:";
            // 
            // lblSpecific1
            // 
            lblSpecific1.AutoSize = true;
            lblSpecific1.Location = new Point(23, 191);
            lblSpecific1.Name = "lblSpecific1";
            lblSpecific1.Size = new Size(76, 20);
            lblSpecific1.TabIndex = 4;
            lblSpecific1.Text = "Specific 1:";
            // 
            // lblSpecific2
            // 
            lblSpecific2.AutoSize = true;
            lblSpecific2.Location = new Point(23, 231);
            lblSpecific2.Name = "lblSpecific2";
            lblSpecific2.Size = new Size(76, 20);
            lblSpecific2.TabIndex = 5;
            lblSpecific2.Text = "Specific 2:";
            // 
            // lblSpecific3
            // 
            lblSpecific3.AutoSize = true;
            lblSpecific3.Location = new Point(23, 271);
            lblSpecific3.Name = "lblSpecific3";
            lblSpecific3.Size = new Size(76, 20);
            lblSpecific3.TabIndex = 105;
            lblSpecific3.Text = "Specific 3:";
            // 
            // txtName
            // 
            txtName.Location = new Point(182, 24);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(171, 27);
            txtName.TabIndex = 6;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(182, 64);
            txtPhone.Margin = new Padding(3, 4, 3, 4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(171, 27);
            txtPhone.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(182, 104);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(171, 27);
            txtEmail.TabIndex = 8;
            // 
            // txtSpecific1
            // 
            txtSpecific1.Location = new Point(182, 184);
            txtSpecific1.Margin = new Padding(3, 4, 3, 4);
            txtSpecific1.Name = "txtSpecific1";
            txtSpecific1.Size = new Size(171, 27);
            txtSpecific1.TabIndex = 10;
            // 
            // txtSpecific2
            // 
            txtSpecific2.Location = new Point(182, 224);
            txtSpecific2.Margin = new Padding(3, 4, 3, 4);
            txtSpecific2.Name = "txtSpecific2";
            txtSpecific2.Size = new Size(171, 27);
            txtSpecific2.TabIndex = 11;
            // 
            // txtSpecific3
            // 
            txtSpecific3.Location = new Point(182, 264);
            txtSpecific3.Margin = new Padding(3, 4, 3, 4);
            txtSpecific3.Name = "txtSpecific3";
            txtSpecific3.Size = new Size(171, 27);
            txtSpecific3.TabIndex = 106;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Teacher", "Admin", "Student" });
            cmbRole.Location = new Point(182, 144);
            cmbRole.Margin = new Padding(3, 4, 3, 4);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(171, 28);
            cmbRole.TabIndex = 9;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(53, 320);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(86, 31);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(145, 320);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(86, 31);
            btnEdit.TabIndex = 13;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(238, 320);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(86, 31);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.Location = new Point(53, 373);
            btnViewAll.Margin = new Padding(3, 4, 3, 4);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(114, 31);
            btnViewAll.TabIndex = 15;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = true;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // btnViewRole
            // 
            btnViewRole.Location = new Point(179, 373);
            btnViewRole.Margin = new Padding(3, 4, 3, 4);
            btnViewRole.Name = "btnViewRole";
            btnViewRole.Size = new Size(114, 31);
            btnViewRole.TabIndex = 16;
            btnViewRole.Text = "View by Role";
            btnViewRole.UseVisualStyleBackColor = true;
            btnViewRole.Click += btnViewRole_Click;
            // 
            // lstPersons
            // 
            lstPersons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstPersons.FormattingEnabled = true;
            lstPersons.HorizontalScrollbar = true;
            lstPersons.Location = new Point(394, 27);
            lstPersons.Margin = new Padding(3, 4, 3, 4);
            lstPersons.Name = "lstPersons";
            lstPersons.Size = new Size(703, 524);
            lstPersons.TabIndex = 17;
            lstPersons.SelectedIndexChanged += lstPersons_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1121, 600);
            Controls.Add(lstPersons);
            Controls.Add(btnViewRole);
            Controls.Add(btnViewAll);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(txtSpecific3);
            Controls.Add(lblSpecific3);
            Controls.Add(txtSpecific2);
            Controls.Add(txtSpecific1);
            Controls.Add(cmbRole);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtName);
            Controls.Add(lblSpecific2);
            Controls.Add(lblSpecific1);
            Controls.Add(lblRole);
            Controls.Add(lblEmail);
            Controls.Add(lblPhone);
            Controls.Add(lblName);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Desktop Information System";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblRole;
        private Label lblSpecific1;
        private Label lblSpecific2;
        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtSpecific1;
        private TextBox txtSpecific2;
        private ComboBox cmbRole;
        private Label lblSpecific3;
        private TextBox txtSpecific3;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnViewAll;
        private Button btnViewRole;
        private ListBox lstPersons;
    }
}
