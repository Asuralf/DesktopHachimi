using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DesktopHachimi
{
    public partial class MainForm : Form
    {
        private const string ConfigFile = "config.txt";
        private string gifPath = "maodie.gif";
        private double sizeScale = 1.0;

        public MainForm()
        {
            InitializeComponent();

            // Set initial position to bottom right corner of screen
            var screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            var screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(screenWidth - 150, screenHeight - 150);

            // Load configuration
            LoadConfig();
            LoadGif();
        }

        private void LoadConfig()
        {
            if (File.Exists(ConfigFile))
            {
                var lines = File.ReadAllLines(ConfigFile);
                if (lines.Length > 0)
                {
                    gifPath = lines[0].Trim();
                }
                if (lines.Length > 1 && double.TryParse(lines[1].Trim(), out double size))
                {
                    sizeScale = Math.Max(0.5, Math.Min(3.0, size));
                }
            }
        }

        private void SaveConfig()
        {
            var configLines = new[] { gifPath, sizeScale.ToString("F1") };
            File.WriteAllLines(ConfigFile, configLines);
        }

        private void LoadGif()
        {
            if (File.Exists(gifPath))
            {
                // Dispose previous image if exists
                if (pictureBox.Image != null)
                {
                    pictureBox.Image.Dispose();
                }

                // Load GIF directly to preserve animation
                var gifImage = Image.FromFile(gifPath);
                pictureBox.Image = gifImage;
                pictureBox.Location = new Point(0, 0);

                // Apply size scaling
                int newWidth = (int)(gifImage.Width * sizeScale);
                int newHeight = (int)(gifImage.Height * sizeScale);
                pictureBox.Size = new Size(newWidth, newHeight);
                this.ClientSize = new Size(newWidth, newHeight);
            }
            else
            {
                MessageBox.Show("GIF file not found. Please set a valid path in Settings.");
            }
        }

        private void settingsMenuItem_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm(gifPath, sizeScale))
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    gifPath = settingsForm.SelectedPath;
                    sizeScale = settingsForm.SizeScale;

                    SaveConfig();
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

        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseOffset = new Point(-e.X, -e.Y);
                isMouseDown = true;
            }
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouseOffset.X, mouseOffset.Y);
                Location = mousePos;
            }
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
        }
    }
}