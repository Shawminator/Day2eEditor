namespace EconomyPlugin
{
    partial class cfgbunkerbroadcastSettingsControl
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
            groupBox1 = new Day2eEditor.DarkGroupBox();
            label1 = new Label();
            numberOfActiveNUD = new Day2eEditor.DarkNumericUpDown();
            label2 = new Label();
            lockCodeLengthNUD = new Day2eEditor.DarkNumericUpDown();
            label3 = new Label();
            lockCodeModeCB = new Day2eEditor.DarkComboBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numberOfActiveNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lockCodeLengthNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(numberOfActiveNUD);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lockCodeLengthNUD);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lockCodeModeCB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(414, 121);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bunker Settings";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(14, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.TabIndex = 1;
            label1.Text = "Number Of Active Bunkers (1-30)";
            // 
            // numberOfActiveNUD
            // 
            numberOfActiveNUD.BackColor = Color.FromArgb(56, 56, 56);
            numberOfActiveNUD.ForeColor = Color.FromArgb(230, 230, 230);
            numberOfActiveNUD.Location = new Point(271, 23);
            numberOfActiveNUD.Margin = new Padding(4, 3, 4, 3);
            numberOfActiveNUD.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numberOfActiveNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numberOfActiveNUD.BorderStyle = BorderStyle.FixedSingle;
            numberOfActiveNUD.Name = "numberOfActiveNUD";
            numberOfActiveNUD.Size = new Size(113, 23);
            numberOfActiveNUD.TabIndex = 2;
            numberOfActiveNUD.TextAlign = HorizontalAlignment.Center;
            numberOfActiveNUD.ValueChanged += numberOfActiveNUD_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(14, 55);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.TabIndex = 3;
            label2.Text = "Lock Code Length (3-6)";
            // 
            // lockCodeLengthNUD
            // 
            lockCodeLengthNUD.BackColor = Color.FromArgb(56, 56, 56);
            lockCodeLengthNUD.ForeColor = Color.FromArgb(230, 230, 230);
            lockCodeLengthNUD.Location = new Point(271, 53);
            lockCodeLengthNUD.Margin = new Padding(4, 3, 4, 3);
            lockCodeLengthNUD.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            lockCodeLengthNUD.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            lockCodeLengthNUD.BorderStyle = BorderStyle.FixedSingle;
            lockCodeLengthNUD.Name = "lockCodeLengthNUD";
            lockCodeLengthNUD.Size = new Size(113, 23);
            lockCodeLengthNUD.TabIndex = 4;
            lockCodeLengthNUD.TextAlign = HorizontalAlignment.Center;
            lockCodeLengthNUD.ValueChanged += lockCodeLengthNUD_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(14, 85);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.TabIndex = 5;
            label3.Text = "Lock Code Mode";
            // 
            // lockCodeModeCB
            // 
            lockCodeModeCB.BackColor = Color.FromArgb(56, 56, 56);
            lockCodeModeCB.ForeColor = Color.FromArgb(230, 230, 230);
            lockCodeModeCB.Location = new Point(200, 83);
            lockCodeModeCB.Name = "lockCodeModeCB";
            lockCodeModeCB.Size = new Size(184, 23);
            lockCodeModeCB.TabIndex = 6;
            lockCodeModeCB.SelectedIndexChanged += lockCodeModeCB_SelectedIndexChanged;
            // 
            // cfgbunkerbroadcastSettingsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "cfgbunkerbroadcastSettingsControl";
            Size = new Size(414, 121);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numberOfActiveNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)lockCodeLengthNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label label1;
        private Day2eEditor.DarkNumericUpDown numberOfActiveNUD;
        private Label label2;
        private Day2eEditor.DarkNumericUpDown lockCodeLengthNUD;
        private Label label3;
        private Day2eEditor.DarkComboBox lockCodeModeCB;
    }
}
