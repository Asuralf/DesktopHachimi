namespace DesktopHachimi
{
    partial class SettingsForm
    {
        private System.Windows.Forms.Button selectGifButton;
        private System.Windows.Forms.Label gifPathLabel;
        private System.Windows.Forms.Label sizeLabel;
        private System.Windows.Forms.ComboBox sizeComboBox;
        private System.Windows.Forms.Button okButton;

        private void InitializeComponent()
        {
            this.selectGifButton = new System.Windows.Forms.Button();
            this.gifPathLabel = new System.Windows.Forms.Label();
            this.sizeLabel = new System.Windows.Forms.Label();
            this.sizeComboBox = new System.Windows.Forms.ComboBox();
            this.okButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // selectGifButton
            this.selectGifButton.Text = "Select GIF";
            this.selectGifButton.Location = new System.Drawing.Point(120, 20);
            this.selectGifButton.Size = new System.Drawing.Size(100, 30);
            this.selectGifButton.Click += new System.EventHandler(this.selectGifButton_Click);

            // gifPathLabel
            this.gifPathLabel.Text = "No file selected";
            this.gifPathLabel.Location = new System.Drawing.Point(20, 55);
            this.gifPathLabel.Size = new System.Drawing.Size(210, 20);
            this.gifPathLabel.ForeColor = System.Drawing.Color.Gray;

            // sizeLabel
            this.sizeLabel.Text = "Size Scale:";
            this.sizeLabel.Location = new System.Drawing.Point(20, 90);
            this.sizeLabel.Size = new System.Drawing.Size(80, 20);

            // sizeComboBox
            this.sizeComboBox.Items.AddRange(new object[] { "0.5", "1.0", "1.5", "2.0", "2.5", "3.0" });
            this.sizeComboBox.SelectedIndex = 1; // Default to 1.0
            this.sizeComboBox.Location = new System.Drawing.Point(120, 88);
            this.sizeComboBox.Size = new System.Drawing.Size(100, 25);
            this.sizeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // okButton
            this.okButton.Text = "OK";
            this.okButton.Location = new System.Drawing.Point(120, 140);
            this.okButton.Size = new System.Drawing.Size(100, 30);
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);

            // SettingsForm
            this.Text = "Settings";
            this.ClientSize = new System.Drawing.Size(250, 190);
            this.Controls.Add(this.selectGifButton);
            this.Controls.Add(this.gifPathLabel);
            this.Controls.Add(this.sizeLabel);
            this.Controls.Add(this.sizeComboBox);
            this.Controls.Add(this.okButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}