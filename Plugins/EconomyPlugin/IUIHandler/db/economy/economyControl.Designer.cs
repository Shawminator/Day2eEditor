namespace EconomyPlugin
{
    partial class economyControl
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
            economysaveCB = new Day2eEditor.DarkCheckBox();
            economyrespawnCB = new Day2eEditor.DarkCheckBox();
            economyloadCB = new Day2eEditor.DarkCheckBox();
            economyinitCB = new Day2eEditor.DarkCheckBox();
            economyGB.SuspendLayout();
            SuspendLayout();
            // 
            // economyGB
            // 
            economyGB.Controls.Add(economysaveCB);
            economyGB.Controls.Add(economyrespawnCB);
            economyGB.Controls.Add(economyloadCB);
            economyGB.Controls.Add(economyinitCB);
            economyGB.Location = new Point(0, 0);
            economyGB.Name = "economyGB";
            economyGB.Size = new Size(125, 140);
            economyGB.TabIndex = 0;
            economyGB.TabStop = false;
            economyGB.Text = "groupBox1";
            // 
            // economysaveCB
            // 
            economysaveCB.AutoSize = true;
            economysaveCB.Location = new Point(38, 109);
            economysaveCB.Name = "economysaveCB";
            economysaveCB.RightToLeft = RightToLeft.Yes;
            economysaveCB.Size = new Size(49, 19);
            economysaveCB.TabIndex = 3;
            economysaveCB.Text = "save";
            economysaveCB.CheckedChanged += economysaveCB_CheckedChanged;
            // 
            // economyrespawnCB
            // 
            economyrespawnCB.AutoSize = true;
            economyrespawnCB.Location = new Point(17, 84);
            economyrespawnCB.Name = "economyrespawnCB";
            economyrespawnCB.RightToLeft = RightToLeft.Yes;
            economyrespawnCB.Size = new Size(70, 19);
            economyrespawnCB.TabIndex = 2;
            economyrespawnCB.Text = "respawn";
            economyrespawnCB.CheckedChanged += economyrespawnCB_CheckedChanged;
            // 
            // economyloadCB
            // 
            economyloadCB.AutoSize = true;
            economyloadCB.Location = new Point(38, 59);
            economyloadCB.Name = "economyloadCB";
            economyloadCB.RightToLeft = RightToLeft.Yes;
            economyloadCB.Size = new Size(49, 19);
            economyloadCB.TabIndex = 1;
            economyloadCB.Text = "load";
            economyloadCB.CheckedChanged += economyloadCB_CheckedChanged;
            // 
            // economyinitCB
            // 
            economyinitCB.AutoSize = true;
            economyinitCB.Location = new Point(44, 34);
            economyinitCB.Name = "economyinitCB";
            economyinitCB.RightToLeft = RightToLeft.Yes;
            economyinitCB.Size = new Size(43, 19);
            economyinitCB.TabIndex = 0;
            economyinitCB.Text = "init";
            economyinitCB.CheckedChanged += economyinitCB_CheckedChanged;
            // 
            // economyControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(economyGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "economyControl";
            Size = new Size(129, 143);
            economyGB.ResumeLayout(false);
            economyGB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox economyGB;
        private Day2eEditor.DarkCheckBox economysaveCB;
        private Day2eEditor.DarkCheckBox economyrespawnCB;
        private Day2eEditor.DarkCheckBox economyloadCB;
        private Day2eEditor.DarkCheckBox economyinitCB;
    }
}
