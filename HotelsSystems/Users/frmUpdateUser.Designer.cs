namespace HotelsSystems.Users
{
    partial class frmUpdateUser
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUpdateUser));
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            Employee = new RadioButton();
            Users = new RadioButton();
            Admin = new RadioButton();
            pictureBox9 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            groupEmployee = new GroupBox();
            comDepartments = new ComboBox();
            pictureBox11 = new PictureBox();
            pictureBox10 = new PictureBox();
            label9 = new Label();
            txtsalary = new TextBox();
            label8 = new Label();
            pictureBox7 = new PictureBox();
            txtemail = new TextBox();
            label6 = new Label();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            button2 = new Button();
            label5 = new Label();
            TxtAddres = new TextBox();
            label4 = new Label();
            TxtLastName = new TextBox();
            label3 = new Label();
            TxtPhoneNumber = new TextBox();
            label2 = new Label();
            piImage = new PictureBox();
            TxtName = new TextBox();
            label1 = new Label();
            linkLabel2 = new LinkLabel();
            errorProvider1 = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            groupEmployee.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)piImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonHighlight;
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(groupEmployee);
            groupBox1.Controls.Add(pictureBox7);
            groupBox1.Controls.Add(txtemail);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(pictureBox4);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(TxtAddres);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(TxtLastName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(TxtPhoneNumber);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(piImage);
            groupBox1.Controls.Add(TxtName);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(linkLabel2);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1134, 539);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "اضافة مستخدم جديد";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Employee);
            groupBox2.Controls.Add(Users);
            groupBox2.Controls.Add(Admin);
            groupBox2.Controls.Add(pictureBox9);
            groupBox2.Controls.Add(pictureBox6);
            groupBox2.Controls.Add(pictureBox5);
            groupBox2.Location = new Point(52, 434);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(476, 99);
            groupBox2.TabIndex = 23;
            groupBox2.TabStop = false;
            groupBox2.Text = "الصلاحيات";
            // 
            // Employee
            // 
            Employee.AutoSize = true;
            Employee.Font = new Font("Segoe UI Emoji", 9F);
            Employee.Location = new Point(371, 43);
            Employee.Name = "Employee";
            Employee.Size = new Size(67, 24);
            Employee.TabIndex = 23;
            Employee.TabStop = true;
            Employee.Text = "موضف";
            Employee.UseVisualStyleBackColor = true;
            Employee.CheckedChanged += Employee_CheckedChanged;
            // 
            // Users
            // 
            Users.AutoSize = true;
            Users.Font = new Font("Segoe UI Emoji", 9F);
            Users.Location = new Point(92, 43);
            Users.Name = "Users";
            Users.Size = new Size(67, 24);
            Users.TabIndex = 22;
            Users.TabStop = true;
            Users.Text = "مستخدم";
            Users.UseVisualStyleBackColor = true;
            // 
            // Admin
            // 
            Admin.AutoSize = true;
            Admin.Font = new Font("Segoe UI Emoji", 9F);
            Admin.Location = new Point(234, 43);
            Admin.Name = "Admin";
            Admin.Size = new Size(64, 24);
            Admin.TabIndex = 21;
            Admin.TabStop = true;
            Admin.Text = "مشرف";
            Admin.UseVisualStyleBackColor = true;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(318, 38);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(36, 34);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 20;
            pictureBox9.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(43, 38);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(36, 34);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 18;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(192, 38);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(36, 34);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 17;
            pictureBox5.TabStop = false;
            // 
            // groupEmployee
            // 
            groupEmployee.Controls.Add(comDepartments);
            groupEmployee.Controls.Add(pictureBox11);
            groupEmployee.Controls.Add(pictureBox10);
            groupEmployee.Controls.Add(label9);
            groupEmployee.Controls.Add(txtsalary);
            groupEmployee.Controls.Add(label8);
            groupEmployee.Location = new Point(638, 300);
            groupEmployee.Name = "groupEmployee";
            groupEmployee.Size = new Size(476, 167);
            groupEmployee.TabIndex = 22;
            groupEmployee.TabStop = false;
            groupEmployee.Text = "بيانات الموضف ";
            groupEmployee.Visible = false;
            // 
            // comDepartments
            // 
            comDepartments.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comDepartments.FormattingEnabled = true;
            comDepartments.Items.AddRange(new object[] { "استقبال", "تنضيف", "مباشر", "خدمة غرف", "خدمات سياحية", "مندوب مبيعات", "مندوب مشتريات", "صندوق", "محاسب", "خدمة عملاء", "خدمة اعلانات", "اخرى" });
            comDepartments.Location = new Point(39, 37);
            comDepartments.Name = "comDepartments";
            comDepartments.Size = new Size(255, 36);
            comDepartments.TabIndex = 29;
            // 
            // pictureBox11
            // 
            pictureBox11.Image = (Image)resources.GetObject("pictureBox11.Image");
            pictureBox11.Location = new Point(330, 34);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(36, 34);
            pictureBox11.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox11.TabIndex = 25;
            pictureBox11.TabStop = false;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(331, 97);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(36, 34);
            pictureBox10.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox10.TabIndex = 28;
            pictureBox10.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(415, 37);
            label9.Name = "label9";
            label9.Size = new Size(50, 31);
            label9.TabIndex = 23;
            label9.Text = "القسم";
            // 
            // txtsalary
            // 
            txtsalary.Location = new Point(39, 96);
            txtsalary.MaxLength = 20;
            txtsalary.Multiline = true;
            txtsalary.Name = "txtsalary";
            txtsalary.Size = new Size(255, 39);
            txtsalary.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(404, 90);
            label8.Name = "label8";
            label8.Size = new Size(61, 31);
            label8.TabIndex = 26;
            label8.Text = "الاجرة";
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(464, 26);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(36, 34);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 19;
            pictureBox7.TabStop = false;
            // 
            // txtemail
            // 
            txtemail.Location = new Point(134, 26);
            txtemail.Multiline = true;
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(323, 43);
            txtemail.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(506, 38);
            label6.Name = "label6";
            label6.Size = new Size(93, 31);
            label6.TabIndex = 17;
            label6.Text = "رقم الهاتف";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(968, 251);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(36, 34);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.Male_512;
            pictureBox3.Location = new Point(968, 81);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(36, 34);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 15;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(464, 100);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(36, 34);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 14;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Male_512;
            pictureBox1.Location = new Point(968, 147);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(36, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Historic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Image = Properties.Resources.Save_32;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(942, 488);
            button2.Name = "button2";
            button2.Size = new Size(165, 45);
            button2.TabIndex = 3;
            button2.Text = "حفظ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(143, 230);
            label5.Name = "label5";
            label5.Size = new Size(144, 31);
            label5.TabIndex = 11;
            label5.Text = "الصورة الشخصيه";
            // 
            // TxtAddres
            // 
            TxtAddres.Location = new Point(143, 144);
            TxtAddres.Multiline = true;
            TxtAddres.Name = "TxtAddres";
            TxtAddres.Size = new Size(325, 76);
            TxtAddres.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(533, 103);
            label4.Name = "label4";
            label4.Size = new Size(66, 31);
            label4.TabIndex = 9;
            label4.Text = "العنوان";
            // 
            // TxtLastName
            // 
            TxtLastName.Location = new Point(638, 144);
            TxtLastName.Multiline = true;
            TxtLastName.Name = "TxtLastName";
            TxtLastName.Size = new Size(323, 43);
            TxtLastName.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(1024, 147);
            label3.Name = "label3";
            label3.Size = new Size(51, 31);
            label3.TabIndex = 7;
            label3.Text = "اللقب";
            // 
            // TxtPhoneNumber
            // 
            TxtPhoneNumber.Location = new Point(638, 251);
            TxtPhoneNumber.Multiline = true;
            TxtPhoneNumber.Name = "TxtPhoneNumber";
            TxtPhoneNumber.Size = new Size(323, 43);
            TxtPhoneNumber.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1010, 263);
            label2.Name = "label2";
            label2.Size = new Size(93, 31);
            label2.TabIndex = 5;
            label2.Text = "رقم الهاتف";
            // 
            // piImage
            // 
            piImage.BorderStyle = BorderStyle.FixedSingle;
            piImage.Location = new Point(143, 264);
            piImage.Name = "piImage";
            piImage.Size = new Size(144, 118);
            piImage.SizeMode = PictureBoxSizeMode.Zoom;
            piImage.TabIndex = 4;
            piImage.TabStop = false;
            // 
            // TxtName
            // 
            TxtName.Location = new Point(638, 81);
            TxtName.Multiline = true;
            TxtName.Name = "TxtName";
            TxtName.Size = new Size(323, 43);
            TxtName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(1010, 81);
            label1.Name = "label1";
            label1.Size = new Size(108, 31);
            label1.TabIndex = 1;
            label1.Text = "الاسم الثلاثي";
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.Location = new Point(172, 394);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(96, 20);
            linkLabel2.TabIndex = 0;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "تحميل الصورة";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmUpdateUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1157, 574);
            Controls.Add(groupBox1);
            Name = "frmUpdateUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmUpdateUser";
            Load += frmUpdateUser_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            groupEmployee.ResumeLayout(false);
            groupEmployee.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)piImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button button2;
        private Label label5;
        private TextBox TxtAddres;
        private Label label4;
        private TextBox TxtLastName;
        private Label label3;
        private TextBox TxtPhoneNumber;
        private Label label2;
        private PictureBox piImage;
        private TextBox TxtName;
        private Label label1;
        private LinkLabel linkLabel2;
        private PictureBox pictureBox7;
        private TextBox txtemail;
        private Label label6;
        private GroupBox groupEmployee;
        private ComboBox comDepartments;
        private PictureBox pictureBox11;
        private PictureBox pictureBox10;
        private Label label9;
        private TextBox txtsalary;
        private Label label8;
        private GroupBox groupBox2;
        private RadioButton Employee;
        private RadioButton Users;
        private RadioButton Admin;
        private PictureBox pictureBox9;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private ErrorProvider errorProvider1;
    }
}