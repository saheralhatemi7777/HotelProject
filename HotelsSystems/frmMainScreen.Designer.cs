namespace HotelsSystem
{
    partial class frmMainScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainScreen));
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            الحجوزاتالسابقةToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ActiveCaption;
            menuStrip1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.GripStyle = ToolStripGripStyle.Visible;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, الحجوزاتالسابقةToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 20, 20, 2);
            menuStrip1.RenderMode = ToolStripRenderMode.System;
            menuStrip1.RightToLeft = RightToLeft.Yes;
            menuStrip1.Size = new Size(1174, 84);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "الغرف";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Font = new Font("Times New Roman", 13.8F);
            toolStripMenuItem1.Image = HotelsSystems.Properties.Resources.PassedTests_32;
            toolStripMenuItem1.ImageScaling = ToolStripItemImageScaling.None;
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(152, 62);
            toolStripMenuItem1.Text = "الحجوزات الفعالة";
            toolStripMenuItem1.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // الحجوزاتالسابقةToolStripMenuItem
            // 
            الحجوزاتالسابقةToolStripMenuItem.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            الحجوزاتالسابقةToolStripMenuItem.Image = (Image)resources.GetObject("الحجوزاتالسابقةToolStripMenuItem.Image");
            الحجوزاتالسابقةToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            الحجوزاتالسابقةToolStripMenuItem.Name = "الحجوزاتالسابقةToolStripMenuItem";
            الحجوزاتالسابقةToolStripMenuItem.Size = new Size(156, 62);
            الحجوزاتالسابقةToolStripMenuItem.Text = "الحجوزات السابقة";
            الحجوزاتالسابقةToolStripMenuItem.TextAlign = ContentAlignment.MiddleRight;
            الحجوزاتالسابقةToolStripMenuItem.TextImageRelation = TextImageRelation.ImageAboveText;
            الحجوزاتالسابقةToolStripMenuItem.Click += الحجوزاتالسابقةToolStripMenuItem_Click;
            // 
            // frmMainScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 450);
            Controls.Add(menuStrip1);
            Name = "frmMainScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMainScreen";
            WindowState = FormWindowState.Maximized;
            Load += frmMainScreen_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem الحجوزاتالسابقةToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
    }
}