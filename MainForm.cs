using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DesktopHachimi
{
    public partial class MainForm : Form
    {
        private const string ConfigFile = "config.txt";
        private string gifPath = "maodie.gif"; // 默认路径，替换为您的默认GIF路径

        public MainForm()
        {
            InitializeComponent();

            // 设置初始位置为屏幕右下角
            var screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            var screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(screenWidth - 150, screenHeight - 150);

            // 加载配置
            if (File.Exists(ConfigFile))
            {
                gifPath = File.ReadAllText(ConfigFile).Trim();
            }

            LoadGif();
        }

        private void LoadGif()
        {
            if (File.Exists(gifPath))
            {
                pictureBox.Image = Image.FromFile(gifPath);
                this.Size = pictureBox.Image.Size; // 窗口大小跟随GIF
            }
            else
            {
                MessageBox.Show("GIF文件不存在，使用默认或设置新路径。");
            }
        }

        private void settingsMenuItem_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm(gifPath))
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    gifPath = settingsForm.SelectedPath;
                    File.WriteAllText(ConfigFile, gifPath);
                    LoadGif();
                }
            }
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private Point mouseOffset;
        private bool isMouseDown = false;

        // 在pictureBox_MouseDown
        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseOffset = new Point(-e.X, -e.Y);
                isMouseDown = true;
            }
        }

        // 在pictureBox_MouseMove
        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouseOffset.X, mouseOffset.Y);
                Location = mousePos;
            }
        }

        // 在pictureBox_MouseUp
        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
        }
    }
}