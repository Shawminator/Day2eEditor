namespace ExpansionPlugin
{
    partial class ExpansionBookSettingControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox12 = new Day2eEditor.DarkGroupBox();
            darkLabel35 = new Label();
            textBox7 = new Day2eEditor.DarkTextBox();
            darkLabel34 = new Label();
            textBox6 = new Day2eEditor.DarkTextBox();
            darkLabel36 = new Label();
            textBox8 = new Day2eEditor.DarkTextBox();
            groupBox12.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox12
            // 
            groupBox12.Controls.Add(darkLabel35);
            groupBox12.Controls.Add(textBox7);
            groupBox12.Controls.Add(darkLabel34);
            groupBox12.Controls.Add(textBox6);
            groupBox12.Controls.Add(darkLabel36);
            groupBox12.Controls.Add(textBox8);
            groupBox12.Location = new Point(0, 0);
            groupBox12.Margin = new Padding(4, 3, 4, 3);
            groupBox12.Name = "groupBox12";
            groupBox12.Padding = new Padding(4, 3, 4, 3);
            groupBox12.Size = new Size(567, 201);
            groupBox12.TabIndex = 5;
            groupBox12.TabStop = false;
            groupBox12.Text = "Book Settings";
            // 
            // darkLabel35
            // 
            darkLabel35.AutoSize = true;
            darkLabel35.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel35.Location = new Point(15, 68);
            darkLabel35.Margin = new Padding(4, 0, 4, 0);
            darkLabel35.Name = "darkLabel35";
            darkLabel35.Size = new Size(54, 15);
            darkLabel35.TabIndex = 99;
            darkLabel35.Text = "Setting Text";
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.FromArgb(56, 56, 56);
            textBox7.ForeColor = Color.FromArgb(230, 230, 230);
            textBox7.Location = new Point(114, 73);
            textBox7.Margin = new Padding(4, 3, 4, 3);
            textBox7.Multiline = true;
            textBox7.BorderStyle = BorderStyle.FixedSingle;
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(445, 87);
            textBox7.TabIndex = 8;
            textBox7.TextChanged += textBox7_TextChanged;
            // 
            // darkLabel34
            // 
            darkLabel34.AutoSize = true;
            darkLabel34.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel34.Location = new Point(15, 46);
            darkLabel34.Margin = new Padding(4, 0, 4, 0);
            darkLabel34.Name = "darkLabel34";
            darkLabel34.Size = new Size(87, 15);
            darkLabel34.TabIndex = 97;
            darkLabel34.Text = "Setting Title";
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.FromArgb(56, 56, 56);
            textBox6.ForeColor = Color.FromArgb(230, 230, 230);
            textBox6.Location = new Point(114, 43);
            textBox6.Margin = new Padding(4, 3, 4, 3);
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(445, 23);
            textBox6.TabIndex = 7;
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // darkLabel36
            // 
            darkLabel36.AutoSize = true;
            darkLabel36.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel36.Location = new Point(15, 169);
            darkLabel36.Margin = new Padding(4, 0, 4, 0);
            darkLabel36.Name = "darkLabel36";
            darkLabel36.Size = new Size(77, 15);
            darkLabel36.TabIndex = 98;
            darkLabel36.Text = "Setting Value";
            // 
            // textBox8
            // 
            textBox8.BackColor = Color.FromArgb(56, 56, 56);
            textBox8.ForeColor = Color.FromArgb(230, 230, 230);
            textBox8.Location = new Point(114, 166);
            textBox8.Margin = new Padding(4, 3, 4, 3);
            textBox8.BorderStyle = BorderStyle.FixedSingle;
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(445, 23);
            textBox8.TabIndex = 9;
            textBox8.TextChanged += textBox8_TextChanged;
            // 
            // ExpansionBookSettingControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox12);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionBookSettingControl";
            Size = new Size(567, 201);
            groupBox12.ResumeLayout(false);
            groupBox12.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox12;
        private Label darkLabel35;
        private Day2eEditor.DarkTextBox textBox7;
        private Label darkLabel34;
        private Day2eEditor.DarkTextBox textBox6;
        private Label darkLabel36;
        private Day2eEditor.DarkTextBox textBox8;
    }
}
