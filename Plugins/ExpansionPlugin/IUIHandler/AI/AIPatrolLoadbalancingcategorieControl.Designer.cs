namespace ExpansionPlugin
{
    partial class AIPatrolLoadbalancingcategorieControl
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
            nameLBCGB = new Day2eEditor.DarkGroupBox();
            NameLBCTB = new Day2eEditor.DarkTextBox();
            darkLabel199 = new Label();
            nameLBCGB.SuspendLayout();
            SuspendLayout();
            // 
            // nameLBCGB
            // 
            nameLBCGB.Controls.Add(NameLBCTB);
            nameLBCGB.Controls.Add(darkLabel199);
            nameLBCGB.Location = new Point(0, 0);
            nameLBCGB.Margin = new Padding(4, 3, 4, 3);
            nameLBCGB.Name = "nameLBCGB";
            nameLBCGB.Padding = new Padding(4, 3, 4, 3);
            nameLBCGB.Size = new Size(470, 88);
            nameLBCGB.TabIndex = 218;
            nameLBCGB.TabStop = false;
            nameLBCGB.Text = "Load Balancing Category";
            // 
            // NameLBCTB
            // 
            NameLBCTB.BackColor = Color.FromArgb(56, 56, 56);
            NameLBCTB.ForeColor = Color.FromArgb(230, 230, 230);
            NameLBCTB.Location = new Point(72, 44);
            NameLBCTB.Margin = new Padding(4, 3, 4, 3);
            NameLBCTB.BorderStyle = BorderStyle.FixedSingle;
            NameLBCTB.Name = "NameLBCTB";
            NameLBCTB.Size = new Size(382, 23);
            NameLBCTB.TabIndex = 204;
            NameLBCTB.TextChanged += NameLBCTB_TextChanged;
            // 
            // darkLabel199
            // 
            darkLabel199.AutoSize = true;
            darkLabel199.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel199.Location = new Point(15, 48);
            darkLabel199.Margin = new Padding(4, 0, 4, 0);
            darkLabel199.Name = "darkLabel199";
            darkLabel199.Size = new Size(39, 15);
            darkLabel199.TabIndex = 203;
            darkLabel199.Text = "Name";
            // 
            // AIPatrolLoadbalancingcategorieControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(nameLBCGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "AIPatrolLoadbalancingcategorieControl";
            Size = new Size(470, 88);
            nameLBCGB.ResumeLayout(false);
            nameLBCGB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox nameLBCGB;
        private Day2eEditor.DarkTextBox NameLBCTB;
        private Label darkLabel199;
    }
}
