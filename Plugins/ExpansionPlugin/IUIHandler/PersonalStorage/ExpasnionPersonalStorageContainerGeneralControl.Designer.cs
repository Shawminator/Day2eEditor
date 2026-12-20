namespace ExpansionPlugin
{
    partial class ExpasnionPersonalStorageContainerGeneralControl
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
            FileNameTB = new Day2eEditor.DarkTextBox();
            label1 = new Label();
            IconCB = new Day2eEditor.DarkComboBox();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            QuestIDCB = new Day2eEditor.DarkComboBox();
            FactionCB = new Day2eEditor.DarkComboBox();
            darkLabel283 = new Label();
            IsGlobalStorageCB = new Day2eEditor.DarkCheckBox();
            darkLabel282 = new Label();
            ReputationNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel281 = new Label();
            darkLabel280 = new Label();
            darkLabel274 = new Label();
            StorageIDNUD = new Day2eEditor.DarkNumericUpDown();
            PSClassNameTB = new Day2eEditor.DarkTextBox();
            darkLabel275 = new Label();
            PSDisplayNameTB = new Day2eEditor.DarkTextBox();
            darkLabel276 = new Label();
            darkLabel277 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ReputationNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)StorageIDNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(FileNameTB);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(IconCB);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(QuestIDCB);
            groupBox1.Controls.Add(FactionCB);
            groupBox1.Controls.Add(darkLabel283);
            groupBox1.Controls.Add(IsGlobalStorageCB);
            groupBox1.Controls.Add(darkLabel282);
            groupBox1.Controls.Add(ReputationNUD);
            groupBox1.Controls.Add(darkLabel281);
            groupBox1.Controls.Add(darkLabel280);
            groupBox1.Controls.Add(darkLabel274);
            groupBox1.Controls.Add(StorageIDNUD);
            groupBox1.Controls.Add(PSClassNameTB);
            groupBox1.Controls.Add(darkLabel275);
            groupBox1.Controls.Add(PSDisplayNameTB);
            groupBox1.Controls.Add(darkLabel276);
            groupBox1.Controls.Add(darkLabel277);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(631, 451);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "General";
            // 
            // FileNameTB
            // 
            FileNameTB.BackColor = Color.FromArgb(56, 56, 56);
            FileNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            FileNameTB.Location = new Point(135, 34);
            FileNameTB.Margin = new Padding(4, 3, 4, 3);
            FileNameTB.BorderStyle = BorderStyle.FixedSingle;
            FileNameTB.Name = "FileNameTB";
            FileNameTB.Size = new Size(477, 23);
            FileNameTB.TabIndex = 203;
            FileNameTB.TextChanged += FileNameTB_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(15, 37);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 202;
            label1.Text = "Filename";
            // 
            // IconCB
            // 
            IconCB.BackColor = Color.FromArgb(56, 56, 56);
            IconCB.ForeColor = Color.FromArgb(230, 230, 230);
            IconCB.FormattingEnabled = true;
            IconCB.Location = new Point(135, 154);
            IconCB.Margin = new Padding(4, 3, 4, 3);
            IconCB.Name = "IconCB";
            IconCB.Size = new Size(477, 23);
            IconCB.TabIndex = 201;
            IconCB.SelectedIndexChanged += IconCB_SelectedIndexChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(135, 187);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(128, 128);
            pictureBox1.TabIndex = 200;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(15, 187);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 199;
            label2.Text = "Icon Preview";
            // 
            // QuestIDCB
            // 
            QuestIDCB.BackColor = Color.FromArgb(56, 56, 56);
            QuestIDCB.ForeColor = Color.FromArgb(230, 230, 230);
            QuestIDCB.FormattingEnabled = true;
            QuestIDCB.Location = new Point(135, 328);
            QuestIDCB.Margin = new Padding(4, 3, 4, 3);
            QuestIDCB.Name = "QuestIDCB";
            QuestIDCB.Size = new Size(477, 23);
            QuestIDCB.TabIndex = 59;
            QuestIDCB.SelectedIndexChanged += QuestIDCB_SelectedIndexChanged;
            // 
            // FactionCB
            // 
            FactionCB.BackColor = Color.FromArgb(56, 56, 56);
            FactionCB.ForeColor = Color.FromArgb(230, 230, 230);
            FactionCB.FormattingEnabled = true;
            FactionCB.Location = new Point(135, 388);
            FactionCB.Margin = new Padding(4, 3, 4, 3);
            FactionCB.Name = "FactionCB";
            FactionCB.Size = new Size(477, 23);
            FactionCB.TabIndex = 56;
            FactionCB.SelectedIndexChanged += FactionCB_SelectedIndexChanged;
            // 
            // darkLabel283
            // 
            darkLabel283.AutoSize = true;
            darkLabel283.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel283.Location = new Point(16, 421);
            darkLabel283.Margin = new Padding(4, 0, 4, 0);
            darkLabel283.Name = "darkLabel283";
            darkLabel283.Size = new Size(95, 15);
            darkLabel283.TabIndex = 57;
            darkLabel283.Text = "Is Global Storage";
            // 
            // IsGlobalStorageCB
            // 
            IsGlobalStorageCB.AutoSize = true;
            IsGlobalStorageCB.Location = new Point(135, 422);
            IsGlobalStorageCB.Margin = new Padding(4, 3, 4, 3);
            IsGlobalStorageCB.Name = "IsGlobalStorageCB";
            IsGlobalStorageCB.Size = new Size(15, 14);
            IsGlobalStorageCB.TabIndex = 58;
            IsGlobalStorageCB.CheckedChanged += IsGlobalStorageCB_CheckedChanged;
            // 
            // darkLabel282
            // 
            darkLabel282.AutoSize = true;
            darkLabel282.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel282.Location = new Point(16, 391);
            darkLabel282.Margin = new Padding(4, 0, 4, 0);
            darkLabel282.Name = "darkLabel282";
            darkLabel282.Size = new Size(46, 15);
            darkLabel282.TabIndex = 55;
            darkLabel282.Text = "Faction";
            // 
            // ReputationNUD
            // 
            ReputationNUD.BackColor = Color.FromArgb(56, 56, 56);
            ReputationNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ReputationNUD.Location = new Point(135, 359);
            ReputationNUD.Margin = new Padding(4, 3, 4, 3);
            ReputationNUD.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            ReputationNUD.BorderStyle = BorderStyle.None;
            ReputationNUD.TextAlign = HorizontalAlignment.Right;
            ReputationNUD.Name = "ReputationNUD";
            ReputationNUD.Size = new Size(160, 23);
            ReputationNUD.TabIndex = 54;
            ReputationNUD.ValueChanged += ReputationNUD_ValueChanged;
            // 
            // darkLabel281
            // 
            darkLabel281.AutoSize = true;
            darkLabel281.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel281.Location = new Point(16, 361);
            darkLabel281.Margin = new Padding(4, 0, 4, 0);
            darkLabel281.Name = "darkLabel281";
            darkLabel281.Size = new Size(65, 15);
            darkLabel281.TabIndex = 53;
            darkLabel281.Text = "Reputation";
            // 
            // darkLabel280
            // 
            darkLabel280.AutoSize = true;
            darkLabel280.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel280.Location = new Point(16, 331);
            darkLabel280.Margin = new Padding(4, 0, 4, 0);
            darkLabel280.Name = "darkLabel280";
            darkLabel280.Size = new Size(49, 15);
            darkLabel280.TabIndex = 51;
            darkLabel280.Text = "QuestID";
            // 
            // darkLabel274
            // 
            darkLabel274.AutoSize = true;
            darkLabel274.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel274.Location = new Point(15, 67);
            darkLabel274.Margin = new Padding(4, 0, 4, 0);
            darkLabel274.Name = "darkLabel274";
            darkLabel274.Size = new Size(58, 15);
            darkLabel274.TabIndex = 35;
            darkLabel274.Text = "StorageID";
            // 
            // StorageIDNUD
            // 
            StorageIDNUD.BackColor = Color.FromArgb(56, 56, 56);
            StorageIDNUD.ForeColor = Color.FromArgb(230, 230, 230);
            StorageIDNUD.Location = new Point(135, 65);
            StorageIDNUD.Margin = new Padding(4, 3, 4, 3);
            StorageIDNUD.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            StorageIDNUD.BorderStyle = BorderStyle.None;
            StorageIDNUD.TextAlign = HorizontalAlignment.Right;
            StorageIDNUD.Name = "StorageIDNUD";
            StorageIDNUD.ReadOnly = true;
            StorageIDNUD.Size = new Size(159, 23);
            StorageIDNUD.TabIndex = 36;
            StorageIDNUD.ValueChanged += StorageIDNUD_ValueChanged;
            // 
            // PSClassNameTB
            // 
            PSClassNameTB.BackColor = Color.FromArgb(56, 56, 56);
            PSClassNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            PSClassNameTB.Location = new Point(135, 94);
            PSClassNameTB.Margin = new Padding(4, 3, 4, 3);
            PSClassNameTB.BorderStyle = BorderStyle.FixedSingle;
            PSClassNameTB.Name = "PSClassNameTB";
            PSClassNameTB.Size = new Size(477, 23);
            PSClassNameTB.TabIndex = 38;
            PSClassNameTB.TextChanged += PSClassNameTB_TextChanged;
            // 
            // darkLabel275
            // 
            darkLabel275.AutoSize = true;
            darkLabel275.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel275.Location = new Point(15, 97);
            darkLabel275.Margin = new Padding(4, 0, 4, 0);
            darkLabel275.Name = "darkLabel275";
            darkLabel275.Size = new Size(66, 15);
            darkLabel275.TabIndex = 37;
            darkLabel275.Text = "ClassName";
            // 
            // PSDisplayNameTB
            // 
            PSDisplayNameTB.BackColor = Color.FromArgb(56, 56, 56);
            PSDisplayNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            PSDisplayNameTB.Location = new Point(135, 124);
            PSDisplayNameTB.Margin = new Padding(4, 3, 4, 3);
            PSDisplayNameTB.BorderStyle = BorderStyle.FixedSingle;
            PSDisplayNameTB.Name = "PSDisplayNameTB";
            PSDisplayNameTB.Size = new Size(477, 23);
            PSDisplayNameTB.TabIndex = 40;
            PSDisplayNameTB.TextChanged += PSDisplayNameTB_TextChanged;
            // 
            // darkLabel276
            // 
            darkLabel276.AutoSize = true;
            darkLabel276.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel276.Location = new Point(15, 127);
            darkLabel276.Margin = new Padding(4, 0, 4, 0);
            darkLabel276.Name = "darkLabel276";
            darkLabel276.Size = new Size(77, 15);
            darkLabel276.TabIndex = 39;
            darkLabel276.Text = "DisplayName";
            // 
            // darkLabel277
            // 
            darkLabel277.AutoSize = true;
            darkLabel277.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel277.Location = new Point(15, 157);
            darkLabel277.Margin = new Padding(4, 0, 4, 0);
            darkLabel277.Name = "darkLabel277";
            darkLabel277.Size = new Size(68, 15);
            darkLabel277.TabIndex = 41;
            darkLabel277.Text = "DisplayIcon";
            // 
            // ExpasnionPersonalStorageContainerGeneralControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpasnionPersonalStorageContainerGeneralControl";
            Size = new Size(631, 451);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ReputationNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)StorageIDNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label darkLabel274;
        private Day2eEditor.DarkNumericUpDown StorageIDNUD;
        private Day2eEditor.DarkTextBox PSClassNameTB;
        private Label darkLabel275;
        private Day2eEditor.DarkTextBox PSDisplayNameTB;
        private Label darkLabel276;
        private Label darkLabel277;
        private Day2eEditor.DarkComboBox QuestIDCB;
        private Day2eEditor.DarkComboBox FactionCB;
        private Label darkLabel283;
        private Day2eEditor.DarkCheckBox IsGlobalStorageCB;
        private Label darkLabel282;
        private Day2eEditor.DarkNumericUpDown ReputationNUD;
        private Label darkLabel281;
        private Label darkLabel280;
        private PictureBox pictureBox1;
        private Label label2;
        private Day2eEditor.DarkComboBox IconCB;
        private Day2eEditor.DarkTextBox FileNameTB;
        private Label label1;
    }
}
