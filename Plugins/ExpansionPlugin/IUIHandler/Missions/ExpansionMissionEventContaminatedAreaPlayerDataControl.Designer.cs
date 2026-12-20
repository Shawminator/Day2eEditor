namespace ExpansionPlugin
{
    partial class ExpansionMissionEventContaminatedAreaPlayerDataControl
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
            PlayerdataGB = new Day2eEditor.DarkGroupBox();
            darkLabel16 = new Label();
            PPERequesterTypeTB = new Day2eEditor.DarkTextBox();
            darkLabel15 = new Label();
            TinyPartNameTB = new Day2eEditor.DarkTextBox();
            darkLabel14 = new Label();
            AroundPartNameTB = new Day2eEditor.DarkTextBox();
            PlayerdataGB.SuspendLayout();
            SuspendLayout();
            // 
            // PlayerdataGB
            // 
            PlayerdataGB.Controls.Add(darkLabel16);
            PlayerdataGB.Controls.Add(PPERequesterTypeTB);
            PlayerdataGB.Controls.Add(darkLabel15);
            PlayerdataGB.Controls.Add(TinyPartNameTB);
            PlayerdataGB.Controls.Add(darkLabel14);
            PlayerdataGB.Controls.Add(AroundPartNameTB);
            PlayerdataGB.Location = new Point(0, 0);
            PlayerdataGB.Margin = new Padding(4, 3, 4, 3);
            PlayerdataGB.Name = "PlayerdataGB";
            PlayerdataGB.Padding = new Padding(4, 3, 4, 3);
            PlayerdataGB.Size = new Size(743, 122);
            PlayerdataGB.TabIndex = 160;
            PlayerdataGB.TabStop = false;
            // 
            // darkLabel16
            // 
            darkLabel16.AutoSize = true;
            darkLabel16.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel16.Location = new Point(21, 94);
            darkLabel16.Margin = new Padding(4, 0, 4, 0);
            darkLabel16.Name = "darkLabel16";
            darkLabel16.Size = new Size(104, 15);
            darkLabel16.TabIndex = 134;
            darkLabel16.Text = "PPERequesterType";
            // 
            // PPERequesterTypeTB
            // 
            PPERequesterTypeTB.BackColor = Color.FromArgb(56, 56, 56);
            PPERequesterTypeTB.ForeColor = Color.FromArgb(230, 230, 230);
            PPERequesterTypeTB.Location = new Point(216, 90);
            PPERequesterTypeTB.Margin = new Padding(4, 3, 4, 3);
            PPERequesterTypeTB.BorderStyle = BorderStyle.FixedSingle;
            PPERequesterTypeTB.Name = "PPERequesterTypeTB";
            PPERequesterTypeTB.TextChanged += PPERequesterTypeTB_TextChanged;
            PPERequesterTypeTB.Size = new Size(520, 23);
            PPERequesterTypeTB.TabIndex = 133;
            // 
            // darkLabel15
            // 
            darkLabel15.AutoSize = true;
            darkLabel15.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel15.Location = new Point(21, 64);
            darkLabel15.Margin = new Padding(4, 0, 4, 0);
            darkLabel15.Name = "darkLabel15";
            darkLabel15.Size = new Size(83, 15);
            darkLabel15.TabIndex = 132;
            darkLabel15.Text = "TinyPartName";
            // 
            // TinyPartNameTB
            // 
            TinyPartNameTB.BackColor = Color.FromArgb(56, 56, 56);
            TinyPartNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            TinyPartNameTB.Location = new Point(216, 60);
            TinyPartNameTB.Margin = new Padding(4, 3, 4, 3);
            TinyPartNameTB.BorderStyle = BorderStyle.FixedSingle;
            TinyPartNameTB.Name = "TinyPartNameTB";
            TinyPartNameTB.TextChanged += TinyPartNameTB_TextChanged;
            TinyPartNameTB.Size = new Size(520, 23);
            TinyPartNameTB.TabIndex = 131;
            // 
            // darkLabel14
            // 
            darkLabel14.AutoSize = true;
            darkLabel14.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel14.Location = new Point(21, 34);
            darkLabel14.Margin = new Padding(4, 0, 4, 0);
            darkLabel14.Name = "darkLabel14";
            darkLabel14.Size = new Size(100, 15);
            darkLabel14.TabIndex = 130;
            darkLabel14.Text = "AroundPartName";
            // 
            // AroundPartNameTB
            // 
            AroundPartNameTB.BackColor = Color.FromArgb(56, 56, 56);
            AroundPartNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            AroundPartNameTB.Location = new Point(216, 30);
            AroundPartNameTB.Margin = new Padding(4, 3, 4, 3);
            AroundPartNameTB.BorderStyle = BorderStyle.FixedSingle;
            AroundPartNameTB.Name = "AroundPartNameTB";
            AroundPartNameTB.TextChanged += AroundPartNameTB_TextChanged;
            AroundPartNameTB.Size = new Size(520, 23);
            AroundPartNameTB.TabIndex = 129;
            // 
            // cfgeffectAreaPlayerDataControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(PlayerdataGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "cfgeffectAreaPlayerDataControl";
            Size = new Size(752, 127);
            PlayerdataGB.ResumeLayout(false);
            PlayerdataGB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Day2eEditor.DarkGroupBox PlayerdataGB;
        private Label darkLabel16;
        private Day2eEditor.DarkTextBox PPERequesterTypeTB;
        private Label darkLabel15;
        private Day2eEditor.DarkTextBox TinyPartNameTB;
        private Label darkLabel14;
        private Day2eEditor.DarkTextBox AroundPartNameTB;
    }
}
