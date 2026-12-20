namespace EconomyPlugin
{
    partial class SpawnableTypesAttachmentsControl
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
            AttachmentGB = new Day2eEditor.DarkGroupBox();
            UseAttachmentchanceCB = new Day2eEditor.DarkCheckBox();
            AttachemntTB = new Day2eEditor.DarkTextBox();
            AttachmentchanceNUD = new Day2eEditor.DarkNumericUpDown();
            AttachmentPresetGB = new Day2eEditor.DarkGroupBox();
            AttachmentPresetComboBox = new Day2eEditor.DarkComboBox();
            darkButton37 = new Button();
            isAttchmentIsPresetCB = new Day2eEditor.DarkCheckBox();
            AttachmentGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)AttachmentchanceNUD).BeginInit();
            AttachmentPresetGB.SuspendLayout();
            SuspendLayout();
            // 
            // AttachmentGB
            // 
            AttachmentGB.Controls.Add(UseAttachmentchanceCB);
            AttachmentGB.Controls.Add(AttachemntTB);
            AttachmentGB.Controls.Add(AttachmentchanceNUD);
            AttachmentGB.Controls.Add(AttachmentPresetGB);
            AttachmentGB.Controls.Add(isAttchmentIsPresetCB);
            AttachmentGB.Location = new Point(0, 0);
            AttachmentGB.Margin = new Padding(4, 3, 4, 3);
            AttachmentGB.Name = "AttachmentGB";
            AttachmentGB.Padding = new Padding(4, 3, 4, 3);
            AttachmentGB.Size = new Size(282, 264);
            AttachmentGB.TabIndex = 67;
            AttachmentGB.TabStop = false;
            AttachmentGB.Text = "Attachments";
            // 
            // UseAttachmentchanceCB
            // 
            UseAttachmentchanceCB.AutoSize = true;
            UseAttachmentchanceCB.ForeColor = Color.FromArgb(230, 230, 230);
            UseAttachmentchanceCB.Location = new Point(13, 40);
            UseAttachmentchanceCB.Margin = new Padding(4, 3, 4, 3);
            UseAttachmentchanceCB.Name = "UseAttachmentchanceCB";
            UseAttachmentchanceCB.Size = new Size(86, 19);
            UseAttachmentchanceCB.TabIndex = 74;
            UseAttachmentchanceCB.Text = "Use chance";
            UseAttachmentchanceCB.CheckedChanged += UseAttachmentchanceCB_CheckedChanged;
            // 
            // AttachemntTB
            // 
            AttachemntTB.BackColor = Color.FromArgb(56, 56, 56);
            AttachemntTB.ForeColor = Color.FromArgb(230, 230, 230);
            AttachemntTB.Location = new Point(10, 99);
            AttachemntTB.Margin = new Padding(4, 3, 4, 3);
            AttachemntTB.BorderStyle = BorderStyle.FixedSingle;
            AttachemntTB.Name = "AttachemntTB";
            AttachemntTB.ReadOnly = true;
            AttachemntTB.Size = new Size(254, 23);
            AttachemntTB.TabIndex = 71;
            // 
            // AttachmentchanceNUD
            // 
            AttachmentchanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            AttachmentchanceNUD.DecimalPlaces = 2;
            AttachmentchanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            AttachmentchanceNUD.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            AttachmentchanceNUD.Location = new Point(154, 37);
            AttachmentchanceNUD.Margin = new Padding(4, 3, 4, 3);
            AttachmentchanceNUD.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            AttachmentchanceNUD.BorderStyle = BorderStyle.None;
            AttachmentchanceNUD.TextAlign = HorizontalAlignment.Right;
            AttachmentchanceNUD.Name = "AttachmentchanceNUD";
            AttachmentchanceNUD.Size = new Size(111, 23);
            AttachmentchanceNUD.TabIndex = 64;
            AttachmentchanceNUD.ValueChanged += AttachmentchanceNUD_ValueChanged;
            // 
            // AttachmentPresetGB
            // 
            AttachmentPresetGB.Controls.Add(AttachmentPresetComboBox);
            AttachmentPresetGB.Controls.Add(darkButton37);
            AttachmentPresetGB.Location = new Point(12, 130);
            AttachmentPresetGB.Margin = new Padding(4, 3, 4, 3);
            AttachmentPresetGB.Name = "AttachmentPresetGB";
            AttachmentPresetGB.Padding = new Padding(4, 3, 4, 3);
            AttachmentPresetGB.Size = new Size(254, 127);
            AttachmentPresetGB.TabIndex = 8;
            AttachmentPresetGB.TabStop = false;
            AttachmentPresetGB.Text = "Change Attachment Preset";
            // 
            // AttachmentPresetComboBox
            // 
            AttachmentPresetComboBox.BackColor = Color.FromArgb(56, 56, 56);
            AttachmentPresetComboBox.ForeColor = Color.FromArgb(230, 230, 230);
            AttachmentPresetComboBox.FormattingEnabled = true;
            AttachmentPresetComboBox.Location = new Point(12, 41);
            AttachmentPresetComboBox.Margin = new Padding(4, 3, 4, 3);
            AttachmentPresetComboBox.Name = "AttachmentPresetComboBox";
            AttachmentPresetComboBox.Size = new Size(235, 23);
            AttachmentPresetComboBox.TabIndex = 1;
            // 
            // darkButton37
            // 
            darkButton37.FlatStyle = FlatStyle.Flat;
            darkButton37.Location = new Point(9, 72);
            darkButton37.Margin = new Padding(4, 3, 4, 3);
            darkButton37.BackColor = Color.FromArgb(56, 56, 56);
            darkButton37.FlatAppearance.BorderSize = 0;
            darkButton37.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton37.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton37.UseVisualStyleBackColor = false;
            darkButton37.Name = "darkButton37";
            darkButton37.Size = new Size(238, 31);
            darkButton37.TabIndex = 5;
            darkButton37.Text = "Change Preset";
            darkButton37.Click += darkButton37_Click;
            // 
            // isAttchmentIsPresetCB
            // 
            isAttchmentIsPresetCB.AutoSize = true;
            isAttchmentIsPresetCB.ForeColor = Color.FromArgb(230, 230, 230);
            isAttchmentIsPresetCB.Location = new Point(13, 74);
            isAttchmentIsPresetCB.Margin = new Padding(4, 3, 4, 3);
            isAttchmentIsPresetCB.Name = "isAttchmentIsPresetCB";
            isAttchmentIsPresetCB.Size = new Size(117, 19);
            isAttchmentIsPresetCB.TabIndex = 62;
            isAttchmentIsPresetCB.Text = "Is Random Preset";
            isAttchmentIsPresetCB.CheckedChanged += isAttchmentIsPresetCB_CheckedChanged;
            // 
            // SpawnableTypesAttachmentsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(AttachmentGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "SpawnableTypesAttachmentsControl";
            Size = new Size(294, 278);
            AttachmentGB.ResumeLayout(false);
            AttachmentGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)AttachmentchanceNUD).EndInit();
            AttachmentPresetGB.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox AttachmentGB;
        private Day2eEditor.DarkCheckBox UseAttachmentchanceCB;
        private Day2eEditor.DarkTextBox AttachemntTB;
        private Day2eEditor.DarkNumericUpDown AttachmentchanceNUD;
        private Day2eEditor.DarkGroupBox AttachmentPresetGB;
        private Day2eEditor.DarkComboBox AttachmentPresetComboBox;
        private Button darkButton37;
        private Day2eEditor.DarkCheckBox isAttchmentIsPresetCB;
    }
}
