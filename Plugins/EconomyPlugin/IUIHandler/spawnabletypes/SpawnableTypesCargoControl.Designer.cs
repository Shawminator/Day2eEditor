namespace EconomyPlugin
{
    partial class SpawnableTypesCargoControl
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
            CargoGB = new Day2eEditor.DarkGroupBox();
            CargoPresetTB = new Day2eEditor.DarkTextBox();
            UseCargoChanceCB = new Day2eEditor.DarkCheckBox();
            CarcgoChanceNUD = new Day2eEditor.DarkNumericUpDown();
            IsCargoPresetCB = new Day2eEditor.DarkCheckBox();
            CargoPresetGB = new Day2eEditor.DarkGroupBox();
            CargoPresetComboBox = new Day2eEditor.DarkComboBox();
            darkButton36 = new Button();
            CargoGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CarcgoChanceNUD).BeginInit();
            CargoPresetGB.SuspendLayout();
            SuspendLayout();
            // 
            // CargoGB
            // 
            CargoGB.Controls.Add(CargoPresetTB);
            CargoGB.Controls.Add(UseCargoChanceCB);
            CargoGB.Controls.Add(CarcgoChanceNUD);
            CargoGB.Controls.Add(IsCargoPresetCB);
            CargoGB.Controls.Add(CargoPresetGB);
            CargoGB.Location = new Point(0, 0);
            CargoGB.Margin = new Padding(4, 3, 4, 3);
            CargoGB.Name = "CargoGB";
            CargoGB.Padding = new Padding(4, 3, 4, 3);
            CargoGB.Size = new Size(282, 264);
            CargoGB.TabIndex = 66;
            CargoGB.TabStop = false;
            CargoGB.Text = "Cargo";
            // 
            // CargoPresetTB
            // 
            CargoPresetTB.BackColor = Color.FromArgb(56, 56, 56);
            CargoPresetTB.ForeColor = Color.FromArgb(230, 230, 230);
            CargoPresetTB.Location = new Point(10, 99);
            CargoPresetTB.Margin = new Padding(4, 3, 4, 3);
            CargoPresetTB.BorderStyle = BorderStyle.FixedSingle;
            CargoPresetTB.Name = "CargoPresetTB";
            CargoPresetTB.ReadOnly = true;
            CargoPresetTB.Size = new Size(254, 23);
            CargoPresetTB.TabIndex = 70;
            // 
            // UseCargoChanceCB
            // 
            UseCargoChanceCB.AutoSize = true;
            UseCargoChanceCB.ForeColor = Color.FromArgb(230, 230, 230);
            UseCargoChanceCB.Location = new Point(13, 40);
            UseCargoChanceCB.Margin = new Padding(4, 3, 4, 3);
            UseCargoChanceCB.Name = "UseCargoChanceCB";
            UseCargoChanceCB.Size = new Size(86, 19);
            UseCargoChanceCB.TabIndex = 73;
            UseCargoChanceCB.Text = "Use chance";
            UseCargoChanceCB.CheckedChanged += UseCargoChanceCB_CheckedChanged;
            // 
            // CarcgoChanceNUD
            // 
            CarcgoChanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            CarcgoChanceNUD.DecimalPlaces = 2;
            CarcgoChanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            CarcgoChanceNUD.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            CarcgoChanceNUD.Location = new Point(154, 37);
            CarcgoChanceNUD.Margin = new Padding(4, 3, 4, 3);
            CarcgoChanceNUD.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            CarcgoChanceNUD.BorderStyle = BorderStyle.None;
            CarcgoChanceNUD.TextAlign = HorizontalAlignment.Right;
            CarcgoChanceNUD.Name = "CarcgoChanceNUD";
            CarcgoChanceNUD.Size = new Size(112, 23);
            CarcgoChanceNUD.TabIndex = 64;
            CarcgoChanceNUD.ValueChanged += CarcgoChanceNUD_ValueChanged;
            // 
            // IsCargoPresetCB
            // 
            IsCargoPresetCB.AutoSize = true;
            IsCargoPresetCB.ForeColor = Color.FromArgb(230, 230, 230);
            IsCargoPresetCB.Location = new Point(13, 74);
            IsCargoPresetCB.Margin = new Padding(4, 3, 4, 3);
            IsCargoPresetCB.Name = "IsCargoPresetCB";
            IsCargoPresetCB.Size = new Size(117, 19);
            IsCargoPresetCB.TabIndex = 62;
            IsCargoPresetCB.Text = "Is Random Preset";
            IsCargoPresetCB.CheckedChanged += IsCargoPresetCB_CheckedChanged;
            // 
            // CargoPresetGB
            // 
            CargoPresetGB.Controls.Add(CargoPresetComboBox);
            CargoPresetGB.Controls.Add(darkButton36);
            CargoPresetGB.Location = new Point(12, 130);
            CargoPresetGB.Margin = new Padding(4, 3, 4, 3);
            CargoPresetGB.Name = "CargoPresetGB";
            CargoPresetGB.Padding = new Padding(4, 3, 4, 3);
            CargoPresetGB.Size = new Size(254, 127);
            CargoPresetGB.TabIndex = 8;
            CargoPresetGB.TabStop = false;
            CargoPresetGB.Text = "Change Cargo Preset";
            // 
            // CargoPresetComboBox
            // 
            CargoPresetComboBox.BackColor = Color.FromArgb(56, 56, 56);
            CargoPresetComboBox.ForeColor = Color.FromArgb(230, 230, 230);
            CargoPresetComboBox.FormattingEnabled = true;
            CargoPresetComboBox.Location = new Point(12, 41);
            CargoPresetComboBox.Margin = new Padding(4, 3, 4, 3);
            CargoPresetComboBox.Name = "CargoPresetComboBox";
            CargoPresetComboBox.Size = new Size(235, 23);
            CargoPresetComboBox.TabIndex = 1;
            // 
            // darkButton36
            // 
            darkButton36.FlatStyle = FlatStyle.Flat;
            darkButton36.Location = new Point(9, 72);
            darkButton36.Margin = new Padding(4, 3, 4, 3);
            darkButton36.BackColor = Color.FromArgb(56, 56, 56);
            darkButton36.FlatAppearance.BorderSize = 0;
            darkButton36.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton36.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton36.UseVisualStyleBackColor = false;
            darkButton36.Name = "darkButton36";
            darkButton36.Size = new Size(238, 31);
            darkButton36.TabIndex = 5;
            darkButton36.Text = "Change Preset";
            darkButton36.Click += darkButton36_Click;
            // 
            // SpawnableTypesCargoControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(CargoGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "SpawnableTypesCargoControl";
            Size = new Size(293, 272);
            CargoGB.ResumeLayout(false);
            CargoGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CarcgoChanceNUD).EndInit();
            CargoPresetGB.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox CargoGB;
        private Day2eEditor.DarkTextBox CargoPresetTB;
        private Day2eEditor.DarkCheckBox UseCargoChanceCB;
        private Day2eEditor.DarkNumericUpDown CarcgoChanceNUD;
        private Day2eEditor.DarkCheckBox IsCargoPresetCB;
        private Day2eEditor.DarkGroupBox CargoPresetGB;
        private Day2eEditor.DarkComboBox CargoPresetComboBox;
        private Button darkButton36;
    }
}
