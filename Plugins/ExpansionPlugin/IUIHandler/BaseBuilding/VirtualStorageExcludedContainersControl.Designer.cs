namespace ExpansionPlugin
{
    partial class VirtualStorageExcludedContainersControl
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
            groupBox79 = new Day2eEditor.DarkGroupBox();
            EnableVirtualStorageCB = new Day2eEditor.DarkCheckBox();
            groupBox79.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox79
            // 
            groupBox79.Controls.Add(EnableVirtualStorageCB);
            groupBox79.Location = new Point(0, 0);
            groupBox79.Margin = new Padding(4, 3, 4, 3);
            groupBox79.Name = "groupBox79";
            groupBox79.Padding = new Padding(4, 3, 4, 3);
            groupBox79.Size = new Size(248, 69);
            groupBox79.TabIndex = 8;
            groupBox79.TabStop = false;
            groupBox79.Text = "Storage";
            // 
            // EnableVirtualStorageCB
            // 
            EnableVirtualStorageCB.AutoSize = true;
            EnableVirtualStorageCB.ForeColor = Color.FromArgb(230, 230, 230);
            EnableVirtualStorageCB.Location = new Point(19, 34);
            EnableVirtualStorageCB.Margin = new Padding(4, 3, 4, 3);
            EnableVirtualStorageCB.Name = "EnableVirtualStorageCB";
            EnableVirtualStorageCB.Size = new Size(141, 19);
            EnableVirtualStorageCB.TabIndex = 0;
            EnableVirtualStorageCB.Text = "Enable Virtual Storage";
            EnableVirtualStorageCB.TextAlign = ContentAlignment.MiddleRight;
            EnableVirtualStorageCB.CheckedChanged += EnableVirtualStorageCB_CheckedChanged;
            // 
            // VirtualStorageExcludedContainersControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox79);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "VirtualStorageExcludedContainersControl";
            Size = new Size(248, 69);
            groupBox79.ResumeLayout(false);
            groupBox79.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox79;
        private Day2eEditor.DarkCheckBox EnableVirtualStorageCB;
    }
}
