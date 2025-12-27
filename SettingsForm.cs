using System;
using System.Globalization;
using System.Windows.Forms;

namespace DesktopHachimi
{
    public partial class SettingsForm : Form
    {
        public string SelectedPath { get; private set; }
        public double SizeScale { get; private set; }

        public SettingsForm(string currentPath, double currentSizeScale)
        {
            InitializeComponent();
            SelectedPath = currentPath;
            SizeScale = currentSizeScale;

            // Set current size scale value
            int sizeIndex = SizeScale switch
            {
                0.5 => 0,
                1.0 => 1,
                1.5 => 2,
                2.0 => 3,
                2.5 => 4,
                3.0 => 5,
                _ => 1
            };
            sizeComboBox.SelectedIndex = sizeIndex;

            // Display current GIF file name
            UpdateGifPathLabel();

            // Set initial position to screen center
            var screenWidth = Screen.PrimaryScreen!.WorkingArea.Width;
            var screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            StartPosition = FormStartPosition.Manual;
            Location = new Point((screenWidth - Width) / 2, (screenHeight - Height) / 2);
        }

        private void UpdateGifPathLabel()
        {
            if (!string.IsNullOrEmpty(SelectedPath))
            {
                var fileName = System.IO.Path.GetFileName(SelectedPath);
                gifPathLabel.Text = fileName;
                gifPathLabel.ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                gifPathLabel.Text = "No file selected";
                gifPathLabel.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void selectGifButton_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "GIF Files (*.gif)|*.gif";
                openFileDialog.Title = "Select GIF File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    SelectedPath = openFileDialog.FileName;
                    UpdateGifPathLabel();
                }
            }
        }

        private void okButton_Click(object? sender, EventArgs e)
        {
            // Parse size scale
            if (double.TryParse(sizeComboBox.SelectedItem?.ToString(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double size))
            {
                SizeScale = size;
            }
            else
            {
                SizeScale = 1.0;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}