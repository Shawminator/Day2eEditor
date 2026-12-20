namespace ExpansionPlugin
{
    partial class ExpansionQuestNPCDataGeneralControl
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
            QuestObjectivesBaseInfoGB = new Day2eEditor.DarkGroupBox();
            darkButton36 = new Button();
            NPCLoadoutFileCB = new Day2eEditor.DarkComboBox();
            label5 = new Label();
            DefaultNPCTextTB = new Day2eEditor.DarkTextBox();
            label4 = new Label();
            NPCNameTB = new Day2eEditor.DarkTextBox();
            label3 = new Label();
            ClassNameCB = new Day2eEditor.DarkComboBox();
            label1 = new Label();
            FilenameTB = new Day2eEditor.DarkTextBox();
            darkLabel44 = new Label();
            ConfigVersionNUD = new Day2eEditor.DarkNumericUpDown();
            IDNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel45 = new Label();
            NPCTypeCB = new Day2eEditor.DarkComboBox();
            darkLabel46 = new Label();
            ActiveCB = new Day2eEditor.DarkCheckBox();
            darkLabel47 = new Label();
            label2 = new Label();
            NPCFactionCB = new Day2eEditor.DarkComboBox();
            label6 = new Label();
            QuestObjectivesBaseInfoGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ConfigVersionNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IDNUD).BeginInit();
            SuspendLayout();
            // 
            // QuestObjectivesBaseInfoGB
            // 
            QuestObjectivesBaseInfoGB.Controls.Add(NPCFactionCB);
            QuestObjectivesBaseInfoGB.Controls.Add(label6);
            QuestObjectivesBaseInfoGB.Controls.Add(darkButton36);
            QuestObjectivesBaseInfoGB.Controls.Add(NPCLoadoutFileCB);
            QuestObjectivesBaseInfoGB.Controls.Add(label5);
            QuestObjectivesBaseInfoGB.Controls.Add(DefaultNPCTextTB);
            QuestObjectivesBaseInfoGB.Controls.Add(label4);
            QuestObjectivesBaseInfoGB.Controls.Add(NPCNameTB);
            QuestObjectivesBaseInfoGB.Controls.Add(label3);
            QuestObjectivesBaseInfoGB.Controls.Add(ClassNameCB);
            QuestObjectivesBaseInfoGB.Controls.Add(label1);
            QuestObjectivesBaseInfoGB.Controls.Add(FilenameTB);
            QuestObjectivesBaseInfoGB.Controls.Add(darkLabel44);
            QuestObjectivesBaseInfoGB.Controls.Add(ConfigVersionNUD);
            QuestObjectivesBaseInfoGB.Controls.Add(IDNUD);
            QuestObjectivesBaseInfoGB.Controls.Add(darkLabel45);
            QuestObjectivesBaseInfoGB.Controls.Add(NPCTypeCB);
            QuestObjectivesBaseInfoGB.Controls.Add(darkLabel46);
            QuestObjectivesBaseInfoGB.Controls.Add(ActiveCB);
            QuestObjectivesBaseInfoGB.Controls.Add(darkLabel47);
            QuestObjectivesBaseInfoGB.Controls.Add(label2);
            QuestObjectivesBaseInfoGB.Location = new Point(0, 0);
            QuestObjectivesBaseInfoGB.Margin = new Padding(4, 3, 4, 3);
            QuestObjectivesBaseInfoGB.Name = "QuestObjectivesBaseInfoGB";
            QuestObjectivesBaseInfoGB.Padding = new Padding(4, 3, 4, 3);
            QuestObjectivesBaseInfoGB.Size = new Size(428, 331);
            QuestObjectivesBaseInfoGB.TabIndex = 219;
            QuestObjectivesBaseInfoGB.TabStop = false;
            QuestObjectivesBaseInfoGB.Text = "Base Info";
            // 
            // darkButton36
            // 
            darkButton36.Enabled = false;
            darkButton36.FlatStyle = FlatStyle.Flat;
            darkButton36.Location = new Point(361, 183);
            darkButton36.Margin = new Padding(4, 3, 4, 3);
            darkButton36.BackColor = Color.FromArgb(56, 56, 56);
            darkButton36.FlatAppearance.BorderSize = 0;
            darkButton36.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton36.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton36.UseVisualStyleBackColor = false;
            darkButton36.Name = "darkButton36";
            darkButton36.Size = new Size(48, 24);
            darkButton36.TabIndex = 173;
            darkButton36.Text = "Set";
            darkButton36.Click += darkButton36_Click;
            // 
            // NPCLoadoutFileCB
            // 
            NPCLoadoutFileCB.BackColor = Color.FromArgb(56, 56, 56);
            NPCLoadoutFileCB.ForeColor = Color.FromArgb(230, 230, 230);
            NPCLoadoutFileCB.FormattingEnabled = true;
            NPCLoadoutFileCB.Location = new Point(119, 244);
            NPCLoadoutFileCB.Margin = new Padding(4, 3, 4, 3);
            NPCLoadoutFileCB.Name = "NPCLoadoutFileCB";
            NPCLoadoutFileCB.Size = new Size(289, 23);
            NPCLoadoutFileCB.TabIndex = 171;
            NPCLoadoutFileCB.SelectedIndexChanged += NPCLoadoutFileCB_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(230, 230, 230);
            label5.Location = new Point(12, 247);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(99, 15);
            label5.TabIndex = 172;
            label5.Text = "NPC Loadout File";
            // 
            // DefaultNPCTextTB
            // 
            DefaultNPCTextTB.BackColor = Color.FromArgb(56, 56, 56);
            DefaultNPCTextTB.ForeColor = Color.FromArgb(230, 230, 230);
            DefaultNPCTextTB.Location = new Point(120, 214);
            DefaultNPCTextTB.Margin = new Padding(4, 3, 4, 3);
            DefaultNPCTextTB.BorderStyle = BorderStyle.FixedSingle;
            DefaultNPCTextTB.Name = "DefaultNPCTextTB";
            DefaultNPCTextTB.Size = new Size(289, 23);
            DefaultNPCTextTB.TabIndex = 169;
            DefaultNPCTextTB.TextChanged += DefaultNPCTextTB_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(230, 230, 230);
            label4.Location = new Point(15, 217);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(96, 15);
            label4.TabIndex = 170;
            label4.Text = "Default NPC Text";
            // 
            // NPCNameTB
            // 
            NPCNameTB.BackColor = Color.FromArgb(56, 56, 56);
            NPCNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            NPCNameTB.Location = new Point(120, 184);
            NPCNameTB.Margin = new Padding(4, 3, 4, 3);
            NPCNameTB.BorderStyle = BorderStyle.FixedSingle;
            NPCNameTB.Name = "NPCNameTB";
            NPCNameTB.Size = new Size(233, 23);
            NPCNameTB.TabIndex = 167;
            NPCNameTB.TextChanged += NPCNameTB_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(15, 187);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 168;
            label3.Text = "NPC Name";
            // 
            // ClassNameCB
            // 
            ClassNameCB.BackColor = Color.FromArgb(56, 56, 56);
            ClassNameCB.ForeColor = Color.FromArgb(230, 230, 230);
            ClassNameCB.FormattingEnabled = true;
            ClassNameCB.Location = new Point(120, 154);
            ClassNameCB.Margin = new Padding(4, 3, 4, 3);
            ClassNameCB.Name = "ClassNameCB";
            ClassNameCB.Size = new Size(289, 23);
            ClassNameCB.TabIndex = 165;
            ClassNameCB.SelectedIndexChanged += ClassNameCB_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(15, 157);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 166;
            label1.Text = "ClassName";
            // 
            // FilenameTB
            // 
            FilenameTB.BackColor = Color.FromArgb(56, 56, 56);
            FilenameTB.ForeColor = Color.FromArgb(230, 230, 230);
            FilenameTB.Location = new Point(120, 34);
            FilenameTB.Margin = new Padding(4, 3, 4, 3);
            FilenameTB.BorderStyle = BorderStyle.FixedSingle;
            FilenameTB.Name = "FilenameTB";
            FilenameTB.Size = new Size(289, 23);
            FilenameTB.TabIndex = 110;
            FilenameTB.TextChanged += FilenameTB_TextChanged;
            // 
            // darkLabel44
            // 
            darkLabel44.AutoSize = true;
            darkLabel44.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel44.Location = new Point(15, 37);
            darkLabel44.Margin = new Padding(4, 0, 4, 0);
            darkLabel44.Name = "darkLabel44";
            darkLabel44.Size = new Size(60, 15);
            darkLabel44.TabIndex = 111;
            darkLabel44.Text = "File Name";
            // 
            // ConfigVersionNUD
            // 
            ConfigVersionNUD.BackColor = Color.FromArgb(56, 56, 56);
            ConfigVersionNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ConfigVersionNUD.Location = new Point(120, 65);
            ConfigVersionNUD.Margin = new Padding(4, 3, 4, 3);
            ConfigVersionNUD.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            ConfigVersionNUD.BorderStyle = BorderStyle.None;
            ConfigVersionNUD.TextAlign = HorizontalAlignment.Right;
            ConfigVersionNUD.Name = "ConfigVersionNUD";
            ConfigVersionNUD.ReadOnly = true;
            ConfigVersionNUD.Size = new Size(140, 23);
            ConfigVersionNUD.TabIndex = 106;
            ConfigVersionNUD.ValueChanged += ConfigVersionNUD_ValueChanged;
            // 
            // IDNUD
            // 
            IDNUD.BackColor = Color.FromArgb(56, 56, 56);
            IDNUD.ForeColor = Color.FromArgb(230, 230, 230);
            IDNUD.Location = new Point(120, 95);
            IDNUD.Margin = new Padding(4, 3, 4, 3);
            IDNUD.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            IDNUD.BorderStyle = BorderStyle.None;
            IDNUD.TextAlign = HorizontalAlignment.Right;
            IDNUD.Name = "IDNUD";
            IDNUD.Size = new Size(140, 23);
            IDNUD.TabIndex = 107;
            IDNUD.ValueChanged += IDNUD_ValueChanged;
            // 
            // darkLabel45
            // 
            darkLabel45.AutoSize = true;
            darkLabel45.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel45.Location = new Point(15, 67);
            darkLabel45.Margin = new Padding(4, 0, 4, 0);
            darkLabel45.Name = "darkLabel45";
            darkLabel45.Size = new Size(84, 15);
            darkLabel45.TabIndex = 109;
            darkLabel45.Text = "Config Version";
            // 
            // NPCTypeCB
            // 
            NPCTypeCB.BackColor = Color.FromArgb(56, 56, 56);
            NPCTypeCB.ForeColor = Color.FromArgb(230, 230, 230);
            NPCTypeCB.FormattingEnabled = true;
            NPCTypeCB.Location = new Point(120, 124);
            NPCTypeCB.Margin = new Padding(4, 3, 4, 3);
            NPCTypeCB.Name = "NPCTypeCB";
            NPCTypeCB.Size = new Size(289, 23);
            NPCTypeCB.TabIndex = 128;
            NPCTypeCB.SelectedIndexChanged += NPCTypeCB_SelectedIndexChanged;
            // 
            // darkLabel46
            // 
            darkLabel46.AutoSize = true;
            darkLabel46.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel46.Location = new Point(15, 97);
            darkLabel46.Margin = new Padding(4, 0, 4, 0);
            darkLabel46.Name = "darkLabel46";
            darkLabel46.Size = new Size(18, 15);
            darkLabel46.TabIndex = 108;
            darkLabel46.Text = "ID";
            // 
            // ActiveCB
            // 
            ActiveCB.AutoSize = true;
            ActiveCB.ForeColor = Color.FromArgb(230, 230, 230);
            ActiveCB.Location = new Point(120, 308);
            ActiveCB.Margin = new Padding(4, 3, 4, 3);
            ActiveCB.Name = "ActiveCB";
            ActiveCB.Size = new Size(15, 14);
            ActiveCB.TabIndex = 164;
            ActiveCB.CheckedChanged += ActiveCB_CheckedChanged;
            // 
            // darkLabel47
            // 
            darkLabel47.AutoSize = true;
            darkLabel47.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel47.Location = new Point(15, 127);
            darkLabel47.Margin = new Padding(4, 0, 4, 0);
            darkLabel47.Name = "darkLabel47";
            darkLabel47.Size = new Size(59, 15);
            darkLabel47.TabIndex = 129;
            darkLabel47.Text = "NPC Type";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(15, 307);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 115;
            label2.Text = "Active";
            // 
            // NPCFactionCB
            // 
            NPCFactionCB.BackColor = Color.FromArgb(56, 56, 56);
            NPCFactionCB.ForeColor = Color.FromArgb(230, 230, 230);
            NPCFactionCB.FormattingEnabled = true;
            NPCFactionCB.Location = new Point(120, 274);
            NPCFactionCB.Margin = new Padding(4, 3, 4, 3);
            NPCFactionCB.Name = "NPCFactionCB";
            NPCFactionCB.Size = new Size(289, 23);
            NPCFactionCB.TabIndex = 174;
            NPCFactionCB.SelectedIndexChanged += NPCFactionCB_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(230, 230, 230);
            label6.Location = new Point(15, 277);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(73, 15);
            label6.TabIndex = 175;
            label6.Text = "NPC Faction";
            // 
            // ExpansionQuestNPCDataGeneralControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(QuestObjectivesBaseInfoGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestNPCDataGeneralControl";
            Size = new Size(428, 331);
            QuestObjectivesBaseInfoGB.ResumeLayout(false);
            QuestObjectivesBaseInfoGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ConfigVersionNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)IDNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox QuestObjectivesBaseInfoGB;
        private Day2eEditor.DarkTextBox FilenameTB;
        private Label darkLabel44;
        private Day2eEditor.DarkNumericUpDown ConfigVersionNUD;
        private Day2eEditor.DarkNumericUpDown IDNUD;
        private Label darkLabel45;
        private Day2eEditor.DarkComboBox NPCTypeCB;
        private Label darkLabel46;
        private Day2eEditor.DarkCheckBox ActiveCB;
        private Label darkLabel47;
        private Label label2;
        private Day2eEditor.DarkComboBox NPCLoadoutFileCB;
        private Label label5;
        private Day2eEditor.DarkTextBox DefaultNPCTextTB;
        private Label label4;
        private Day2eEditor.DarkTextBox NPCNameTB;
        private Label label3;
        private Day2eEditor.DarkComboBox ClassNameCB;
        private Label label1;
        private Button darkButton36;
        private Day2eEditor.DarkComboBox NPCFactionCB;
        private Label label6;
    }
}
