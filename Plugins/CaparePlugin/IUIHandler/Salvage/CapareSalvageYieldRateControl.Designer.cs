namespace CaparePlugin
{
    partial class CapareSalvageYieldRateControl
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
            BasketL = new Label();
            BasketComboBox = new Day2eEditor.DarkComboBox();
            RateL = new Label();
            RateNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RateNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(BasketL);
            groupBox1.Controls.Add(BasketComboBox);
            groupBox1.Controls.Add(RateL);
            groupBox1.Controls.Add(RateNUD);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 86);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Yield Rate";
            //
            // BasketL
            //
            BasketL.AutoSize = true;
            BasketL.ForeColor = Color.FromArgb(230, 230, 230);
            BasketL.Location = new Point(11, 25);
            BasketL.Margin = new Padding(4, 0, 4, 0);
            BasketL.Name = "BasketL";
            BasketL.Size = new Size(42, 15);
            BasketL.TabIndex = 0;
            BasketL.Text = "Basket";
            //
            // BasketComboBox
            //
            BasketComboBox.BackColor = Color.FromArgb(56, 56, 56);
            BasketComboBox.DropDownStyle = ComboBoxStyle.DropDown;
            BasketComboBox.ForeColor = Color.FromArgb(230, 230, 230);
            BasketComboBox.FormattingEnabled = true;
            BasketComboBox.Location = new Point(190, 22);
            BasketComboBox.Margin = new Padding(4, 3, 4, 3);
            BasketComboBox.Name = "BasketComboBox";
            BasketComboBox.Size = new Size(230, 23);
            BasketComboBox.TabIndex = 1;
            BasketComboBox.TextChanged += BasketComboBox_TextChanged;
            //
            // RateL
            //
            RateL.AutoSize = true;
            RateL.ForeColor = Color.FromArgb(230, 230, 230);
            RateL.Location = new Point(11, 54);
            RateL.Margin = new Padding(4, 0, 4, 0);
            RateL.Name = "RateL";
            RateL.Size = new Size(98, 15);
            RateL.TabIndex = 2;
            RateL.Text = "Scrap Per Gram";
            //
            // RateNUD
            //
            RateNUD.BackColor = Color.FromArgb(56, 56, 56);
            RateNUD.DecimalPlaces = 3;
            RateNUD.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            RateNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RateNUD.Location = new Point(190, 51);
            RateNUD.Margin = new Padding(4, 3, 4, 3);
            RateNUD.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            RateNUD.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            RateNUD.BorderStyle = BorderStyle.FixedSingle;
            RateNUD.Name = "RateNUD";
            RateNUD.Size = new Size(230, 23);
            RateNUD.TabIndex = 3;
            RateNUD.TextAlign = HorizontalAlignment.Center;
            RateNUD.ValueChanged += RateNUD_ValueChanged;
            //
            // CapareSalvageYieldRateControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareSalvageYieldRateControl";
            Size = new Size(435, 92);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RateNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label BasketL;
        private Day2eEditor.DarkComboBox BasketComboBox;
        private Label RateL;
        private Day2eEditor.DarkNumericUpDown RateNUD;
    }
}
