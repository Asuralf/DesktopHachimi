using System;
using System.Windows.Forms;

namespace DesktopHachimi
{
    public partial class SettingsForm : Form
    {
        public string SelectedPath { get; private set; }

        public SettingsForm(string currentPath)
        {
            InitializeComponent();
            SelectedPath = currentPath;

            // 设置初始位置为屏幕中心
            var screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            var screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point((screenWidth - this.Width) / 2, (screenHeight - this.Height) / 2);
        }

        private void selectGifButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "GIF Files (*.gif)|*.gif";
                openFileDialog.Title = "选择GIF文件";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    SelectedPath = openFileDialog.FileName;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}