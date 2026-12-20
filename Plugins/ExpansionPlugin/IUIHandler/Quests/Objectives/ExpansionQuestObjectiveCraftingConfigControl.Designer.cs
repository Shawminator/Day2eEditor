namespace ExpansionPlugin
{
    partial class ExpansionQuestObjectiveCraftingConfigControl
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
            darkLabel136 = new Label();
            ExecutionAmountNUD = new Day2eEditor.DarkNumericUpDown();
            ObjectivesTresureHuntGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ExecutionAmountNUD).BeginInit();
            SuspendLayout();
            // 
            // ObjectivesTresureHuntGB
            // 
            ObjectivesTresureHuntGB.Controls.Add(darkLabel136);
            ObjectivesTresureHuntGB.Controls.Add(ExecutionAmountNUD);
            ObjectivesTresureHuntGB.Location = new Point(0, 0);
            ObjectivesTresureHuntGB.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTresureHuntGB.Name = "ObjectivesTresureHuntGB";
            ObjectivesTresureHuntGB.Padding = new Padding(4, 3, 4, 3);
            ObjectivesTresureHuntGB.Size = new Size(314, 69);
            ObjectivesTresureHuntGB.TabIndex = 240;
            ObjectivesTresureHuntGB.TabStop = false;
            ObjectivesTresureHuntGB.Text = "Crafting";
            // 
            // darkLabel136
            // 
            darkLabel136.AutoSize = true;
            darkLabel136.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel136.Location = new Point(16, 25);
            darkLabel136.Margin = new Padding(4, 0, 4, 0);
            darkLabel136.Name = "darkLabel136";
            darkLabel136.Size = new Size(105, 15);
            darkLabel136.TabIndex = 325;
            darkLabel136.Text = "Execution Amount";
            // 
            // ExecutionAmountNUD
            // 
            ExecutionAmountNUD.BackColor = Color.FromArgb(56, 56, 56);
            ExecutionAmountNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ExecutionAmountNUD.Location = new Point(159, 23);
            ExecutionAmountNUD.Margin = new Padding(4, 3, 4, 3);
            ExecutionAmountNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            ExecutionAmountNUD.BorderStyle = BorderStyle.FixedSingle;
            ExecutionAmountNUD.Name = "ExecutionAmountNUD";
            ExecutionAmountNUD.Size = new Size(124, 23);
            ExecutionAmountNUD.TabIndex = 324;
            ExecutionAmountNUD.TextAlign = HorizontalAlignment.Center;
            ExecutionAmountNUD.ValueChanged += ExecutionAmountNUD_ValueChanged;
            // 
            // ExpansionQuestObjectiveCraftingConfigControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(ObjectivesTresureHuntGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestObjectiveCraftingConfigControl";
            Size = new Size(314, 69);
            ObjectivesTresureHuntGB.ResumeLayout(false);
            ObjectivesTresureHuntGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ExecutionAmountNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox ObjectivesTresureHuntGB;
        private Label darkLabel136;
        private Day2eEditor.DarkNumericUpDown ExecutionAmountNUD;
    }
}
