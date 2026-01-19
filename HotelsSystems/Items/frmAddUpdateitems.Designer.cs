namespace HotelsSystems.Items
{
    partial class frmAddUpdateitems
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddUpdateitems));
            groupBox1 = new GroupBox();
            button2 = new Button();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            label5 = new Label();
            label4 = new Label();
            txtprodactdate = new DateTimePicker();
            txtExptedDate = new DateTimePicker();
            pictureBox3 = new PictureBox();
            txtprice = new TextBox();
            pictureBox2 = new PictureBox();
            txtunit = new TextBox();
            label3 = new Label();
            label2 = new Label();
            btnSave = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            txtname = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(pictureBox4);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtprodactdate);
            groupBox1.Controls.Add(txtExptedDate);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(txtprice);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(txtunit);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(txtname);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Location = new Point(559, 154);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1070, 444);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "اضافة منتجات جديدة";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(620, 375);
            button2.Name = "button2";
            button2.Size = new Size(175, 51);
            button2.TabIndex = 17;
            button2.Text = "اغلاق";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(293, 162);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(42, 39);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(293, 76);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(42, 39);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 15;
            pictureBox5.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(333, 76);
            label5.Name = "label5";
            label5.Size = new Size(106, 28);
            label5.TabIndex = 13;
            label5.Text = "تاريخ الإنتاج";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(333, 172);
            label4.Name = "label4";
            label4.Size = new Size(112, 28);
            label4.TabIndex = 12;
            label4.Text = "تاريخ الإنتهاء";
            // 
            // txtprodactdate
            // 
            txtprodactdate.Location = new Point(37, 78);
            txtprodactdate.Name = "txtprodactdate";
            txtprodactdate.Size = new Size(250, 27);
            txtprodactdate.TabIndex = 11;
            // 
            // txtExptedDate
            // 
            txtExptedDate.Location = new Point(37, 174);
            txtExptedDate.Name = "txtExptedDate";
            txtExptedDate.Size = new Size(250, 27);
            txtExptedDate.TabIndex = 10;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(860, 193);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(42, 39);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            // 
            // txtprice
            // 
            txtprice.Location = new Point(571, 193);
            txtprice.Multiline = true;
            txtprice.Name = "txtprice";
            txtprice.Size = new Size(270, 41);
            txtprice.TabIndex = 8;
            txtprice.KeyPress += txtprice_KeyPress;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(860, 116);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(42, 39);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // txtunit
            // 
            txtunit.Location = new Point(571, 116);
            txtunit.Multiline = true;
            txtunit.Name = "txtunit";
            txtunit.Size = new Size(270, 41);
            txtunit.TabIndex = 6;
            txtunit.KeyPress += txtunit_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(920, 193);
            label3.Name = "label3";
            label3.Size = new Size(108, 28);
            label3.TabIndex = 5;
            label3.Text = "سعر الوحدة";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(912, 116);
            label2.Name = "label2";
            label2.Size = new Size(116, 28);
            label2.TabIndex = 4;
            label2.Text = "عدد الوحدات";
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.Image = Properties.Resources.Save_323;
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(814, 375);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(214, 51);
            btnSave.TabIndex = 3;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(919, 56);
            label1.Name = "label1";
            label1.Size = new Size(101, 28);
            label1.TabIndex = 2;
            label1.Text = "اسم المنتج";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Question_32;
            pictureBox1.Location = new Point(860, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // txtname
            // 
            txtname.Location = new Point(571, 48);
            txtname.Multiline = true;
            txtname.Name = "txtname";
            txtname.Size = new Size(270, 41);
            txtname.TabIndex = 0;
            // 
            // frmAddUpdateitems
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1719, 735);
            Controls.Add(groupBox1);
            Name = "frmAddUpdateitems";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmAdditems";
            WindowState = FormWindowState.Maximized;
            Load += frmAddUpdateitems_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnSave;
        private Label label1;
        private PictureBox pictureBox1;
        private TextBox txtname;
        private PictureBox pictureBox3;
        private TextBox txtprice;
        private PictureBox pictureBox2;
        private TextBox txtunit;
        private Label label3;
        private Label label2;
        private Label label5;
        private Label label4;
        private DateTimePicker txtprodactdate;
        private DateTimePicker txtExptedDate;
        private Button button2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
    }
}