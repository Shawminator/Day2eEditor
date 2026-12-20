namespace EconomyPlugin
{
    partial class cfgbunkerbroadcastProxyControl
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
            posXNUD = new Day2eEditor.DarkNumericUpDown();
            label2 = new Label();
            posYNUD = new Day2eEditor.DarkNumericUpDown();
            label3 = new Label();
            posZNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)posXNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)posYNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)posZNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(posXNUD);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(posYNUD);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(posZNUD);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(414, 121);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bunker Proxy Position";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(14, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.TabIndex = 1;
            label1.Text = "X";
            // 
            // posXNUD
            // 
            posXNUD.BackColor = Color.FromArgb(56, 56, 56);
            posXNUD.DecimalPlaces = 3;
            posXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            posXNUD.Location = new Point(271, 23);
            posXNUD.Margin = new Padding(4, 3, 4, 3);
            posXNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            posXNUD.Minimum = new decimal(new int[] { 100000, 0, 0, unchecked((int)0x80000000) });
            posXNUD.BorderStyle = BorderStyle.FixedSingle;
            posXNUD.Name = "posXNUD";
            posXNUD.Size = new Size(113, 23);
            posXNUD.TabIndex = 2;
            posXNUD.TextAlign = HorizontalAlignment.Center;
            posXNUD.ValueChanged += posXNUD_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(14, 55);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.TabIndex = 3;
            label2.Text = "Y (height)";
            // 
            // posYNUD
            // 
            posYNUD.BackColor = Color.FromArgb(56, 56, 56);
            posYNUD.DecimalPlaces = 3;
            posYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            posYNUD.Location = new Point(271, 53);
            posYNUD.Margin = new Padding(4, 3, 4, 3);
            posYNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            posYNUD.Minimum = new decimal(new int[] { 100000, 0, 0, unchecked((int)0x80000000) });
            posYNUD.BorderStyle = BorderStyle.FixedSingle;
            posYNUD.Name = "posYNUD";
            posYNUD.Size = new Size(113, 23);
            posYNUD.TabIndex = 4;
            posYNUD.TextAlign = HorizontalAlignment.Center;
            posYNUD.ValueChanged += posYNUD_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(14, 85);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.TabIndex = 5;
            label3.Text = "Z";
            // 
            // posZNUD
            // 
            posZNUD.BackColor = Color.FromArgb(56, 56, 56);
            posZNUD.DecimalPlaces = 3;
            posZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            posZNUD.Location = new Point(271, 83);
            posZNUD.Margin = new Padding(4, 3, 4, 3);
            posZNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            posZNUD.Minimum = new decimal(new int[] { 100000, 0, 0, unchecked((int)0x80000000) });
            posZNUD.BorderStyle = BorderStyle.FixedSingle;
            posZNUD.Name = "posZNUD";
            posZNUD.Size = new Size(113, 23);
            posZNUD.TabIndex = 6;
            posZNUD.TextAlign = HorizontalAlignment.Center;
            posZNUD.ValueChanged += posZNUD_ValueChanged;
            // 
            // cfgbunkerbroadcastProxyControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "cfgbunkerbroadcastProxyControl";
            Size = new Size(414, 121);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)posXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)posYNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)posZNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label label1;
        private Day2eEditor.DarkNumericUpDown posXNUD;
        private Label label2;
        private Day2eEditor.DarkNumericUpDown posYNUD;
        private Label label3;
        private Day2eEditor.DarkNumericUpDown posZNUD;
    }
}
