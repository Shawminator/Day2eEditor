namespace EconomyPlugin
{
    partial class RandompresetsAttchmentsControl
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
            RandomPresetAttchemntNameTB = new Day2eEditor.DarkTextBox();
            RandomPresetAttachmentChanceNUD = new Day2eEditor.DarkNumericUpDown();
            label23 = new Label();
            economyGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RandomPresetAttachmentChanceNUD).BeginInit();
            SuspendLayout();
            // 
            // economyGB
            // 
            economyGB.Controls.Add(RandomPresetAttchemntNameTB);
            economyGB.Controls.Add(RandomPresetAttachmentChanceNUD);
            economyGB.Controls.Add(label23);
            economyGB.Location = new Point(0, 0);
            economyGB.Name = "economyGB";
            economyGB.Size = new Size(246, 96);
            economyGB.TabIndex = 0;
            economyGB.TabStop = false;
            economyGB.Text = "Item";
            // 
            // RandomPresetAttchemntNameTB
            // 
            RandomPresetAttchemntNameTB.BackColor = Color.FromArgb(56, 56, 56);
            RandomPresetAttchemntNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            RandomPresetAttchemntNameTB.Location = new Point(15, 34);
            RandomPresetAttchemntNameTB.Margin = new Padding(4, 3, 4, 3);
            RandomPresetAttchemntNameTB.BorderStyle = BorderStyle.FixedSingle;
            RandomPresetAttchemntNameTB.Name = "RandomPresetAttchemntNameTB";
            RandomPresetAttchemntNameTB.Size = new Size(218, 23);
            RandomPresetAttchemntNameTB.TabIndex = 61;
            RandomPresetAttchemntNameTB.TextChanged += RandomPresetItemNameTB_TextChanged;
            // 
            // RandomPresetAttachmentChanceNUD
            // 
            RandomPresetAttachmentChanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            RandomPresetAttachmentChanceNUD.DecimalPlaces = 2;
            RandomPresetAttachmentChanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RandomPresetAttachmentChanceNUD.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            RandomPresetAttachmentChanceNUD.Location = new Point(117, 63);
            RandomPresetAttachmentChanceNUD.Margin = new Padding(4, 3, 4, 3);
            RandomPresetAttachmentChanceNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            RandomPresetAttachmentChanceNUD.BorderStyle = BorderStyle.None;
            RandomPresetAttachmentChanceNUD.TextAlign = HorizontalAlignment.Right;
            RandomPresetAttachmentChanceNUD.Name = "RandomPresetAttachmentChanceNUD";
            RandomPresetAttachmentChanceNUD.Size = new Size(116, 23);
            RandomPresetAttachmentChanceNUD.TabIndex = 63;
            RandomPresetAttachmentChanceNUD.ValueChanged += RandomPresetItemChanceNUD_ValueChanged;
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
            // RandompresetsAttchments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(economyGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "RandompresetsAttchments";
            Size = new Size(252, 102);
            economyGB.ResumeLayout(false);
            economyGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RandomPresetAttachmentChanceNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox economyGB;
        private Day2eEditor.DarkTextBox RandomPresetAttchemntNameTB;
        private Day2eEditor.DarkNumericUpDown RandomPresetAttachmentChanceNUD;
        private Label label23;
    }
}
