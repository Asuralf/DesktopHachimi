namespace DesktopHachimi
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private PictureBox? pictureBox;
        private ContextMenuStrip? contextMenu;
        private ToolStripMenuItem? settingsMenuItem;
        private ToolStripMenuItem? exitMenuItem;
        private NotifyIcon? notifyIcon;
        private ContextMenuStrip? trayContextMenu;
        private ToolStripMenuItem? traySettingsMenuItem;
        private ToolStripMenuItem? trayExitMenuItem;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBox = new PictureBox();
            contextMenu = new ContextMenuStrip();
            settingsMenuItem = new ToolStripMenuItem();
            exitMenuItem = new ToolStripMenuItem();
            notifyIcon = new NotifyIcon(components);
            trayContextMenu = new ContextMenuStrip();
            traySettingsMenuItem = new ToolStripMenuItem();
            trayExitMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(pictureBox)).BeginInit();
            contextMenu.SuspendLayout();
            trayContextMenu.SuspendLayout();
            SuspendLayout();

            // pictureBox
            pictureBox.Dock = System.Windows.Forms.DockStyle.None;
            pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox.ContextMenuStrip = contextMenu;
            pictureBox.MouseDown += new MouseEventHandler(pictureBox_MouseDown!);
            pictureBox.MouseMove += new MouseEventHandler(pictureBox_MouseMove!);
            pictureBox.MouseUp += new MouseEventHandler(pictureBox_MouseUp!);

            // contextMenu
            contextMenu.Items.AddRange(new ToolStripItem[] {
                settingsMenuItem!,
                exitMenuItem!
            });

            // settingsMenuItem
            settingsMenuItem.Text = "Settings";
            settingsMenuItem.Click += new EventHandler(settingsMenuItem_Click!);

            // exitMenuItem
            exitMenuItem.Text = "Exit";
            exitMenuItem.Click += new EventHandler(exitMenuItem_Click!);

            // notifyIcon
            try
            {
                var iconStream = System.Reflection.Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("DesktopHachimi.favicon.ico");
                if (iconStream != null)
                {
                    notifyIcon.Icon = new Icon(iconStream);
                }
                else
                {
                    notifyIcon.Icon = System.Drawing.SystemIcons.Application;
                }
            }
            catch
            {
                notifyIcon.Icon = System.Drawing.SystemIcons.Application;
            }
            notifyIcon.Text = "DesktopHachimi";
            notifyIcon.Visible = true;
            notifyIcon.ContextMenuStrip = trayContextMenu;
            notifyIcon.DoubleClick += new EventHandler(notifyIcon_DoubleClick);

            // traySettingsMenuItem
            traySettingsMenuItem.Text = "Settings";
            traySettingsMenuItem.Click += new EventHandler(settingsMenuItem_Click!);

            // trayExitMenuItem
            trayExitMenuItem.Text = "Exit";
            trayExitMenuItem.Click += new EventHandler(exitMenuItem_Click!);

            // trayContextMenu
            trayContextMenu.Items.AddRange(new ToolStripItem[] {
                traySettingsMenuItem!,
                trayExitMenuItem!
            });

            // MainForm
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            TopMost = true; // 置顶
            TransparencyKey = System.Drawing.Color.Fuchsia; // 启用透明（如果GIF有透明，可设为背景色）
            BackColor = System.Drawing.Color.Fuchsia;
            ShowInTaskbar = false;
            Controls.Add(pictureBox!);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new Size(100, 100); // 初始大小，加载GIF后调整

            ((System.ComponentModel.ISupportInitialize)(pictureBox)).EndInit();
            contextMenu.ResumeLayout(false);
            trayContextMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}