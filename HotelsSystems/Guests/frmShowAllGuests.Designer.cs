namespace HotelsSystems.Guests
{
    partial class frmShowAllGuests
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
            dataGridView1 = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            تعديلبياناتالنزيلToolStripMenuItem = new ToolStripMenuItem();
            اضافةنزلاءToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            comboBox1 = new ComboBox();
            txtSearch = new TextBox();
            button1 = new Button();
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
            dataGridView1.Location = new Point(183, 243);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1666, 758);
            dataGridView1.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { تعديلبياناتالنزيلToolStripMenuItem, اضافةنزلاءToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(201, 56);
            // 
            // تعديلبياناتالنزيلToolStripMenuItem
            // 
            تعديلبياناتالنزيلToolStripMenuItem.Image = Properties.Resources.edit_321;
            تعديلبياناتالنزيلToolStripMenuItem.Name = "تعديلبياناتالنزيلToolStripMenuItem";
            تعديلبياناتالنزيلToolStripMenuItem.Size = new Size(200, 26);
            تعديلبياناتالنزيلToolStripMenuItem.Text = "تعديل بيانات النزيل";
            تعديلبياناتالنزيلToolStripMenuItem.Click += تعديلبياناتالنزيلToolStripMenuItem_Click;
            // 
            // اضافةنزلاءToolStripMenuItem
            // 
            اضافةنزلاءToolStripMenuItem.Image = Properties.Resources.People_641;
            اضافةنزلاءToolStripMenuItem.Name = "اضافةنزلاءToolStripMenuItem";
            اضافةنزلاءToolStripMenuItem.Size = new Size(200, 26);
            اضافةنزلاءToolStripMenuItem.Text = "اضافة نزلاء";
            اضافةنزلاءToolStripMenuItem.Click += اضافةنزلاءToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(1729, 151);
            label1.Name = "label1";
            label1.Size = new Size(54, 28);
            label1.TabIndex = 12;
            label1.Text = "بحث ";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "None", "اسم النزيل", "رقم الهويه", "رقم الهاتف", "اسم المشرف" });
            comboBox1.Location = new Point(1458, 151);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(244, 36);
            comboBox1.TabIndex = 11;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(1202, 151);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(238, 35);
            txtSearch.TabIndex = 10;
            txtSearch.TextAlign = HorizontalAlignment.Right;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Image = Properties.Resources.AddPerson_32;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(166, 134);
            button1.Name = "button1";
            button1.Size = new Size(251, 61);
            button1.TabIndex = 13;
            button1.Text = "اضافة نزيل جديد";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frmShowAllGuests
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1896, 1035);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(txtSearch);
            Controls.Add(dataGridView1);
            Name = "frmShowAllGuests";
            Text = "frmShowAllGuests";
            WindowState = FormWindowState.Maximized;
            Load += frmShowAllGuests_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private ComboBox comboBox1;
        private TextBox txtSearch;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem تعديلبياناتالنزيلToolStripMenuItem;
        private ToolStripMenuItem اضافةنزلاءToolStripMenuItem;
        private Button button1;
    }
}