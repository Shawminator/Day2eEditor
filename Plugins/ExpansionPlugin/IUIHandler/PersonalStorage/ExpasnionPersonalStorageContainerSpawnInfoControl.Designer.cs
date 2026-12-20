namespace ExpansionPlugin
{
    partial class ExpasnionPersonalStorageContainerSpawnInfoControl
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
            ORIXNUD = new Day2eEditor.DarkNumericUpDown();
            ORIZNUD = new Day2eEditor.DarkNumericUpDown();
            ORIYNUD = new Day2eEditor.DarkNumericUpDown();
            label2 = new Label();
            label1 = new Label();
            POSXNUD = new Day2eEditor.DarkNumericUpDown();
            POSZNUD = new Day2eEditor.DarkNumericUpDown();
            POSYNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ORIXNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ORIZNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ORIYNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)POSXNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)POSZNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)POSYNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ORIXNUD);
            groupBox1.Controls.Add(ORIZNUD);
            groupBox1.Controls.Add(ORIYNUD);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(POSXNUD);
            groupBox1.Controls.Add(POSZNUD);
            groupBox1.Controls.Add(POSYNUD);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(443, 130);
            groupBox1.TabIndex = 205;
            groupBox1.TabStop = false;
            groupBox1.Text = "Position and Orientaion";
            // 
            // ORIXNUD
            // 
            ORIXNUD.BackColor = Color.FromArgb(56, 56, 56);
            ORIXNUD.DecimalPlaces = 2;
            ORIXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ORIXNUD.Location = new Point(7, 90);
            ORIXNUD.Margin = new Padding(4, 3, 4, 3);
            ORIXNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            ORIXNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            ORIXNUD.BorderStyle = BorderStyle.FixedSingle;
            ORIXNUD.Name = "ORIXNUD";
            ORIXNUD.Size = new Size(136, 23);
            ORIXNUD.TabIndex = 207;
            ORIXNUD.TextAlign = HorizontalAlignment.Center;
            ORIXNUD.ValueChanged += ORIXNUD_ValueChanged;
            // 
            // ORIZNUD
            // 
            ORIZNUD.BackColor = Color.FromArgb(56, 56, 56);
            ORIZNUD.DecimalPlaces = 2;
            ORIZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ORIZNUD.Location = new Point(295, 90);
            ORIZNUD.Margin = new Padding(4, 3, 4, 3);
            ORIZNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            ORIZNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            ORIZNUD.BorderStyle = BorderStyle.FixedSingle;
            ORIZNUD.Name = "ORIZNUD";
            ORIZNUD.Size = new Size(136, 23);
            ORIZNUD.TabIndex = 208;
            ORIZNUD.TextAlign = HorizontalAlignment.Center;
            ORIZNUD.ValueChanged += ORIZNUD_ValueChanged;
            // 
            // ORIYNUD
            // 
            ORIYNUD.BackColor = Color.FromArgb(56, 56, 56);
            ORIYNUD.DecimalPlaces = 2;
            ORIYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ORIYNUD.Location = new Point(151, 90);
            ORIYNUD.Margin = new Padding(4, 3, 4, 3);
            ORIYNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            ORIYNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            ORIYNUD.BorderStyle = BorderStyle.FixedSingle;
            ORIYNUD.Name = "ORIYNUD";
            ORIYNUD.Size = new Size(136, 23);
            ORIYNUD.TabIndex = 206;
            ORIYNUD.TextAlign = HorizontalAlignment.Center;
            ORIYNUD.ValueChanged += ORIYNUD_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(7, 72);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 205;
            label2.Text = "Orientation";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(7, 19);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 204;
            label1.Text = "Position";
            // 
            // POSXNUD
            // 
            POSXNUD.BackColor = Color.FromArgb(56, 56, 56);
            POSXNUD.DecimalPlaces = 2;
            POSXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            POSXNUD.Location = new Point(7, 37);
            POSXNUD.Margin = new Padding(4, 3, 4, 3);
            POSXNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            POSXNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            POSXNUD.BorderStyle = BorderStyle.FixedSingle;
            POSXNUD.Name = "POSXNUD";
            POSXNUD.Size = new Size(136, 23);
            POSXNUD.TabIndex = 200;
            POSXNUD.TextAlign = HorizontalAlignment.Center;
            POSXNUD.ValueChanged += POSXNUD_ValueChanged;
            // 
            // POSZNUD
            // 
            POSZNUD.BackColor = Color.FromArgb(56, 56, 56);
            POSZNUD.DecimalPlaces = 2;
            POSZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            POSZNUD.Location = new Point(295, 37);
            POSZNUD.Margin = new Padding(4, 3, 4, 3);
            POSZNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            POSZNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            POSZNUD.BorderStyle = BorderStyle.FixedSingle;
            POSZNUD.Name = "POSZNUD";
            POSZNUD.Size = new Size(136, 23);
            POSZNUD.TabIndex = 203;
            POSZNUD.TextAlign = HorizontalAlignment.Center;
            POSZNUD.ValueChanged += POSZNUD_ValueChanged;
            // 
            // POSYNUD
            // 
            POSYNUD.BackColor = Color.FromArgb(56, 56, 56);
            POSYNUD.DecimalPlaces = 2;
            POSYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            POSYNUD.Location = new Point(151, 37);
            POSYNUD.Margin = new Padding(4, 3, 4, 3);
            POSYNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            POSYNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            POSYNUD.BorderStyle = BorderStyle.FixedSingle;
            POSYNUD.Name = "POSYNUD";
            POSYNUD.Size = new Size(136, 23);
            POSYNUD.TabIndex = 198;
            POSYNUD.TextAlign = HorizontalAlignment.Center;
            POSYNUD.ValueChanged += POSYNUD_ValueChanged;
            // 
            // ExpasnionP2PMarksetTraderSpawnInfoControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpasnionP2PMarksetTraderSpawnInfoControl";
            Size = new Size(443, 130);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ORIXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)ORIZNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)ORIYNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)POSXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)POSZNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)POSYNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Day2eEditor.DarkNumericUpDown POSXNUD;
        private Day2eEditor.DarkNumericUpDown POSZNUD;
        private Day2eEditor.DarkNumericUpDown POSYNUD;
        private Label label2;
        private Label label1;
        private Day2eEditor.DarkNumericUpDown ORIXNUD;
        private Day2eEditor.DarkNumericUpDown ORIZNUD;
        private Day2eEditor.DarkNumericUpDown ORIYNUD;
    }
}
