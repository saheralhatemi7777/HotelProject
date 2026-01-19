namespace HotelsSystems.Auth
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            txtemail = new TextBox();
            LogIn = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            txtpassword = new TextBox();
            label3 = new Label();
            error = new ErrorProvider(components);
            linkLabel1 = new LinkLabel();
            linkLabel2 = new LinkLabel();
            linkLabel3 = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)error).BeginInit();
            SuspendLayout();
            // 
            // txtemail
            // 
            txtemail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtemail.Location = new Point(83, 152);
            txtemail.Multiline = true;
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(286, 44);
            txtemail.TabIndex = 0;
            txtemail.Text = "sa@gmail.com";
            // 
            // LogIn
            // 
            LogIn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LogIn.Image = Properties.Resources.sign_in_321;
            LogIn.ImageAlign = ContentAlignment.MiddleLeft;
            LogIn.Location = new Point(151, 354);
            LogIn.Name = "LogIn";
            LogIn.Size = new Size(175, 52);
            LogIn.TabIndex = 1;
            LogIn.Text = "دخول";
            LogIn.UseVisualStyleBackColor = true;
            LogIn.Click += LogIn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(460, 150);
            label1.Name = "label1";
            label1.Size = new Size(68, 28);
            label1.TabIndex = 2;
            label1.Text = "الإيميل";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Email_32;
            pictureBox1.Location = new Point(375, 152);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(51, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(375, 253);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(51, 34);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(432, 253);
            label2.Name = "label2";
            label2.Size = new Size(104, 28);
            label2.TabIndex = 5;
            label2.Text = "كلمة المرور";
            // 
            // txtpassword
            // 
            txtpassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtpassword.Location = new Point(83, 243);
            txtpassword.Multiline = true;
            txtpassword.Name = "txtpassword";
            txtpassword.ScrollBars = ScrollBars.Horizontal;
            txtpassword.Size = new Size(286, 44);
            txtpassword.TabIndex = 4;
            txtpassword.Text = "111111";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(166, 44);
            label3.Name = "label3";
            label3.Size = new Size(193, 43);
            label3.TabIndex = 7;
            label3.Text = "تسجيل الدخول";
            // 
            // error
            // 
            error.ContainerControl = this;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Cursor = Cursors.Hand;
            linkLabel1.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabel1.Location = new Point(177, 433);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(129, 27);
            linkLabel1.TabIndex = 8;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "نسيت كلمة المرور";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.Cursor = Cursors.Hand;
            linkLabel2.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabel2.Location = new Point(132, 482);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(237, 27);
            linkLabel2.TabIndex = 9;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "انشاء مستخدم جديد واجهة تجريبية ";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // linkLabel3
            // 
            linkLabel3.AutoSize = true;
            linkLabel3.Cursor = Cursors.Hand;
            linkLabel3.Font = new Font("Segoe UI Emoji", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabel3.ForeColor = Color.Red;
            linkLabel3.LinkColor = Color.Red;
            linkLabel3.Location = new Point(357, 456);
            linkLabel3.Name = "linkLabel3";
            linkLabel3.Size = new Size(171, 17);
            linkLabel3.TabIndex = 10;
            linkLabel3.TabStop = true;
            linkLabel3.Text = "ملاحظة  انشاء مستخدم للتجربة فقط";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(542, 527);
            Controls.Add(linkLabel3);
            Controls.Add(linkLabel2);
            Controls.Add(linkLabel1);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(txtpassword);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(LogIn);
            Controls.Add(txtemail);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLogin";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)error).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtemail;
        private Button LogIn;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label2;
        private TextBox txtpassword;
        private Label label3;
        private ErrorProvider error;
        private LinkLabel linkLabel1;
        private LinkLabel linkLabel2;
        private LinkLabel linkLabel3;
    }
}