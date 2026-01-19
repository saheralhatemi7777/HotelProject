namespace HotelsSystems.InventoryManagement
{
    partial class frmShowAllitems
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShowAllitems));
            dataGridView1 = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            تعديلبياناتالمنتجToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            اضافةمنتججديدToolStripMenuItem = new ToolStripMenuItem();
            button1 = new Button();
            button2 = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            textBox1 = new TextBox();
            اخراجفاتورةToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Location = new Point(178, 197);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RightToLeft = RightToLeft.No;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1525, 565);
            dataGridView1.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { تعديلبياناتالمنتجToolStripMenuItem, toolStripMenuItem1, اضافةمنتججديدToolStripMenuItem, اخراجفاتورةToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(215, 160);
            // 
            // تعديلبياناتالمنتجToolStripMenuItem
            // 
            تعديلبياناتالمنتجToolStripMenuItem.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            تعديلبياناتالمنتجToolStripMenuItem.Image = (Image)resources.GetObject("تعديلبياناتالمنتجToolStripMenuItem.Image");
            تعديلبياناتالمنتجToolStripMenuItem.Name = "تعديلبياناتالمنتجToolStripMenuItem";
            تعديلبياناتالمنتجToolStripMenuItem.Size = new Size(214, 32);
            تعديلبياناتالمنتجToolStripMenuItem.Text = "تعديل بيانات المنتج";
            تعديلبياناتالمنتجToolStripMenuItem.Click += تعديلبياناتالمنتجToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Image = Properties.Resources.Delete_32_21;
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(214, 32);
            toolStripMenuItem1.Text = "حذف العنصر";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click_1;
            // 
            // اضافةمنتججديدToolStripMenuItem
            // 
            اضافةمنتججديدToolStripMenuItem.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            اضافةمنتججديدToolStripMenuItem.Image = Properties.Resources.Detain_32;
            اضافةمنتججديدToolStripMenuItem.Name = "اضافةمنتججديدToolStripMenuItem";
            اضافةمنتججديدToolStripMenuItem.Size = new Size(214, 32);
            اضافةمنتججديدToolStripMenuItem.Text = "اضافة منتج جديد";
            اضافةمنتججديدToolStripMenuItem.Click += اضافةمنتججديدToolStripMenuItem_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(250, 119);
            button1.Name = "button1";
            button1.RightToLeft = RightToLeft.No;
            button1.Size = new Size(217, 56);
            button1.TabIndex = 1;
            button1.Text = "اضافة منتجات ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Image = Properties.Resources.Close_321;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(1576, 794);
            button2.Name = "button2";
            button2.Size = new Size(155, 49);
            button2.TabIndex = 2;
            button2.Text = "اغلاق";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "اسم المنتج", "عدد الوحدات", "سعر الوحدة " });
            comboBox1.Location = new Point(1429, 119);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(219, 36);
            comboBox1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(1654, 127);
            label1.Name = "label1";
            label1.Size = new Size(49, 28);
            label1.TabIndex = 4;
            label1.Text = "بحث";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(1161, 119);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(262, 36);
            textBox1.TabIndex = 5;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // اخراجفاتورةToolStripMenuItem
            // 
            اخراجفاتورةToolStripMenuItem.Image = Properties.Resources.Exit_641;
            اخراجفاتورةToolStripMenuItem.Name = "اخراجفاتورةToolStripMenuItem";
            اخراجفاتورةToolStripMenuItem.Size = new Size(214, 32);
            اخراجفاتورةToolStripMenuItem.Text = "اخراج فاتورة";
            اخراجفاتورةToolStripMenuItem.Click += اخراجفاتورةToolStripMenuItem_Click;
            // 
            // frmShowAllitems
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1759, 855);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "frmShowAllitems";
            RightToLeft = RightToLeft.Yes;
            Text = "frmShowAllInventoryManagement";
            WindowState = FormWindowState.Maximized;
            Load += frmShowAllitems_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private Button button2;
        private ComboBox comboBox1;
        private Label label1;
        private TextBox textBox1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem تعديلبياناتالمنتجToolStripMenuItem;
        private ToolStripMenuItem اضافةمنتججديدToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem اخراجفاتورةToolStripMenuItem;
    }
}