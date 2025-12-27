namespace DesktopHachimi
{
    partial class MainForm
    {
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.ContextMenuStrip contextMenu;
        private System.Windows.Forms.ToolStripMenuItem settingsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitMenuItem;

        private void InitializeComponent()
        {
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.contextMenu = new System.Windows.Forms.ContextMenuStrip();
            this.settingsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.contextMenu.SuspendLayout();
            this.SuspendLayout();

            // pictureBox
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.None;
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.ContextMenuStrip = this.contextMenu;
            this.pictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseDown);
            this.pictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseMove);
            this.pictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseUp);

            // contextMenu
            this.contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.settingsMenuItem,
                this.exitMenuItem
            });

            // settingsMenuItem
            this.settingsMenuItem.Text = "Settings";
            this.settingsMenuItem.Click += new System.EventHandler(this.settingsMenuItem_Click);

            // exitMenuItem
            this.exitMenuItem.Text = "Exit";
            this.exitMenuItem.Click += new System.EventHandler(this.exitMenuItem_Click);

            // MainForm
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.TopMost = true; // 置顶
            this.TransparencyKey = System.Drawing.Color.Fuchsia; // 启用透明（如果GIF有透明，可设为背景色）
            this.BackColor = System.Drawing.Color.Fuchsia;
            this.Controls.Add(this.pictureBox);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(100, 100); // 初始大小，加载GIF后调整

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.contextMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}