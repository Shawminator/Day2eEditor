namespace Day2eEditor
{
    partial class OpenWithExternalEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBoxEditors = new Day2eEditor.DarkComboBox();
            button3 = new Button();
            SuspendLayout();
            // 
            // comboBoxEditors
            // 
            comboBoxEditors.BackColor = Color.FromArgb(56, 56, 56);
            comboBoxEditors.ForeColor = Color.FromArgb(230, 230, 230);
            comboBoxEditors.FormattingEnabled = true;
            comboBoxEditors.Location = new Point(12, 6);
            comboBoxEditors.Name = "comboBoxEditors";
            comboBoxEditors.Size = new Size(413, 23);
            comboBoxEditors.TabIndex = 8;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(56, 56, 56);
            button3.DialogResult = DialogResult.OK;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(12, 35);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button3.ForeColor = Color.FromArgb(230, 230, 230);
            button3.Name = "button3";
            button3.Size = new Size(413, 23);
            button3.TabIndex = 35;
            button3.Text = "Open With";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // OpenWithExternalEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(440, 77);
            Controls.Add(button3);
            Controls.Add(comboBoxEditors);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            Name = "OpenWithExternalEditor";
            Text = "Open With";
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkComboBox comboBoxEditors;
        private Button button3;
    }
}