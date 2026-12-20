namespace ExpansionPlugin
{
    partial class ExpansionQuestObjectiveTargetConfigControl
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
            ObjectivesTargetGB = new Day2eEditor.DarkGroupBox();
            label2 = new Label();
            label3 = new Label();
            AllowedTargetFactionsCLB = new Day2eEditor.DarkCheckedListBox();
            label1 = new Label();
            darkLabel189 = new Label();
            ObjectivesTargetMinDistanceNUD = new Day2eEditor.DarkNumericUpDown();
            checkBox7 = new Day2eEditor.DarkCheckBox();
            ObjectivesTargetCountSelfKillCB = new Day2eEditor.DarkCheckBox();
            darkLabel123 = new Label();
            ObjectivesTargetAmountNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel122 = new Label();
            ObjectivesTargetMaxDistanceNUD = new Day2eEditor.DarkNumericUpDown();
            ObjectivesTargetGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ObjectivesTargetMinDistanceNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ObjectivesTargetAmountNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ObjectivesTargetMaxDistanceNUD).BeginInit();
            SuspendLayout();
            // 
            // ObjectivesTargetGB
            // 
            ObjectivesTargetGB.Controls.Add(label2);
            ObjectivesTargetGB.Controls.Add(AllowedTargetFactionsCLB);
            ObjectivesTargetGB.Controls.Add(label3);
            ObjectivesTargetGB.Controls.Add(label1);
            ObjectivesTargetGB.Controls.Add(darkLabel189);
            ObjectivesTargetGB.Controls.Add(ObjectivesTargetMinDistanceNUD);
            ObjectivesTargetGB.Controls.Add(checkBox7);
            ObjectivesTargetGB.Controls.Add(ObjectivesTargetCountSelfKillCB);
            ObjectivesTargetGB.Controls.Add(darkLabel123);
            ObjectivesTargetGB.Controls.Add(ObjectivesTargetAmountNUD);
            ObjectivesTargetGB.Controls.Add(darkLabel122);
            ObjectivesTargetGB.Controls.Add(ObjectivesTargetMaxDistanceNUD);
            ObjectivesTargetGB.Location = new Point(0, 0);
            ObjectivesTargetGB.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTargetGB.Name = "ObjectivesTargetGB";
            ObjectivesTargetGB.Padding = new Padding(4, 3, 4, 3);
            ObjectivesTargetGB.Size = new Size(269, 326);
            ObjectivesTargetGB.TabIndex = 292;
            ObjectivesTargetGB.TabStop = false;
            ObjectivesTargetGB.Text = "Target";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(15, 127);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 365;
            label2.Text = "Count Self Kill";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(15, 187);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(137, 15);
            label3.TabIndex = 365;
            label3.Text = "Allowed Target Factions";
            // 
            // AllowedTargetFactionsCLB
            // 
            AllowedTargetFactionsCLB.BackColor = Color.FromArgb(56, 56, 56);
            AllowedTargetFactionsCLB.CheckOnClick = true;
            AllowedTargetFactionsCLB.ForeColor = Color.FromArgb(230, 230, 230);
            AllowedTargetFactionsCLB.FormattingEnabled = true;
            AllowedTargetFactionsCLB.Location = new Point(15, 207);
            AllowedTargetFactionsCLB.Margin = new Padding(4, 3, 4, 3);
            AllowedTargetFactionsCLB.BorderStyle = BorderStyle.None;
            AllowedTargetFactionsCLB.Name = "AllowedTargetFactionsCLB";
            AllowedTargetFactionsCLB.Size = new Size(239, 112);
            AllowedTargetFactionsCLB.TabIndex = 366;
            AllowedTargetFactionsCLB.ItemCheck += AllowedTargetFactionsCLB_ItemCheck;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(15, 157);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 364;
            label1.Text = "Count AI Players";
            // 
            // darkLabel189
            // 
            darkLabel189.AutoSize = true;
            darkLabel189.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel189.Location = new Point(15, 97);
            darkLabel189.Margin = new Padding(4, 0, 4, 0);
            darkLabel189.Name = "darkLabel189";
            darkLabel189.Size = new Size(76, 15);
            darkLabel189.TabIndex = 363;
            darkLabel189.Text = "Min Distance";
            // 
            // ObjectivesTargetMinDistanceNUD
            // 
            ObjectivesTargetMinDistanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            ObjectivesTargetMinDistanceNUD.DecimalPlaces = 2;
            ObjectivesTargetMinDistanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesTargetMinDistanceNUD.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            ObjectivesTargetMinDistanceNUD.Location = new Point(130, 95);
            ObjectivesTargetMinDistanceNUD.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTargetMinDistanceNUD.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            ObjectivesTargetMinDistanceNUD.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            ObjectivesTargetMinDistanceNUD.BorderStyle = BorderStyle.None;
            ObjectivesTargetMinDistanceNUD.TextAlign = HorizontalAlignment.Right;
            ObjectivesTargetMinDistanceNUD.Name = "ObjectivesTargetMinDistanceNUD";
            ObjectivesTargetMinDistanceNUD.Size = new Size(124, 23);
            ObjectivesTargetMinDistanceNUD.TabIndex = 362;
            ObjectivesTargetMinDistanceNUD.ValueChanged += ObjectivesTargetMinDistanceNUD_ValueChanged;
            // 
            // checkBox7
            // 
            checkBox7.AutoSize = true;
            checkBox7.ForeColor = Color.FromArgb(230, 230, 230);
            checkBox7.Location = new Point(130, 158);
            checkBox7.Margin = new Padding(4, 3, 4, 3);
            checkBox7.Name = "checkBox7";
            checkBox7.Size = new Size(15, 14);
            checkBox7.TabIndex = 356;
            checkBox7.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // ObjectivesTargetCountSelfKillCB
            // 
            ObjectivesTargetCountSelfKillCB.AutoSize = true;
            ObjectivesTargetCountSelfKillCB.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesTargetCountSelfKillCB.Location = new Point(130, 128);
            ObjectivesTargetCountSelfKillCB.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTargetCountSelfKillCB.Name = "ObjectivesTargetCountSelfKillCB";
            ObjectivesTargetCountSelfKillCB.Size = new Size(15, 14);
            ObjectivesTargetCountSelfKillCB.TabIndex = 355;
            ObjectivesTargetCountSelfKillCB.CheckedChanged += ObjectivesTargetCountSelfKillCB_CheckedChanged;
            // 
            // darkLabel123
            // 
            darkLabel123.AutoSize = true;
            darkLabel123.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel123.Location = new Point(15, 37);
            darkLabel123.Margin = new Padding(4, 0, 4, 0);
            darkLabel123.Name = "darkLabel123";
            darkLabel123.Size = new Size(51, 15);
            darkLabel123.TabIndex = 342;
            darkLabel123.Text = "Amount";
            // 
            // ObjectivesTargetAmountNUD
            // 
            ObjectivesTargetAmountNUD.BackColor = Color.FromArgb(56, 56, 56);
            ObjectivesTargetAmountNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesTargetAmountNUD.Location = new Point(130, 35);
            ObjectivesTargetAmountNUD.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTargetAmountNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            ObjectivesTargetAmountNUD.BorderStyle = BorderStyle.None;
            ObjectivesTargetAmountNUD.TextAlign = HorizontalAlignment.Right;
            ObjectivesTargetAmountNUD.Name = "ObjectivesTargetAmountNUD";
            ObjectivesTargetAmountNUD.Size = new Size(124, 23);
            ObjectivesTargetAmountNUD.TabIndex = 341;
            ObjectivesTargetAmountNUD.ValueChanged += ObjectivesTargetAmountNUD_ValueChanged;
            // 
            // darkLabel122
            // 
            darkLabel122.AutoSize = true;
            darkLabel122.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel122.Location = new Point(15, 67);
            darkLabel122.Margin = new Padding(4, 0, 4, 0);
            darkLabel122.Name = "darkLabel122";
            darkLabel122.Size = new Size(77, 15);
            darkLabel122.TabIndex = 340;
            darkLabel122.Text = "Max Distance";
            // 
            // ObjectivesTargetMaxDistanceNUD
            // 
            ObjectivesTargetMaxDistanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            ObjectivesTargetMaxDistanceNUD.DecimalPlaces = 2;
            ObjectivesTargetMaxDistanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesTargetMaxDistanceNUD.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            ObjectivesTargetMaxDistanceNUD.Location = new Point(130, 65);
            ObjectivesTargetMaxDistanceNUD.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTargetMaxDistanceNUD.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            ObjectivesTargetMaxDistanceNUD.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            ObjectivesTargetMaxDistanceNUD.BorderStyle = BorderStyle.None;
            ObjectivesTargetMaxDistanceNUD.TextAlign = HorizontalAlignment.Right;
            ObjectivesTargetMaxDistanceNUD.Name = "ObjectivesTargetMaxDistanceNUD";
            ObjectivesTargetMaxDistanceNUD.Size = new Size(124, 23);
            ObjectivesTargetMaxDistanceNUD.TabIndex = 339;
            ObjectivesTargetMaxDistanceNUD.ValueChanged += ObjectivesTargetMaxDistanceNUD_ValueChanged;
            // 
            // ExpansionQuestObjectiveTargetConfigControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(ObjectivesTargetGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestObjectiveTargetConfigControl";
            Size = new Size(269, 326);
            ObjectivesTargetGB.ResumeLayout(false);
            ObjectivesTargetGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ObjectivesTargetMinDistanceNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)ObjectivesTargetAmountNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)ObjectivesTargetMaxDistanceNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox ObjectivesTargetGB;
        private Label darkLabel189;
        private Day2eEditor.DarkNumericUpDown ObjectivesTargetMinDistanceNUD;
        private Day2eEditor.DarkCheckBox checkBox7;
        private Day2eEditor.DarkCheckBox ObjectivesTargetCountSelfKillCB;
        private Label darkLabel123;
        private Day2eEditor.DarkNumericUpDown ObjectivesTargetAmountNUD;
        private Label darkLabel122;
        private Day2eEditor.DarkNumericUpDown ObjectivesTargetMaxDistanceNUD;
        private Label label2;
        private Label label1;
        private Label label3;
        private Day2eEditor.DarkCheckedListBox AllowedTargetFactionsCLB;
    }
}
