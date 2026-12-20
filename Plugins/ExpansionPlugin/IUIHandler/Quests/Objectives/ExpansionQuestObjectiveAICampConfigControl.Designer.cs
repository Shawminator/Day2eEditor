namespace ExpansionPlugin
{
    partial class ExpansionQuestObjectiveAICampConfigControl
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
            ObjectivesTresureHuntGB = new Day2eEditor.DarkGroupBox();
            darkLabel100 = new Label();
            QuestObjectovesInfectedDeletionRadiusNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel64 = new Label();
            darkLabel65 = new Label();
            ObjectivesAICampMinDistanceNUD = new Day2eEditor.DarkNumericUpDown();
            ObjectivesAICampMaxDistanceNUD = new Day2eEditor.DarkNumericUpDown();
            ObjectivesTresureHuntGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)QuestObjectovesInfectedDeletionRadiusNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ObjectivesAICampMinDistanceNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ObjectivesAICampMaxDistanceNUD).BeginInit();
            SuspendLayout();
            // 
            // ObjectivesTresureHuntGB
            // 
            ObjectivesTresureHuntGB.Controls.Add(darkLabel100);
            ObjectivesTresureHuntGB.Controls.Add(QuestObjectovesInfectedDeletionRadiusNUD);
            ObjectivesTresureHuntGB.Controls.Add(darkLabel64);
            ObjectivesTresureHuntGB.Controls.Add(darkLabel65);
            ObjectivesTresureHuntGB.Controls.Add(ObjectivesAICampMinDistanceNUD);
            ObjectivesTresureHuntGB.Controls.Add(ObjectivesAICampMaxDistanceNUD);
            ObjectivesTresureHuntGB.Location = new Point(0, 0);
            ObjectivesTresureHuntGB.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTresureHuntGB.Name = "ObjectivesTresureHuntGB";
            ObjectivesTresureHuntGB.Padding = new Padding(4, 3, 4, 3);
            ObjectivesTresureHuntGB.Size = new Size(318, 118);
            ObjectivesTresureHuntGB.TabIndex = 240;
            ObjectivesTresureHuntGB.TabStop = false;
            ObjectivesTresureHuntGB.Text = "Action";
            // 
            // darkLabel100
            // 
            darkLabel100.AutoSize = true;
            darkLabel100.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel100.Location = new Point(15, 25);
            darkLabel100.Margin = new Padding(4, 0, 4, 0);
            darkLabel100.Name = "darkLabel100";
            darkLabel100.Size = new Size(135, 15);
            darkLabel100.TabIndex = 279;
            darkLabel100.Text = "Infected Deletion Radius";
            // 
            // QuestObjectovesInfectedDeletionRadiusNUD
            // 
            QuestObjectovesInfectedDeletionRadiusNUD.BackColor = Color.FromArgb(56, 56, 56);
            QuestObjectovesInfectedDeletionRadiusNUD.ForeColor = Color.FromArgb(230, 230, 230);
            QuestObjectovesInfectedDeletionRadiusNUD.Location = new Point(174, 23);
            QuestObjectovesInfectedDeletionRadiusNUD.Margin = new Padding(4, 3, 4, 3);
            QuestObjectovesInfectedDeletionRadiusNUD.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            QuestObjectovesInfectedDeletionRadiusNUD.BorderStyle = BorderStyle.FixedSingle;
            QuestObjectovesInfectedDeletionRadiusNUD.Name = "QuestObjectovesInfectedDeletionRadiusNUD";
            QuestObjectovesInfectedDeletionRadiusNUD.Size = new Size(124, 23);
            QuestObjectovesInfectedDeletionRadiusNUD.TabIndex = 278;
            QuestObjectovesInfectedDeletionRadiusNUD.TextAlign = HorizontalAlignment.Center;
            QuestObjectovesInfectedDeletionRadiusNUD.ValueChanged += QuestObjectovesInfectedDeletionRadiusNUD_ValueChanged;
            // 
            // darkLabel64
            // 
            darkLabel64.AutoSize = true;
            darkLabel64.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel64.Location = new Point(15, 85);
            darkLabel64.Margin = new Padding(4, 0, 4, 0);
            darkLabel64.Name = "darkLabel64";
            darkLabel64.Size = new Size(77, 15);
            darkLabel64.TabIndex = 277;
            darkLabel64.Text = "Max Distance";
            // 
            // darkLabel65
            // 
            darkLabel65.AutoSize = true;
            darkLabel65.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel65.Location = new Point(15, 55);
            darkLabel65.Margin = new Padding(4, 0, 4, 0);
            darkLabel65.Name = "darkLabel65";
            darkLabel65.Size = new Size(76, 15);
            darkLabel65.TabIndex = 276;
            darkLabel65.Text = "Min Distance";
            // 
            // ObjectivesAICampMinDistanceNUD
            // 
            ObjectivesAICampMinDistanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            ObjectivesAICampMinDistanceNUD.DecimalPlaces = 2;
            ObjectivesAICampMinDistanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesAICampMinDistanceNUD.Location = new Point(174, 53);
            ObjectivesAICampMinDistanceNUD.Margin = new Padding(4, 3, 4, 3);
            ObjectivesAICampMinDistanceNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            ObjectivesAICampMinDistanceNUD.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            ObjectivesAICampMinDistanceNUD.BorderStyle = BorderStyle.FixedSingle;
            ObjectivesAICampMinDistanceNUD.Name = "ObjectivesAICampMinDistanceNUD";
            ObjectivesAICampMinDistanceNUD.Size = new Size(124, 23);
            ObjectivesAICampMinDistanceNUD.TabIndex = 274;
            ObjectivesAICampMinDistanceNUD.TextAlign = HorizontalAlignment.Center;
            ObjectivesAICampMinDistanceNUD.ValueChanged += ObjectivesAICampMinDistanceNUD_ValueChanged;
            // 
            // ObjectivesAICampMaxDistanceNUD
            // 
            ObjectivesAICampMaxDistanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            ObjectivesAICampMaxDistanceNUD.DecimalPlaces = 2;
            ObjectivesAICampMaxDistanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesAICampMaxDistanceNUD.Location = new Point(174, 83);
            ObjectivesAICampMaxDistanceNUD.Margin = new Padding(4, 3, 4, 3);
            ObjectivesAICampMaxDistanceNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            ObjectivesAICampMaxDistanceNUD.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            ObjectivesAICampMaxDistanceNUD.BorderStyle = BorderStyle.FixedSingle;
            ObjectivesAICampMaxDistanceNUD.Name = "ObjectivesAICampMaxDistanceNUD";
            ObjectivesAICampMaxDistanceNUD.Size = new Size(124, 23);
            ObjectivesAICampMaxDistanceNUD.TabIndex = 275;
            ObjectivesAICampMaxDistanceNUD.TextAlign = HorizontalAlignment.Center;
            ObjectivesAICampMaxDistanceNUD.ValueChanged += ObjectivesAICampMaxDistanceNUD_ValueChanged;
            // 
            // ExpansionQuestObjectiveAICampConfigControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(ObjectivesTresureHuntGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestObjectiveAICampConfigControl";
            Size = new Size(318, 118);
            ObjectivesTresureHuntGB.ResumeLayout(false);
            ObjectivesTresureHuntGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)QuestObjectovesInfectedDeletionRadiusNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)ObjectivesAICampMinDistanceNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)ObjectivesAICampMaxDistanceNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox ObjectivesTresureHuntGB;
        private Label darkLabel100;
        private Day2eEditor.DarkNumericUpDown QuestObjectovesInfectedDeletionRadiusNUD;
        private Label darkLabel64;
        private Label darkLabel65;
        private Day2eEditor.DarkNumericUpDown ObjectivesAICampMinDistanceNUD;
        private Day2eEditor.DarkNumericUpDown ObjectivesAICampMaxDistanceNUD;
    }
}
