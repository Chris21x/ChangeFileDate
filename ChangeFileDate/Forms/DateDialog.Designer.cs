using System.Drawing;
using System.Windows.Forms;

namespace ChangeFileDate.Forms
{
    partial class DateDialog
    {
        private System.ComponentModel.IContainer components = null;
        private Label fileLabel;
        private Label hintLabel;
        private DateTimePicker dateTimePicker;
        private Button nowButton;
        private Button unregisterButton;
        private Button okButton;
        private Button cancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.fileLabel = new System.Windows.Forms.Label();
            this.hintLabel = new System.Windows.Forms.Label();
            this.dateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.nowButton = new System.Windows.Forms.Button();
            this.unregisterButton = new System.Windows.Forms.Button();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // fileLabel
            // 
            this.fileLabel.AutoEllipsis = true;
            this.fileLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileLabel.Location = new System.Drawing.Point(20, 16);
            this.fileLabel.Name = "fileLabel";
            this.fileLabel.Size = new System.Drawing.Size(520, 44);
            this.fileLabel.TabIndex = 0;
            // 
            // hintLabel
            // 
            this.hintLabel.AutoSize = true;
            this.hintLabel.Location = new System.Drawing.Point(20, 72);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(145, 15);
            this.hintLabel.TabIndex = 1;
            this.hintLabel.Text = "Neues Änderungsdatum:";
            // 
            // dateTimePicker
            // 
            this.dateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker.Location = new System.Drawing.Point(20, 96);
            this.dateTimePicker.Name = "dateTimePicker";
            this.dateTimePicker.ShowUpDown = false;
            this.dateTimePicker.Size = new System.Drawing.Size(400, 23);
            this.dateTimePicker.TabIndex = 2;
            // 
            // nowButton
            // 
            this.nowButton.Location = new System.Drawing.Point(430, 94);
            this.nowButton.Name = "nowButton";
            this.nowButton.Size = new System.Drawing.Size(110, 27);
            this.nowButton.TabIndex = 3;
            this.nowButton.Text = "Jetzt";
            this.nowButton.UseVisualStyleBackColor = true;
            this.nowButton.Click += new System.EventHandler(this.NowButton_Click);
            // 
            // unregisterButton
            // 
            this.unregisterButton.Location = new System.Drawing.Point(20, 145);
            this.unregisterButton.Name = "unregisterButton";
            this.unregisterButton.Size = new System.Drawing.Size(175, 31);
            this.unregisterButton.TabIndex = 4;
            this.unregisterButton.Text = "Unregister from Menue";
            this.unregisterButton.UseVisualStyleBackColor = true;
            this.unregisterButton.Click += new System.EventHandler(this.UnregisterButton_Click);
            // 
            // okButton
            // 
            this.okButton.Location = new System.Drawing.Point(354, 145);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(90, 31);
            this.okButton.TabIndex = 5;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.OkButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(450, 145);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(90, 31);
            this.cancelButton.TabIndex = 6;
            this.cancelButton.Text = "Abbrechen";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // DateDialog
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(560, 195);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.unregisterButton);
            this.Controls.Add(this.nowButton);
            this.Controls.Add(this.dateTimePicker);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.fileLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DateDialog";
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ChangeFileDate";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
