namespace HotelsSystems.StockMovement
{
    partial class frmshowAllStockMovement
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
            اخراجتقريرToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            comSearshing = new ComboBox();
            txtSearshing = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Location = new Point(203, 261);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1575, 495);
            dataGridView1.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { اخراجتقريرToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(176, 36);
            // 
            // اخراجتقريرToolStripMenuItem
            // 
            اخراجتقريرToolStripMenuItem.Image = Properties.Resources.Exit_641;
            اخراجتقريرToolStripMenuItem.Name = "اخراجتقريرToolStripMenuItem";
            اخراجتقريرToolStripMenuItem.Size = new Size(175, 32);
            اخراجتقريرToolStripMenuItem.Text = "اخراج تقرير";
            اخراجتقريرToolStripMenuItem.Click += اخراجتقريرToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(640, 34);
            label1.Name = "label1";
            label1.Size = new Size(593, 48);
            label1.TabIndex = 1;
            label1.Text = "شاشة عرض حركات المخزون والمستهلكات";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Written_Test_512;
            pictureBox1.Location = new Point(834, 98);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(175, 122);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Image = Properties.Resources.Release_Detained_License_321;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(254, 171);
            button1.Name = "button1";
            button1.Size = new Size(204, 69);
            button1.TabIndex = 3;
            button1.Text = "اضافة مصروفات";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comSearshing
            // 
            comSearshing.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comSearshing.FormattingEnabled = true;
            comSearshing.Items.AddRange(new object[] { "اسم المنتج", "الكمية", "اسم المشرف" });
            comSearshing.Location = new Point(1446, 212);
            comSearshing.Name = "comSearshing";
            comSearshing.Size = new Size(225, 33);
            comSearshing.TabIndex = 4;
            // 
            // txtSearshing
            // 
            txtSearshing.BorderStyle = BorderStyle.FixedSingle;
            txtSearshing.Location = new Point(1197, 211);
            txtSearshing.Multiline = true;
            txtSearshing.Name = "txtSearshing";
            txtSearshing.RightToLeft = RightToLeft.Yes;
            txtSearshing.Size = new Size(221, 34);
            txtSearshing.TabIndex = 5;
            txtSearshing.TextChanged += txtSearshing_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1689, 212);
            label2.Name = "label2";
            label2.Size = new Size(49, 28);
            label2.TabIndex = 7;
            label2.Text = "بحث";
            // 
            // frmshowAllStockMovement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1821, 768);
            Controls.Add(label2);
            Controls.Add(txtSearshing);
            Controls.Add(comSearshing);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "frmshowAllStockMovement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmshowAllStockMovement";
            WindowState = FormWindowState.Maximized;
            Load += frmshowAllStockMovement_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private PictureBox pictureBox1;
        private Button button1;
        private ComboBox comSearshing;
        private TextBox txtSearshing;
        private Label label2;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem اخراجتقريرToolStripMenuItem;
    }
}