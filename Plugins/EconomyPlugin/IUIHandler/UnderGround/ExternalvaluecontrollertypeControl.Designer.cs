namespace EconomyPlugin
{
    partial class ExternalvaluecontrollertypeControl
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
            CFGUBreadCrumbGB = new Day2eEditor.DarkGroupBox();
            CommentTB = new Day2eEditor.DarkTextBox();
            label3 = new Label();
            CFGUBreadCrumbGB.SuspendLayout();
            SuspendLayout();
            // 
            // CFGUBreadCrumbGB
            // 
            CFGUBreadCrumbGB.Controls.Add(CommentTB);
            CFGUBreadCrumbGB.Controls.Add(label3);
            CFGUBreadCrumbGB.Location = new Point(0, 0);
            CFGUBreadCrumbGB.Margin = new Padding(4, 3, 4, 3);
            CFGUBreadCrumbGB.Name = "CFGUBreadCrumbGB";
            CFGUBreadCrumbGB.Padding = new Padding(4, 3, 4, 3);
            CFGUBreadCrumbGB.Size = new Size(499, 67);
            CFGUBreadCrumbGB.TabIndex = 225;
            CFGUBreadCrumbGB.TabStop = false;
            CFGUBreadCrumbGB.Text = "External Value Controller Type";
            // 
            // CommentTB
            // 
            CommentTB.BackColor = Color.FromArgb(56, 56, 56);
            CommentTB.ForeColor = Color.FromArgb(230, 230, 230);
            CommentTB.Location = new Point(107, 34);
            CommentTB.BorderStyle = BorderStyle.FixedSingle;
            CommentTB.Name = "CommentTB";
            CommentTB.Size = new Size(380, 23);
            CommentTB.TabIndex = 223;
            CommentTB.TextChanged += CommentTB_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(15, 37);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 215;
            label3.Text = "Type";
            // 
            // ExternalvaluecontrollertypeControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(CFGUBreadCrumbGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExternalvaluecontrollertypeControl";
            Size = new Size(499, 67);
            CFGUBreadCrumbGB.ResumeLayout(false);
            CFGUBreadCrumbGB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox CFGUBreadCrumbGB;
        private Day2eEditor.DarkTextBox CommentTB;
        private Label label3;
    }
}
