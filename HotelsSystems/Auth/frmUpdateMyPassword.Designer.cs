namespace HotelsSystems.Auth
{
    partial class frmUpdateMyPassword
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUpdateMyPassword));
            label3 = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            txtpasswordNew = new TextBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            btnUpdate = new Button();
            txtemail = new TextBox();
            pictureBox3 = new PictureBox();
            label4 = new Label();
            txtChingpassword = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Image = Properties.Resources.edit_322;
            label3.ImageAlign = ContentAlignment.MiddleLeft;
            label3.Location = new Point(206, 27);
            label3.Name = "label3";
            label3.Size = new Size(239, 41);
            label3.TabIndex = 16;
            label3.Text = "تعديل كلمة المرور";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(409, 244);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(51, 34);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 15;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(489, 250);
            label2.Name = "label2";
            label2.Size = new Size(170, 28);
            label2.TabIndex = 14;
            label2.Text = "كلمة المرور الجديدة";
            // 
            // txtpasswordNew
            // 
            txtpasswordNew.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtpasswordNew.Location = new Point(105, 244);
            txtpasswordNew.Multiline = true;
            txtpasswordNew.Name = "txtpasswordNew";
            txtpasswordNew.PasswordChar = '*';
            txtpasswordNew.RightToLeft = RightToLeft.Yes;
            txtpasswordNew.Size = new Size(286, 44);
            txtpasswordNew.TabIndex = 13;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Email_32;
            pictureBox1.Location = new Point(409, 130);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(51, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(466, 130);
            label1.Name = "label1";
            label1.Size = new Size(203, 28);
            label1.TabIndex = 11;
            label1.Text = "ادخل الإيميل الخاص بك";
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Image = (Image)resources.GetObject("btnUpdate.Image");
            btnUpdate.ImageAlign = ContentAlignment.MiddleLeft;
            btnUpdate.Location = new Point(233, 417);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(158, 40);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "تعديل";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtemail
            // 
            txtemail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtemail.Location = new Point(105, 124);
            txtemail.Multiline = true;
            txtemail.Name = "txtemail";
            txtemail.RightToLeft = RightToLeft.Yes;
            txtemail.Size = new Size(286, 44);
            txtemail.TabIndex = 9;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(409, 308);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(51, 34);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 20;
            pictureBox3.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(511, 314);
            label4.Name = "label4";
            label4.Size = new Size(148, 28);
            label4.TabIndex = 19;
            label4.Text = "تاكيد كلمة المرور";
            // 
            // txtChingpassword
            // 
            txtChingpassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtChingpassword.Location = new Point(105, 308);
            txtChingpassword.Multiline = true;
            txtChingpassword.Name = "txtChingpassword";
            txtChingpassword.PasswordChar = '*';
            txtChingpassword.RightToLeft = RightToLeft.Yes;
            txtChingpassword.Size = new Size(286, 38);
            txtChingpassword.TabIndex = 18;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtemail);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtChingpassword);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtpasswordNew);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(label2);
            groupBox1.FlatStyle = FlatStyle.System;
            groupBox1.Location = new Point(560, 193);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(678, 480);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "تعديل كلمة المرور";
            // 
            // frmUpdateMyPassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1614, 652);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Name = "frmUpdateMyPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmUpdateMyPassword";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label3;
        private PictureBox pictureBox2;
        private Label label2;
        private TextBox txtpasswordNew;
        private PictureBox pictureBox1;
        private Label label1;
        private Button btnUpdate;
        private TextBox txtemail;
        private PictureBox pictureBox3;
        private Label label4;
        private TextBox txtChingpassword;
        private ErrorProvider errorProvider1;
        private GroupBox groupBox1;
    }
}