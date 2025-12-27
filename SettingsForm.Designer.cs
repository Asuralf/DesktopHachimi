namespace DesktopHachimi
{
    partial class SettingsForm
    {
        private System.Windows.Forms.Button selectGifButton;

        private void InitializeComponent()
        {
            this.selectGifButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // selectGifButton
            this.selectGifButton.Text = "选择GIF路径";
            this.selectGifButton.Location = new System.Drawing.Point(20, 20);
            this.selectGifButton.Click += new System.EventHandler(this.selectGifButton_Click);

            // SettingsForm
            this.Text = "设置";
            this.ClientSize = new System.Drawing.Size(200, 100);
            this.Controls.Add(this.selectGifButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.ResumeLayout(false);
        }
    }
}