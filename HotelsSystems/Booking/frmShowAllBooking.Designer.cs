namespace HotelsSystems.Booking
{
    partial class frmShowAllBooking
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
            تعطيلالحجزToolStripMenuItem = new ToolStripMenuItem();
            عرضتفاصيلالحجزToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            اخراجفاتورةToolStripMenuItem = new ToolStripMenuItem();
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
            dataGridView1.Location = new Point(73, 184);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1799, 562);
            dataGridView1.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { تعطيلالحجزToolStripMenuItem, عرضتفاصيلالحجزToolStripMenuItem, اخراجفاتورةToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(229, 128);
            // 
            // تعطيلالحجزToolStripMenuItem
            // 
            تعطيلالحجزToolStripMenuItem.Image = Properties.Resources.Delete_32_2;
            تعطيلالحجزToolStripMenuItem.Name = "تعطيلالحجزToolStripMenuItem";
            تعطيلالحجزToolStripMenuItem.Size = new Size(228, 32);
            تعطيلالحجزToolStripMenuItem.Text = "تعطيل الحجز";
            تعطيلالحجزToolStripMenuItem.Click += تعطيلالحجزToolStripMenuItem_Click;
            // 
            // عرضتفاصيلالحجزToolStripMenuItem
            // 
            عرضتفاصيلالحجزToolStripMenuItem.Image = Properties.Resources.List_321;
            عرضتفاصيلالحجزToolStripMenuItem.Name = "عرضتفاصيلالحجزToolStripMenuItem";
            عرضتفاصيلالحجزToolStripMenuItem.Size = new Size(228, 32);
            عرضتفاصيلالحجزToolStripMenuItem.Text = "عرض تفاصيل الحجز";
            عرضتفاصيلالحجزToolStripMenuItem.Click += عرضتفاصيلالحجزToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(1794, 103);
            label1.Name = "label1";
            label1.Size = new Size(54, 28);
            label1.TabIndex = 9;
            label1.Text = "بحث ";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "رقم الغرفة", "اسم العميل", "تاريخ الدخول", "تاريخ الخروج" });
            comboBox1.Location = new Point(1523, 103);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(244, 36);
            comboBox1.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(1267, 103);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(238, 35);
            textBox1.TabIndex = 7;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // اخراجفاتورةToolStripMenuItem
            // 
            اخراجفاتورةToolStripMenuItem.Image = Properties.Resources.Exit_642;
            اخراجفاتورةToolStripMenuItem.Name = "اخراجفاتورةToolStripMenuItem";
            اخراجفاتورةToolStripMenuItem.Size = new Size(228, 32);
            اخراجفاتورةToolStripMenuItem.Text = "اخراج فاتورة";
            اخراجفاتورةToolStripMenuItem.Click += اخراجفاتورةToolStripMenuItem_Click;
            // 
            // frmShowAllBooking
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1875, 771);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(dataGridView1);
            Name = "frmShowAllBooking";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmShowAllBooking";
            WindowState = FormWindowState.Maximized;
            Load += frmShowAllBooking_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem تعطيلالحجزToolStripMenuItem;
        private ToolStripMenuItem عرضتفاصيلالحجزToolStripMenuItem;
        private Label label1;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private ToolStripMenuItem اخراجفاتورةToolStripMenuItem;
    }
}