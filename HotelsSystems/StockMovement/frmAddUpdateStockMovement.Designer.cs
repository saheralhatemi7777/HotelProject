namespace HotelsSystems.StockMovement
{
    partial class frmAddUpdateStockMovement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddUpdateStockMovement));
            groupBox1 = new GroupBox();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            txtNotes = new TextBox();
            label4 = new Label();
            txtQuantityOut = new TextBox();
            label3 = new Label();
            label8 = new Label();
            comType = new ComboBox();
            groupBox2 = new GroupBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            txtSearshing = new TextBox();
            label7 = new Label();
            label1 = new Label();
            label6 = new Label();
            label2 = new Label();
            LabpriceUnit = new Label();
            pictureBox1 = new PictureBox();
            LabQuantity = new Label();
            btnSearshing = new Button();
            LabName = new Label();
            btnSave = new Button();
            btnClosed = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox7);
            groupBox1.Controls.Add(pictureBox6);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(txtNotes);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtQuantityOut);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(comType);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Location = new Point(716, 56);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1042, 502);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "اضافة بيانات حركة جديدة";
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(253, 340);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(42, 36);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 18;
            pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(880, 353);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(35, 35);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 17;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(880, 426);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(35, 35);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 16;
            pictureBox5.TabStop = false;
            // 
            // txtNotes
            // 
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Location = new Point(26, 389);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.RightToLeft = RightToLeft.Yes;
            txtNotes.Size = new Size(384, 83);
            txtNotes.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(301, 340);
            label4.Name = "label4";
            label4.Size = new Size(109, 28);
            label4.TabIndex = 14;
            label4.Text = "بيان العملية";
            // 
            // txtQuantityOut
            // 
            txtQuantityOut.BorderStyle = BorderStyle.FixedSingle;
            txtQuantityOut.Location = new Point(596, 426);
            txtQuantityOut.Multiline = true;
            txtQuantityOut.Name = "txtQuantityOut";
            txtQuantityOut.RightToLeft = RightToLeft.Yes;
            txtQuantityOut.Size = new Size(266, 37);
            txtQuantityOut.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(954, 426);
            label3.Name = "label3";
            label3.Size = new Size(63, 28);
            label3.TabIndex = 12;
            label3.Text = "الكمية";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(925, 353);
            label8.Name = "label8";
            label8.Size = new Size(106, 28);
            label8.TabIndex = 10;
            label8.Text = "نوع العملية";
            // 
            // comType
            // 
            comType.FlatStyle = FlatStyle.Popup;
            comType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comType.FormattingEnabled = true;
            comType.Items.AddRange(new object[] { "مصروفات" });
            comType.Location = new Point(596, 353);
            comType.Name = "comType";
            comType.RightToLeft = RightToLeft.Yes;
            comType.Size = new Size(266, 36);
            comType.TabIndex = 11;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox4);
            groupBox2.Controls.Add(pictureBox3);
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(txtSearshing);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(LabpriceUnit);
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Controls.Add(LabQuantity);
            groupBox2.Controls.Add(btnSearshing);
            groupBox2.Controls.Add(LabName);
            groupBox2.FlatStyle = FlatStyle.System;
            groupBox2.Location = new Point(418, 26);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(613, 273);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "بيانات المنتج";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(409, 101);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(35, 35);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(409, 223);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 35);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(409, 159);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 35);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // txtSearshing
            // 
            txtSearshing.Location = new Point(125, 21);
            txtSearshing.Multiline = true;
            txtSearshing.Name = "txtSearshing";
            txtSearshing.RightToLeft = RightToLeft.Yes;
            txtSearshing.Size = new Size(250, 37);
            txtSearshing.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(477, 223);
            label7.Name = "label7";
            label7.Size = new Size(108, 28);
            label7.TabIndex = 9;
            label7.Text = "سعر الوحدة";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(498, 23);
            label1.Name = "label1";
            label1.Size = new Size(101, 28);
            label1.TabIndex = 2;
            label1.Text = "اسم المنتج";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(450, 166);
            label6.Name = "label6";
            label6.Size = new Size(135, 28);
            label6.TabIndex = 8;
            label6.Text = "الكمية المتوفرة";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(477, 101);
            label2.Name = "label2";
            label2.Size = new Size(101, 28);
            label2.TabIndex = 3;
            label2.Text = "اسم المنتج";
            // 
            // LabpriceUnit
            // 
            LabpriceUnit.AutoSize = true;
            LabpriceUnit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabpriceUnit.Location = new Point(178, 223);
            LabpriceUnit.Name = "LabpriceUnit";
            LabpriceUnit.Size = new Size(80, 28);
            LabpriceUnit.TabIndex = 7;
            LabpriceUnit.Text = "{///////}";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(381, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // LabQuantity
            // 
            LabQuantity.AutoSize = true;
            LabQuantity.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabQuantity.Location = new Point(178, 166);
            LabQuantity.Name = "LabQuantity";
            LabQuantity.Size = new Size(80, 28);
            LabQuantity.TabIndex = 6;
            LabQuantity.Text = "{///////}";
            // 
            // btnSearshing
            // 
            btnSearshing.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearshing.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearshing.Location = new Point(422, 21);
            btnSearshing.Name = "btnSearshing";
            btnSearshing.Size = new Size(75, 38);
            btnSearshing.TabIndex = 1;
            btnSearshing.Text = "بحث";
            btnSearshing.UseVisualStyleBackColor = true;
            btnSearshing.Click += btnSearshing_Click;
            // 
            // LabName
            // 
            LabName.AutoSize = true;
            LabName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabName.Location = new Point(178, 101);
            LabName.Name = "LabName";
            LabName.Size = new Size(80, 28);
            LabName.TabIndex = 5;
            LabName.Text = "{///////}";
            // 
            // btnSave
            // 
            btnSave.Image = Properties.Resources.Save_324;
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(1578, 577);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(169, 37);
            btnSave.TabIndex = 0;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClosed
            // 
            btnClosed.Image = (Image)resources.GetObject("btnClosed.Image");
            btnClosed.ImageAlign = ContentAlignment.MiddleLeft;
            btnClosed.Location = new Point(1378, 577);
            btnClosed.Name = "btnClosed";
            btnClosed.Size = new Size(169, 37);
            btnClosed.TabIndex = 1;
            btnClosed.Text = "اغلاق";
            btnClosed.UseVisualStyleBackColor = true;
            btnClosed.Click += btnClosed_Click;
            // 
            // frmAddUpdateStockMovement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1793, 644);
            Controls.Add(btnClosed);
            Controls.Add(groupBox1);
            Controls.Add(btnSave);
            Name = "frmAddUpdateStockMovement";
            Text = "frmAddUpdateStockMovement";
            WindowState = FormWindowState.Maximized;
            Load += frmAddUpdateStockMovement_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtSearshing;
        private Button btnSave;
        private PictureBox pictureBox1;
        private Label label2;
        private Button btnSearshing;
        private Button btnClosed;
        private Label LabName;
        private GroupBox groupBox2;
        private Label label7;
        private Label label6;
        private Label LabpriceUnit;
        private Label LabQuantity;
        private Label label8;
        private ComboBox comType;
        private TextBox txtQuantityOut;
        private Label label3;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private TextBox txtNotes;
        private Label label4;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}