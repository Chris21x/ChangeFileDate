using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using ChangeFileDate.Services;

namespace ChangeFileDate.Forms
{
    public sealed partial class DateDialog : Form
    {
        private string _path = string.Empty;

        public DateDialog()
        {
            InitializeComponent();
        }

        internal DateDialog(string path)
            : this()
        {
            _path = path;

            Text = AppInfo.Name;

            Icon applicationIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (applicationIcon != null)
                Icon = applicationIcon;

            fileLabel.Text = Path.GetFileName(path);
            fileLabel.Text += "\r\n" + path;

            dateTimePicker.CustomFormat =
                CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern + "  HH:mm:ss";
            dateTimePicker.Value = ClampToPicker(File.GetLastWriteTime(path));

            unregisterButton.Enabled = ContextMenuService.IsRegistered();
        }

        private void NowButton_Click(object sender, EventArgs e)
        {
            dateTimePicker.Value = DateTime.Now;
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            try
            {
                File.SetLastWriteTime(_path, dateTimePicker.Value);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Das Änderungsdatum konnte nicht gesetzt werden.\r\n\r\n" + ex.Message,
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UnregisterButton_Click(object sender, EventArgs e)
        {
            try
            {
                bool removed = ContextMenuService.Unregister();
                unregisterButton.Enabled = false;

                MessageBox.Show(
                    this,
                    removed
                        ? "Der Kontextmenüeintrag wurde entfernt."
                        : "Der Kontextmenüeintrag ist nicht registriert.",
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Der Kontextmenüeintrag konnte nicht entfernt werden.\r\n\r\n" + ex.Message,
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static DateTime ClampToPicker(DateTime value)
        {
            if (value < DateTimePicker.MinimumDateTime)
                return DateTimePicker.MinimumDateTime;

            if (value > DateTimePicker.MaximumDateTime)
                return DateTimePicker.MaximumDateTime;

            return value;
        }
    }
}
