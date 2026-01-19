namespace HotelsSystem
{
    partial class FrmMainSystem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMainSystem));
            menuStrip1 = new MenuStrip();
            Home = new ToolStripMenuItem();
            bookingesetting = new ToolStripMenuItem();
            Guets = new ToolStripMenuItem();
            InventoryManagement = new ToolStripMenuItem();
            setting = new ToolStripMenuItem();
            اعداداتالمستخدمينToolStripMenuItem = new ToolStripMenuItem();
            اعداداتالنظامToolStripMenuItem = new ToolStripMenuItem();
            jToolStripMenuItem = new ToolStripMenuItem();
            تسجيلخروجToolStripMenuItem = new ToolStripMenuItem();
            labUserName = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ActiveCaption;
            menuStrip1.Font = new Font("Tahoma", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { Home, bookingesetting, Guets, InventoryManagement, setting, jToolStripMenuItem });
            menuStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(35, 29, 52, 3);
            menuStrip1.RightToLeft = RightToLeft.Yes;
            menuStrip1.Size = new Size(1924, 97);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // Home
            // 
            Home.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Home.Image = HotelsSystems.Properties.Resources.Local_321;
            Home.ImageScaling = ToolStripItemImageScaling.None;
            Home.Name = "Home";
            Home.Size = new Size(86, 65);
            Home.Text = "الرئيسيه";
            Home.TextImageRelation = TextImageRelation.ImageAboveText;
            Home.Click += toolStripMenuItem2_Click;
            // 
            // bookingesetting
            // 
            bookingesetting.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookingesetting.Image = (Image)resources.GetObject("bookingesetting.Image");
            bookingesetting.ImageScaling = ToolStripItemImageScaling.None;
            bookingesetting.Name = "bookingesetting";
            bookingesetting.Size = new Size(143, 65);
            bookingesetting.Text = "ادارة الحجوزات";
            bookingesetting.TextImageRelation = TextImageRelation.ImageAboveText;
            bookingesetting.Click += الحجوزاتToolStripMenuItem_Click;
            // 
            // Guets
            // 
            Guets.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Guets.Image = (Image)resources.GetObject("Guets.Image");
            Guets.ImageScaling = ToolStripItemImageScaling.None;
            Guets.Name = "Guets";
            Guets.Size = new Size(118, 65);
            Guets.Text = "ادارة العملاء";
            Guets.TextImageRelation = TextImageRelation.ImageAboveText;
            Guets.Click += Guets_Click;
            // 
            // InventoryManagement
            // 
            InventoryManagement.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InventoryManagement.Image = HotelsSystems.Properties.Resources.money_32;
            InventoryManagement.ImageScaling = ToolStripItemImageScaling.None;
            InventoryManagement.Name = "InventoryManagement";
            InventoryManagement.Size = new Size(131, 65);
            InventoryManagement.Text = "ادارة المخزون";
            InventoryManagement.TextImageRelation = TextImageRelation.ImageAboveText;
            InventoryManagement.Click += InventoryManagement_Click;
            // 
            // setting
            // 
            setting.DropDownItems.AddRange(new ToolStripItem[] { اعداداتالمستخدمينToolStripMenuItem, اعداداتالنظامToolStripMenuItem });
            setting.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            setting.Image = (Image)resources.GetObject("setting.Image");
            setting.ImageScaling = ToolStripItemImageScaling.None;
            setting.Name = "setting";
            setting.Size = new Size(98, 65);
            setting.Text = "الاعدادات";
            setting.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // اعداداتالمستخدمينToolStripMenuItem
            // 
            اعداداتالمستخدمينToolStripMenuItem.Image = HotelsSystems.Properties.Resources.Users_2_64;
            اعداداتالمستخدمينToolStripMenuItem.Name = "اعداداتالمستخدمينToolStripMenuItem";
            اعداداتالمستخدمينToolStripMenuItem.Size = new Size(224, 30);
            اعداداتالمستخدمينToolStripMenuItem.Text = "ادارة المستخدمين";
            اعداداتالمستخدمينToolStripMenuItem.Click += اعداداتالمستخدمينToolStripMenuItem_Click_1;
            // 
            // اعداداتالنظامToolStripMenuItem
            // 
            اعداداتالنظامToolStripMenuItem.Image = HotelsSystems.Properties.Resources.Local_324;
            اعداداتالنظامToolStripMenuItem.Name = "اعداداتالنظامToolStripMenuItem";
            اعداداتالنظامToolStripMenuItem.Size = new Size(224, 30);
            اعداداتالنظامToolStripMenuItem.Text = "ادارة الغرف";
            اعداداتالنظامToolStripMenuItem.Click += اعداداتالنظامToolStripMenuItem_Click;
            // 
            // jToolStripMenuItem
            // 
            jToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { تسجيلخروجToolStripMenuItem });
            jToolStripMenuItem.Font = new Font("Microsoft Sans Serif", 13.8F);
            jToolStripMenuItem.Image = HotelsSystems.Properties.Resources.sign_out_32__2;
            jToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            jToolStripMenuItem.Name = "jToolStripMenuItem";
            jToolStripMenuItem.Size = new Size(126, 65);
            jToolStripMenuItem.Text = "تسجيل خروج";
            jToolStripMenuItem.TextImageRelation = TextImageRelation.ImageAboveText;
            jToolStripMenuItem.Click += jToolStripMenuItem_Click;
            // 
            // تسجيلخروجToolStripMenuItem
            // 
            تسجيلخروجToolStripMenuItem.Name = "تسجيلخروجToolStripMenuItem";
            تسجيلخروجToolStripMenuItem.Size = new Size(199, 34);
            تسجيلخروجToolStripMenuItem.Text = "تسجيل خروج";
            // 
            // labUserName
            // 
            labUserName.AutoSize = true;
            labUserName.Location = new Point(54, 760);
            labUserName.Margin = new Padding(5, 0, 5, 0);
            labUserName.Name = "labUserName";
            labUserName.Size = new Size(0, 29);
            labUserName.TabIndex = 1;
            // 
            // FrmMainSystem
            // 
            AutoScaleDimensions = new SizeF(14F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HighlightText;
            ClientSize = new Size(1924, 834);
            Controls.Add(labUserName);
            Controls.Add(menuStrip1);
            Font = new Font("Microsoft Sans Serif", 13.8F);
            Margin = new Padding(5, 4, 5, 4);
            Name = "FrmMainSystem";
            SizeGripStyle = SizeGripStyle.Show;
            Text = "FrmMainSystem";
            WindowState = FormWindowState.Maximized;
            Load += FrmMainSystem_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem bookingesetting;
        private ToolStripMenuItem Guets;
        private ToolStripMenuItem InventoryManagement;
        private ToolStripMenuItem setting;
        private ToolStripMenuItem اعداداتالمستخدمينToolStripMenuItem;
        private ToolStripMenuItem اعداداتالنظامToolStripMenuItem;
        private ToolStripMenuItem Home;
        private Label labUserName;
        private ToolStripMenuItem jToolStripMenuItem;
        private ToolStripMenuItem تسجيلخروجToolStripMenuItem;
    }
}