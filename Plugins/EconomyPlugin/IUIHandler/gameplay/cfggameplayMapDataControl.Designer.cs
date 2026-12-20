namespace EconomyPlugin
{
    partial class cfggameplayMapDataControl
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
            groupBox59 = new Day2eEditor.DarkGroupBox();
            displayNavInfoCB = new Day2eEditor.DarkCheckBox();
            displayPlayerPositionCB = new Day2eEditor.DarkCheckBox();
            ignoreNavItemsOwnershipCB = new Day2eEditor.DarkCheckBox();
            ignoreMapOwnershipCB = new Day2eEditor.DarkCheckBox();
            groupBox59.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox59
            // 
            groupBox59.Controls.Add(displayNavInfoCB);
            groupBox59.Controls.Add(displayPlayerPositionCB);
            groupBox59.Controls.Add(ignoreNavItemsOwnershipCB);
            groupBox59.Controls.Add(ignoreMapOwnershipCB);
            groupBox59.Location = new Point(0, 0);
            groupBox59.Margin = new Padding(4, 3, 4, 3);
            groupBox59.Name = "groupBox59";
            groupBox59.Padding = new Padding(4, 3, 4, 3);
            groupBox59.Size = new Size(414, 87);
            groupBox59.TabIndex = 87;
            groupBox59.TabStop = false;
            groupBox59.Text = "Map Data";
            // 
            // displayNavInfoCB
            // 
            displayNavInfoCB.AutoSize = true;
            displayNavInfoCB.Location = new Point(224, 56);
            displayNavInfoCB.Margin = new Padding(4, 3, 4, 3);
            displayNavInfoCB.Name = "displayNavInfoCB";
            displayNavInfoCB.Size = new Size(111, 19);
            displayNavInfoCB.TabIndex = 3;
            displayNavInfoCB.Text = "display Nav Info";
            displayNavInfoCB.CheckedChanged += displayNavInfoCB_CheckedChanged;
            // 
            // displayPlayerPositionCB
            // 
            displayPlayerPositionCB.AutoSize = true;
            displayPlayerPositionCB.Location = new Point(224, 29);
            displayPlayerPositionCB.Margin = new Padding(4, 3, 4, 3);
            displayPlayerPositionCB.Name = "displayPlayerPositionCB";
            displayPlayerPositionCB.Size = new Size(144, 19);
            displayPlayerPositionCB.TabIndex = 2;
            displayPlayerPositionCB.Text = "display Player Position";
            displayPlayerPositionCB.CheckedChanged += displayPlayerPositionCB_CheckedChanged;
            // 
            // ignoreNavItemsOwnershipCB
            // 
            ignoreNavItemsOwnershipCB.AutoSize = true;
            ignoreNavItemsOwnershipCB.Location = new Point(14, 56);
            ignoreNavItemsOwnershipCB.Margin = new Padding(4, 3, 4, 3);
            ignoreNavItemsOwnershipCB.Name = "ignoreNavItemsOwnershipCB";
            ignoreNavItemsOwnershipCB.Size = new Size(176, 19);
            ignoreNavItemsOwnershipCB.TabIndex = 1;
            ignoreNavItemsOwnershipCB.Text = "ignore Nav Items Ownership";
            ignoreNavItemsOwnershipCB.CheckedChanged += ignoreNavItemsOwnershipCB_CheckedChanged;
            // 
            // ignoreMapOwnershipCB
            // 
            ignoreMapOwnershipCB.AutoSize = true;
            ignoreMapOwnershipCB.Location = new Point(14, 29);
            ignoreMapOwnershipCB.Margin = new Padding(4, 3, 4, 3);
            ignoreMapOwnershipCB.Name = "ignoreMapOwnershipCB";
            ignoreMapOwnershipCB.Size = new Size(147, 19);
            ignoreMapOwnershipCB.TabIndex = 0;
            ignoreMapOwnershipCB.Text = "ignore Map Ownership";
            ignoreMapOwnershipCB.CheckedChanged += ignoreMapOwnershipCB_CheckedChanged;
            // 
            // cfggameplayMapDataControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox59);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "cfggameplayMapDataControl";
            Size = new Size(426, 104);
            groupBox59.ResumeLayout(false);
            groupBox59.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox59;
        private Day2eEditor.DarkCheckBox displayNavInfoCB;
        private Day2eEditor.DarkCheckBox displayPlayerPositionCB;
        private Day2eEditor.DarkCheckBox ignoreNavItemsOwnershipCB;
        private Day2eEditor.DarkCheckBox ignoreMapOwnershipCB;
    }
}
