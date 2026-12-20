namespace EconomyPlugin
{
    partial class cfgbunkerbroadcastPlaybackControl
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
            dotDurationNUD = new Day2eEditor.DarkNumericUpDown();
            label2 = new Label();
            dashDurationNUD = new Day2eEditor.DarkNumericUpDown();
            label3 = new Label();
            symbolGapDurationNUD = new Day2eEditor.DarkNumericUpDown();
            label4 = new Label();
            wordGapDurationNUD = new Day2eEditor.DarkNumericUpDown();
            label5 = new Label();
            pauseBetweenBunkersNUD = new Day2eEditor.DarkNumericUpDown();
            label6 = new Label();
            messageRepetitionsNUD = new Day2eEditor.DarkNumericUpDown();
            label7 = new Label();
            bunkerRepetitionsNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dotDurationNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dashDurationNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)symbolGapDurationNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)wordGapDurationNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pauseBetweenBunkersNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)messageRepetitionsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bunkerRepetitionsNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dotDurationNUD);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dashDurationNUD);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(symbolGapDurationNUD);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(wordGapDurationNUD);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(pauseBetweenBunkersNUD);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(messageRepetitionsNUD);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(bunkerRepetitionsNUD);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(414, 241);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Playback Settings (seconds)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(14, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.TabIndex = 1;
            label1.Text = "Dot Duration (0.1-5)";
            // 
            // dotDurationNUD
            // 
            dotDurationNUD.BackColor = Color.FromArgb(56, 56, 56);
            dotDurationNUD.DecimalPlaces = 2;
            dotDurationNUD.ForeColor = Color.FromArgb(230, 230, 230);
            dotDurationNUD.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            dotDurationNUD.Location = new Point(271, 23);
            dotDurationNUD.Margin = new Padding(4, 3, 4, 3);
            dotDurationNUD.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            dotDurationNUD.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            dotDurationNUD.BorderStyle = BorderStyle.FixedSingle;
            dotDurationNUD.Name = "dotDurationNUD";
            dotDurationNUD.Size = new Size(113, 23);
            dotDurationNUD.TabIndex = 2;
            dotDurationNUD.TextAlign = HorizontalAlignment.Center;
            dotDurationNUD.ValueChanged += dotDurationNUD_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(14, 55);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.TabIndex = 3;
            label2.Text = "Dash Duration (0.1-5)";
            // 
            // dashDurationNUD
            // 
            dashDurationNUD.BackColor = Color.FromArgb(56, 56, 56);
            dashDurationNUD.DecimalPlaces = 2;
            dashDurationNUD.ForeColor = Color.FromArgb(230, 230, 230);
            dashDurationNUD.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            dashDurationNUD.Location = new Point(271, 53);
            dashDurationNUD.Margin = new Padding(4, 3, 4, 3);
            dashDurationNUD.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            dashDurationNUD.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            dashDurationNUD.BorderStyle = BorderStyle.FixedSingle;
            dashDurationNUD.Name = "dashDurationNUD";
            dashDurationNUD.Size = new Size(113, 23);
            dashDurationNUD.TabIndex = 4;
            dashDurationNUD.TextAlign = HorizontalAlignment.Center;
            dashDurationNUD.ValueChanged += dashDurationNUD_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(14, 85);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.TabIndex = 5;
            label3.Text = "Symbol Gap Duration (0.1-5)";
            // 
            // symbolGapDurationNUD
            // 
            symbolGapDurationNUD.BackColor = Color.FromArgb(56, 56, 56);
            symbolGapDurationNUD.DecimalPlaces = 2;
            symbolGapDurationNUD.ForeColor = Color.FromArgb(230, 230, 230);
            symbolGapDurationNUD.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            symbolGapDurationNUD.Location = new Point(271, 83);
            symbolGapDurationNUD.Margin = new Padding(4, 3, 4, 3);
            symbolGapDurationNUD.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            symbolGapDurationNUD.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            symbolGapDurationNUD.BorderStyle = BorderStyle.FixedSingle;
            symbolGapDurationNUD.Name = "symbolGapDurationNUD";
            symbolGapDurationNUD.Size = new Size(113, 23);
            symbolGapDurationNUD.TabIndex = 6;
            symbolGapDurationNUD.TextAlign = HorizontalAlignment.Center;
            symbolGapDurationNUD.ValueChanged += symbolGapDurationNUD_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(230, 230, 230);
            label4.Location = new Point(14, 115);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.TabIndex = 7;
            label4.Text = "Word Gap Duration (0.1-5)";
            // 
            // wordGapDurationNUD
            // 
            wordGapDurationNUD.BackColor = Color.FromArgb(56, 56, 56);
            wordGapDurationNUD.DecimalPlaces = 2;
            wordGapDurationNUD.ForeColor = Color.FromArgb(230, 230, 230);
            wordGapDurationNUD.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            wordGapDurationNUD.Location = new Point(271, 113);
            wordGapDurationNUD.Margin = new Padding(4, 3, 4, 3);
            wordGapDurationNUD.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            wordGapDurationNUD.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            wordGapDurationNUD.BorderStyle = BorderStyle.FixedSingle;
            wordGapDurationNUD.Name = "wordGapDurationNUD";
            wordGapDurationNUD.Size = new Size(113, 23);
            wordGapDurationNUD.TabIndex = 8;
            wordGapDurationNUD.TextAlign = HorizontalAlignment.Center;
            wordGapDurationNUD.ValueChanged += wordGapDurationNUD_ValueChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(230, 230, 230);
            label5.Location = new Point(14, 145);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.TabIndex = 9;
            label5.Text = "Pause Between Bunkers (0.5-10)";
            // 
            // pauseBetweenBunkersNUD
            // 
            pauseBetweenBunkersNUD.BackColor = Color.FromArgb(56, 56, 56);
            pauseBetweenBunkersNUD.DecimalPlaces = 2;
            pauseBetweenBunkersNUD.ForeColor = Color.FromArgb(230, 230, 230);
            pauseBetweenBunkersNUD.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            pauseBetweenBunkersNUD.Location = new Point(271, 143);
            pauseBetweenBunkersNUD.Margin = new Padding(4, 3, 4, 3);
            pauseBetweenBunkersNUD.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            pauseBetweenBunkersNUD.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            pauseBetweenBunkersNUD.BorderStyle = BorderStyle.FixedSingle;
            pauseBetweenBunkersNUD.Name = "pauseBetweenBunkersNUD";
            pauseBetweenBunkersNUD.Size = new Size(113, 23);
            pauseBetweenBunkersNUD.TabIndex = 10;
            pauseBetweenBunkersNUD.TextAlign = HorizontalAlignment.Center;
            pauseBetweenBunkersNUD.ValueChanged += pauseBetweenBunkersNUD_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(230, 230, 230);
            label6.Location = new Point(14, 175);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.TabIndex = 11;
            label6.Text = "Message Repetitions (0-5)";
            // 
            // messageRepetitionsNUD
            // 
            messageRepetitionsNUD.BackColor = Color.FromArgb(56, 56, 56);
            messageRepetitionsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            messageRepetitionsNUD.Location = new Point(271, 173);
            messageRepetitionsNUD.Margin = new Padding(4, 3, 4, 3);
            messageRepetitionsNUD.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            messageRepetitionsNUD.BorderStyle = BorderStyle.FixedSingle;
            messageRepetitionsNUD.Name = "messageRepetitionsNUD";
            messageRepetitionsNUD.Size = new Size(113, 23);
            messageRepetitionsNUD.TabIndex = 12;
            messageRepetitionsNUD.TextAlign = HorizontalAlignment.Center;
            messageRepetitionsNUD.ValueChanged += messageRepetitionsNUD_ValueChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(230, 230, 230);
            label7.Location = new Point(14, 205);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.TabIndex = 13;
            label7.Text = "Bunker Repetitions (0-3)";
            // 
            // bunkerRepetitionsNUD
            // 
            bunkerRepetitionsNUD.BackColor = Color.FromArgb(56, 56, 56);
            bunkerRepetitionsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            bunkerRepetitionsNUD.Location = new Point(271, 203);
            bunkerRepetitionsNUD.Margin = new Padding(4, 3, 4, 3);
            bunkerRepetitionsNUD.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            bunkerRepetitionsNUD.BorderStyle = BorderStyle.FixedSingle;
            bunkerRepetitionsNUD.Name = "bunkerRepetitionsNUD";
            bunkerRepetitionsNUD.Size = new Size(113, 23);
            bunkerRepetitionsNUD.TabIndex = 14;
            bunkerRepetitionsNUD.TextAlign = HorizontalAlignment.Center;
            bunkerRepetitionsNUD.ValueChanged += bunkerRepetitionsNUD_ValueChanged;
            // 
            // cfgbunkerbroadcastPlaybackControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "cfgbunkerbroadcastPlaybackControl";
            Size = new Size(414, 241);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dotDurationNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dashDurationNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)symbolGapDurationNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)wordGapDurationNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)pauseBetweenBunkersNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)messageRepetitionsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)bunkerRepetitionsNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label label1;
        private Day2eEditor.DarkNumericUpDown dotDurationNUD;
        private Label label2;
        private Day2eEditor.DarkNumericUpDown dashDurationNUD;
        private Label label3;
        private Day2eEditor.DarkNumericUpDown symbolGapDurationNUD;
        private Label label4;
        private Day2eEditor.DarkNumericUpDown wordGapDurationNUD;
        private Label label5;
        private Day2eEditor.DarkNumericUpDown pauseBetweenBunkersNUD;
        private Label label6;
        private Day2eEditor.DarkNumericUpDown messageRepetitionsNUD;
        private Label label7;
        private Day2eEditor.DarkNumericUpDown bunkerRepetitionsNUD;
    }
}
