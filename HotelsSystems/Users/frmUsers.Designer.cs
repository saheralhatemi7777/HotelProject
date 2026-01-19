namespace HotelsSystem.Users
{
    partial class frmUsers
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
            تعديلبياناتالمستخدمToolStripMenuItem = new ToolStripMenuItem();
            حذفبياناتالمستخدمToolStripMenuItem = new ToolStripMenuItem();
            عرضالبياناتToolStripMenuItem = new ToolStripMenuItem();
            اضافةمستخدمجديدToolStripMenuItem = new ToolStripMenuItem();
            txtsearsh = new TextBox();
            button1 = new Button();
            comboBox2 = new ComboBox();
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
            dataGridView1.Location = new Point(76, 340);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1704, 633);
            dataGridView1.TabIndex = 2;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.BackColor = SystemColors.ButtonHighlight;
            contextMenuStrip1.Font = new Font("Segoe UI Emoji", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { تعديلبياناتالمستخدمToolStripMenuItem, حذفبياناتالمستخدمToolStripMenuItem, عرضالبياناتToolStripMenuItem, اضافةمستخدمجديدToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.RightToLeft = RightToLeft.Yes;
            contextMenuStrip1.Size = new Size(210, 116);
            // 
            // تعديلبياناتالمستخدمToolStripMenuItem
            // 
            تعديلبياناتالمستخدمToolStripMenuItem.Image = HotelsSystems.Properties.Resources.Edit_User_32;
            تعديلبياناتالمستخدمToolStripMenuItem.Name = "تعديلبياناتالمستخدمToolStripMenuItem";
            تعديلبياناتالمستخدمToolStripMenuItem.Size = new Size(209, 28);
            تعديلبياناتالمستخدمToolStripMenuItem.Text = "تعديل بيانات المستخدم";
            تعديلبياناتالمستخدمToolStripMenuItem.Click += تعديلبياناتالمستخدمToolStripMenuItem_Click;
            // 
            // حذفبياناتالمستخدمToolStripMenuItem
            // 
            حذفبياناتالمستخدمToolStripMenuItem.Image = HotelsSystems.Properties.Resources.Delete_32;
            حذفبياناتالمستخدمToolStripMenuItem.Name = "حذفبياناتالمستخدمToolStripMenuItem";
            حذفبياناتالمستخدمToolStripMenuItem.Size = new Size(209, 28);
            حذفبياناتالمستخدمToolStripMenuItem.Text = "حذف بيانات المستخدم";
            حذفبياناتالمستخدمToolStripMenuItem.Click += حذفبياناتالمستخدمToolStripMenuItem_Click_1;
            // 
            // عرضالبياناتToolStripMenuItem
            // 
            عرضالبياناتToolStripMenuItem.Image = HotelsSystems.Properties.Resources.PersonDetails_32;
            عرضالبياناتToolStripMenuItem.Name = "عرضالبياناتToolStripMenuItem";
            عرضالبياناتToolStripMenuItem.Size = new Size(209, 28);
            عرضالبياناتToolStripMenuItem.Text = "عرض البيانات";
            عرضالبياناتToolStripMenuItem.Click += عرضالبياناتToolStripMenuItem_Click;
            // 
            // اضافةمستخدمجديدToolStripMenuItem
            // 
            اضافةمستخدمجديدToolStripMenuItem.Image = HotelsSystems.Properties.Resources.Add_Person_40;
            اضافةمستخدمجديدToolStripMenuItem.Name = "اضافةمستخدمجديدToolStripMenuItem";
            اضافةمستخدمجديدToolStripMenuItem.Size = new Size(209, 28);
            اضافةمستخدمجديدToolStripMenuItem.Text = "اضافة مستخدم جديد";
            اضافةمستخدمجديدToolStripMenuItem.Click += اضافةمستخدمجديدToolStripMenuItem_Click;
            // 
            // txtsearsh
            // 
            txtsearsh.BorderStyle = BorderStyle.FixedSingle;
            txtsearsh.Location = new Point(1033, 276);
            txtsearsh.Multiline = true;
            txtsearsh.Name = "txtsearsh";
            txtsearsh.RightToLeft = RightToLeft.Yes;
            txtsearsh.Size = new Size(297, 34);
            txtsearsh.TabIndex = 4;
            txtsearsh.TextChanged += txtsearsh_TextChanged;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Image = HotelsSystems.Properties.Resources.Add_Person_40;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(298, 261);
            button1.Name = "button1";
            button1.Size = new Size(248, 67);
            button1.TabIndex = 6;
            button1.Text = "اضافة مستخدم";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "الاسم", "اللقب", "الهاتف", "العنوان", "الدور" });
            comboBox2.Location = new Point(1347, 276);
            comboBox2.Name = "comboBox2";
            comboBox2.RightToLeft = RightToLeft.Yes;
            comboBox2.Size = new Size(233, 33);
            comboBox2.TabIndex = 8;
            // 
            // frmUsers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1924, 1055);
            Controls.Add(comboBox2);
            Controls.Add(button1);
            Controls.Add(txtsearsh);
            Controls.Add(dataGridView1);
            Name = "frmUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmUsers";
            WindowState = FormWindowState.Maximized;
            Load += frmUsers_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem تعديلبياناتالمستخدمToolStripMenuItem;
        private ToolStripMenuItem حذفبياناتالمستخدمToolStripMenuItem;
        private ToolStripMenuItem عرضالبياناتToolStripMenuItem;
        private ToolStripMenuItem اضافةمستخدمجديدToolStripMenuItem;
        private ComboBox comboBox1;
        private TextBox txtsearsh;
        private Label label1;
        private Button button1;
        private ComboBox comboBox2;
    }
}