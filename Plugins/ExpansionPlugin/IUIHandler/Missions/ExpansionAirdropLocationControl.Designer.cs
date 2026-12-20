namespace ExpansionPlugin
{
    partial class ExpansionAirdropLocationControl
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
            groupBox81 = new Day2eEditor.DarkGroupBox();
            darkLabel109 = new Label();
            MissionDropNameTB = new Day2eEditor.DarkTextBox();
            MissionDropXNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel106 = new Label();
            darkLabel110 = new Label();
            MissionDropRadiusNUD = new Day2eEditor.DarkNumericUpDown();
            MissionDropYNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel108 = new Label();
            groupBox81.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MissionDropXNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MissionDropRadiusNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MissionDropYNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox81
            // 
            groupBox81.Controls.Add(darkLabel109);
            groupBox81.Controls.Add(MissionDropNameTB);
            groupBox81.Controls.Add(MissionDropXNUD);
            groupBox81.Controls.Add(darkLabel106);
            groupBox81.Controls.Add(darkLabel110);
            groupBox81.Controls.Add(MissionDropRadiusNUD);
            groupBox81.Controls.Add(MissionDropYNUD);
            groupBox81.Controls.Add(darkLabel108);
            groupBox81.Location = new Point(0, 0);
            groupBox81.Margin = new Padding(4, 3, 4, 3);
            groupBox81.Name = "groupBox81";
            groupBox81.Padding = new Padding(4, 3, 4, 3);
            groupBox81.Size = new Size(481, 157);
            groupBox81.TabIndex = 19;
            groupBox81.TabStop = false;
            groupBox81.Text = "Drop Location";
            // 
            // darkLabel109
            // 
            darkLabel109.AutoSize = true;
            darkLabel109.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel109.Location = new Point(15, 37);
            darkLabel109.Margin = new Padding(4, 0, 4, 0);
            darkLabel109.Name = "darkLabel109";
            darkLabel109.Size = new Size(39, 15);
            darkLabel109.TabIndex = 0;
            darkLabel109.Text = "Name";
            // 
            // MissionDropNameTB
            // 
            MissionDropNameTB.BackColor = Color.FromArgb(56, 56, 56);
            MissionDropNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            MissionDropNameTB.Location = new Point(93, 34);
            MissionDropNameTB.Margin = new Padding(4, 3, 4, 3);
            MissionDropNameTB.BorderStyle = BorderStyle.FixedSingle;
            MissionDropNameTB.Name = "MissionDropNameTB";
            MissionDropNameTB.Size = new Size(377, 23);
            MissionDropNameTB.TabIndex = 1;
            MissionDropNameTB.Tag = "Name";
            MissionDropNameTB.TextChanged += MissionDropNameTB_TextChanged;
            // 
            // MissionDropXNUD
            // 
            MissionDropXNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionDropXNUD.DecimalPlaces = 1;
            MissionDropXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionDropXNUD.Location = new Point(93, 65);
            MissionDropXNUD.Margin = new Padding(4, 3, 4, 3);
            MissionDropXNUD.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            MissionDropXNUD.Minimum = new decimal(new int[] { 50000, 0, 0, int.MinValue });
            MissionDropXNUD.BorderStyle = BorderStyle.None;
            MissionDropXNUD.TextAlign = HorizontalAlignment.Right;
            MissionDropXNUD.Name = "MissionDropXNUD";
            MissionDropXNUD.Size = new Size(172, 23);
            MissionDropXNUD.TabIndex = 3;
            MissionDropXNUD.Tag = "x";
            MissionDropXNUD.ValueChanged += MissionDropXNUD_ValueChanged;
            // 
            // darkLabel106
            // 
            darkLabel106.AutoSize = true;
            darkLabel106.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel106.Location = new Point(15, 67);
            darkLabel106.Margin = new Padding(4, 0, 4, 0);
            darkLabel106.Name = "darkLabel106";
            darkLabel106.Size = new Size(14, 15);
            darkLabel106.TabIndex = 2;
            darkLabel106.Text = "X";
            // 
            // darkLabel110
            // 
            darkLabel110.AutoSize = true;
            darkLabel110.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel110.Location = new Point(15, 127);
            darkLabel110.Margin = new Padding(4, 0, 4, 0);
            darkLabel110.Name = "darkLabel110";
            darkLabel110.Size = new Size(42, 15);
            darkLabel110.TabIndex = 6;
            darkLabel110.Text = "Radius";
            // 
            // MissionDropRadiusNUD
            // 
            MissionDropRadiusNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionDropRadiusNUD.DecimalPlaces = 1;
            MissionDropRadiusNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionDropRadiusNUD.Location = new Point(93, 125);
            MissionDropRadiusNUD.Margin = new Padding(4, 3, 4, 3);
            MissionDropRadiusNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            MissionDropRadiusNUD.BorderStyle = BorderStyle.None;
            MissionDropRadiusNUD.TextAlign = HorizontalAlignment.Right;
            MissionDropRadiusNUD.Name = "MissionDropRadiusNUD";
            MissionDropRadiusNUD.Size = new Size(172, 23);
            MissionDropRadiusNUD.TabIndex = 7;
            MissionDropRadiusNUD.Tag = "Radius";
            MissionDropRadiusNUD.ValueChanged += MissionDropRadiusNUD_ValueChanged;
            // 
            // MissionDropYNUD
            // 
            MissionDropYNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionDropYNUD.DecimalPlaces = 1;
            MissionDropYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionDropYNUD.Location = new Point(93, 95);
            MissionDropYNUD.Margin = new Padding(4, 3, 4, 3);
            MissionDropYNUD.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            MissionDropYNUD.Minimum = new decimal(new int[] { 50000, 0, 0, int.MinValue });
            MissionDropYNUD.BorderStyle = BorderStyle.None;
            MissionDropYNUD.TextAlign = HorizontalAlignment.Right;
            MissionDropYNUD.Name = "MissionDropYNUD";
            MissionDropYNUD.Size = new Size(172, 23);
            MissionDropYNUD.TabIndex = 5;
            MissionDropYNUD.Tag = "z";
            MissionDropYNUD.ValueChanged += MissionDropYNUD_ValueChanged;
            // 
            // darkLabel108
            // 
            darkLabel108.AutoSize = true;
            darkLabel108.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel108.Location = new Point(15, 97);
            darkLabel108.Margin = new Padding(4, 0, 4, 0);
            darkLabel108.Name = "darkLabel108";
            darkLabel108.Size = new Size(14, 15);
            darkLabel108.TabIndex = 4;
            darkLabel108.Text = "Z";
            // 
            // ExpansionAirdropLocationControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox81);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionAirdropLocationControl";
            Size = new Size(481, 157);
            groupBox81.ResumeLayout(false);
            groupBox81.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MissionDropXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MissionDropRadiusNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MissionDropYNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox81;
        private Label darkLabel109;
        private Day2eEditor.DarkTextBox MissionDropNameTB;
        private Day2eEditor.DarkNumericUpDown MissionDropXNUD;
        private Label darkLabel106;
        private Label darkLabel110;
        private Day2eEditor.DarkNumericUpDown MissionDropRadiusNUD;
        private Day2eEditor.DarkNumericUpDown MissionDropYNUD;
        private Label darkLabel108;
    }
}
