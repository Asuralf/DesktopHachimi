using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace DesktopHachimi
{
    public partial class MainForm : Form
    {
        private const string ConfigFile = "config.json";
        private string gifPath = "maodie.gif";
        private double sizeScale = 1.0;

        public MainForm()
        {
            InitializeComponent();

            // Set initial position to bottom right corner of screen
            var screenWidth = Screen.PrimaryScreen!.WorkingArea.Width;
            var screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(screenWidth - 150, screenHeight - 150);

            // Load configuration
            LoadConfig();
            LoadGif();
        }

        private void LoadConfig()
        {
            if (File.Exists(ConfigFile))
            {
                try
                {
                    var json = File.ReadAllText(ConfigFile);
                    var config = JsonSerializer.Deserialize<ConfigData>(json);
                    if (config != null)
                    {
                        if (!string.IsNullOrEmpty(config.GifPath))
                        {
                            gifPath = config.GifPath;
                        }
                        if (config.SizeScale >= 0.5 && config.SizeScale <= 3.0)
                        {
                            sizeScale = config.SizeScale;
                        }
                        if (config.X.HasValue && config.Y.HasValue)
                        {
                            Location = new Point(config.X.Value, config.Y.Value);
                        }
                    }
                }
                catch
                {
                    // If config is corrupted, use defaults
                }
            }
        }

        private void SaveConfig()
        {
            var config = new ConfigData
            {
                GifPath = gifPath,
                SizeScale = sizeScale,
                X = Location.X,
                Y = Location.Y
            };
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(config, options);
            File.WriteAllText(ConfigFile, json);
        }

        private void LoadGif()
        {
            Image? gifImage = null;

            if (File.Exists(gifPath))
            {
                // Load from file path
                gifImage = Image.FromFile(gifPath);
            }
            else if (gifPath == "maodie.gif")
            {
                // Load default embedded resource
                try
                {
                    var stream = System.Reflection.Assembly.GetExecutingAssembly()
                        .GetManifestResourceStream("DesktopHachimi.maodie.gif");
                    if (stream != null)
                    {
                        gifImage = Image.FromStream(stream);
                    }
                }
                catch
                {
                    // If embedded resource fails, show error
                }
            }

            if (gifImage != null)
            {
                // Dispose previous image if exists
                if (pictureBox!.Image != null)
                {
                    pictureBox.Image.Dispose();
                }

                pictureBox.Image = gifImage;
                pictureBox.Location = new Point(0, 0);

                // Apply size scaling
                int newWidth = (int)(gifImage.Width * sizeScale);
                int newHeight = (int)(gifImage.Height * sizeScale);
                pictureBox.Size = new Size(newWidth, newHeight);
                ClientSize = new Size(newWidth, newHeight);
            }
            else
            {
                MessageBox.Show("GIF file not found. Please set a valid path in Settings.");
            }
        }

        private void settingsMenuItem_Click(object? sender, EventArgs e)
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

        private void exitMenuItem_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private Point mouseOffset;
        private bool isMouseDown = false;

        private void pictureBox_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseOffset = new Point(-e.X, -e.Y);
                isMouseDown = true;
            }
        }

        private void pictureBox_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouseOffset.X, mouseOffset.Y);
                Location = mousePos;
            }
        }

        private void pictureBox_MouseUp(object? sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                isMouseDown = false;
                SaveConfig(); // Save position after dragging
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveConfig();
            base.OnFormClosing(e);
        }

        private void notifyIcon_DoubleClick(object? sender, EventArgs e)
        {
            // Show window if hidden (for future minimize functionality)
            Show();
            WindowState = FormWindowState.Normal;
        }
    }

    public class ConfigData
    {
        public string GifPath { get; set; } = "maodie.gif";
        public double SizeScale { get; set; } = 1.0;
        public int? X { get; set; }
        public int? Y { get; set; }
    }
}