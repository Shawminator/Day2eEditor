namespace EconomyPlugin
{
    partial class RandomPresetItemControl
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
            economyGB = new Day2eEditor.DarkGroupBox();
            darkButton60 = new Button();
            RandomPresetItemNameTB = new Day2eEditor.DarkTextBox();
            RandomPresetItemChanceNUD = new Day2eEditor.DarkNumericUpDown();
            label23 = new Label();
            economyGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RandomPresetItemChanceNUD).BeginInit();
            SuspendLayout();
            // 
            // economyGB
            // 
            economyGB.Controls.Add(darkButton60);
            economyGB.Controls.Add(RandomPresetItemNameTB);
            economyGB.Controls.Add(RandomPresetItemChanceNUD);
            economyGB.Controls.Add(label23);
            economyGB.Location = new Point(0, 0);
            economyGB.Name = "economyGB";
            economyGB.Size = new Size(246, 127);
            economyGB.TabIndex = 0;
            economyGB.TabStop = false;
            economyGB.Text = "Item";
            // 
            // darkButton60
            // 
            darkButton60.FlatStyle = FlatStyle.Flat;
            darkButton60.Location = new Point(15, 92);
            darkButton60.Margin = new Padding(4, 3, 4, 3);
            darkButton60.BackColor = Color.FromArgb(56, 56, 56);
            darkButton60.FlatAppearance.BorderSize = 0;
            darkButton60.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton60.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton60.UseVisualStyleBackColor = false;
            darkButton60.Name = "darkButton60";
            darkButton60.Size = new Size(218, 25);
            darkButton60.TabIndex = 81;
            darkButton60.Text = "Change Item";
            darkButton60.Click += darkButton60_Click;
            // 
            // RandomPresetItemNameTB
            // 
            RandomPresetItemNameTB.BackColor = Color.FromArgb(56, 56, 56);
            RandomPresetItemNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            RandomPresetItemNameTB.Location = new Point(15, 34);
            RandomPresetItemNameTB.Margin = new Padding(4, 3, 4, 3);
            RandomPresetItemNameTB.BorderStyle = BorderStyle.FixedSingle;
            RandomPresetItemNameTB.Name = "RandomPresetItemNameTB";
            RandomPresetItemNameTB.Size = new Size(218, 23);
            RandomPresetItemNameTB.TabIndex = 61;
            RandomPresetItemNameTB.TextChanged += RandomPresetItemNameTB_TextChanged;
            // 
            // RandomPresetItemChanceNUD
            // 
            RandomPresetItemChanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            RandomPresetItemChanceNUD.DecimalPlaces = 2;
            RandomPresetItemChanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RandomPresetItemChanceNUD.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            RandomPresetItemChanceNUD.Location = new Point(117, 63);
            RandomPresetItemChanceNUD.Margin = new Padding(4, 3, 4, 3);
            RandomPresetItemChanceNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            RandomPresetItemChanceNUD.BorderStyle = BorderStyle.None;
            RandomPresetItemChanceNUD.TextAlign = HorizontalAlignment.Right;
            RandomPresetItemChanceNUD.Name = "RandomPresetItemChanceNUD";
            RandomPresetItemChanceNUD.Size = new Size(116, 23);
            RandomPresetItemChanceNUD.TabIndex = 63;
            RandomPresetItemChanceNUD.ValueChanged += RandomPresetItemChanceNUD_ValueChanged;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.ForeColor = Color.FromArgb(230, 230, 230);
            label23.Location = new Point(15, 65);
            label23.Margin = new Padding(4, 0, 4, 0);
            label23.Name = "label23";
            label23.Size = new Size(82, 15);
            label23.TabIndex = 62;
            label23.Text = "Preset Chance";
            // 
            // RandomPresetItemControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(economyGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "RandomPresetItemControl";
            Size = new Size(252, 137);
            economyGB.ResumeLayout(false);
            economyGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RandomPresetItemChanceNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox economyGB;
        private Day2eEditor.DarkTextBox RandomPresetItemNameTB;
        private Day2eEditor.DarkNumericUpDown RandomPresetItemChanceNUD;
        private Label label23;
        private Button darkButton60;
    }
}
