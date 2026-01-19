namespace HotelsSystems.Rooms
{
    partial class frmShowAllRooms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShowAllRooms));
            dataGridView1 = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            عرضالتفاصيلToolStripMenuItem = new ToolStripMenuItem();
            تعديلالبياناتToolStripMenuItem = new ToolStripMenuItem();
            اضافةمكانجديدToolStripMenuItem = new ToolStripMenuItem();
            btnAdd = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Location = new Point(236, 192);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1635, 544);
            dataGridView1.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { عرضالتفاصيلToolStripMenuItem, تعديلالبياناتToolStripMenuItem, اضافةمكانجديدToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(228, 100);
            // 
            // عرضالتفاصيلToolStripMenuItem
            // 
            عرضالتفاصيلToolStripMenuItem.Image = Properties.Resources.List_323;
            عرضالتفاصيلToolStripMenuItem.Name = "عرضالتفاصيلToolStripMenuItem";
            عرضالتفاصيلToolStripMenuItem.Size = new Size(227, 32);
            عرضالتفاصيلToolStripMenuItem.Text = "عرض التفاصيل";
            عرضالتفاصيلToolStripMenuItem.Click += عرضالتفاصيلToolStripMenuItem_Click;
            // 
            // تعديلالبياناتToolStripMenuItem
            // 
            تعديلالبياناتToolStripMenuItem.Image = Properties.Resources.edit_32;
            تعديلالبياناتToolStripMenuItem.Name = "تعديلالبياناتToolStripMenuItem";
            تعديلالبياناتToolStripMenuItem.Size = new Size(227, 32);
            تعديلالبياناتToolStripMenuItem.Text = "تعديل البيانات";
            تعديلالبياناتToolStripMenuItem.Click += تعديلالبياناتToolStripMenuItem_Click;
            // 
            // اضافةمكانجديدToolStripMenuItem
            // 
            اضافةمكانجديدToolStripMenuItem.Image = (Image)resources.GetObject("اضافةمكانجديدToolStripMenuItem.Image");
            اضافةمكانجديدToolStripMenuItem.Name = "اضافةمكانجديدToolStripMenuItem";
            اضافةمكانجديدToolStripMenuItem.Size = new Size(227, 32);
            اضافةمكانجديدToolStripMenuItem.Text = "اضافة مكان جديد";
            اضافةمكانجديدToolStripMenuItem.Click += اضافةمكانجديدToolStripMenuItem_Click;
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Image = Properties.Resources.Local_322;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(236, 104);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(208, 67);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "اضافة مكان جديد";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(996, 126);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(313, 36);
            textBox1.TabIndex = 4;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ImageAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(1578, 129);
            label1.Name = "label1";
            label1.Size = new Size(49, 28);
            label1.TabIndex = 5;
            label1.Text = "بحث";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Times New Roman", 13.8F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "رقم الغرفة", "النوع ", "المميزات", "حالة الغرفة", "الطابق" });
            comboBox1.Location = new Point(1326, 126);
            comboBox1.Name = "comboBox1";
            comboBox1.RightToLeft = RightToLeft.Yes;
            comboBox1.Size = new Size(246, 34);
            comboBox1.TabIndex = 6;
            // 
            // frmShowAllRooms
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1924, 726);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Name = "frmShowAllRooms";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "اعدادت الغرف والاماكن";
            WindowState = FormWindowState.Maximized;
            Load += frmShowAllRooms_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem عرضالتفاصيلToolStripMenuItem;
        private ToolStripMenuItem تعديلالبياناتToolStripMenuItem;
        private ToolStripMenuItem اضافةمكانجديدToolStripMenuItem;
        private Button btnAdd;
        private TextBox textBox1;
        private Label label1;
        private ComboBox comboBox1;
    }
}