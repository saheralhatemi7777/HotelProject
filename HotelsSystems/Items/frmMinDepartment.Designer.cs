namespace HotelsSystems.Items
{
    partial class frmMinDepartment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMinDepartment));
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
            menuStrip1.Size = new Size(1494, 84);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "الغرف";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Font = new Font("Times New Roman", 13.8F);
            toolStripMenuItem1.Image = (Image)resources.GetObject("toolStripMenuItem1.Image");
            toolStripMenuItem1.ImageScaling = ToolStripItemImageScaling.None;
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(202, 62);
            toolStripMenuItem1.Text = "عرض المخزون المتوفر";
            toolStripMenuItem1.TextImageRelation = TextImageRelation.ImageAboveText;
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // الحجوزاتالسابقةToolStripMenuItem
            // 
            الحجوزاتالسابقةToolStripMenuItem.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            الحجوزاتالسابقةToolStripMenuItem.Image = (Image)resources.GetObject("الحجوزاتالسابقةToolStripMenuItem.Image");
            الحجوزاتالسابقةToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            الحجوزاتالسابقةToolStripMenuItem.Name = "الحجوزاتالسابقةToolStripMenuItem";
            الحجوزاتالسابقةToolStripMenuItem.Size = new Size(184, 62);
            الحجوزاتالسابقةToolStripMenuItem.Text = "بيان حركات المخزون";
            الحجوزاتالسابقةToolStripMenuItem.TextAlign = ContentAlignment.MiddleRight;
            الحجوزاتالسابقةToolStripMenuItem.TextImageRelation = TextImageRelation.ImageAboveText;
            الحجوزاتالسابقةToolStripMenuItem.Click += الحجوزاتالسابقةToolStripMenuItem_Click;
            // 
            // frmMinDepartment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1494, 450);
            Controls.Add(menuStrip1);
            Name = "frmMinDepartment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMin";
            WindowState = FormWindowState.Maximized;
            Load += frmMinDepartment_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem الحجوزاتالسابقةToolStripMenuItem;
    }
}