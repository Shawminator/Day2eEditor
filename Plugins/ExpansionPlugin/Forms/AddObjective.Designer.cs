
namespace ExpansionPlugin
{
    partial class AddObjectives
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            darkButton1 = new Button();
            treeViewMS1 = new Day2eEditor.MultiSelectTreeView();
            SuspendLayout();
            // 
            // darkButton1
            // 
            darkButton1.DialogResult = DialogResult.OK;
            darkButton1.FlatStyle = FlatStyle.Flat;
            darkButton1.Location = new Point(9, 457);
            darkButton1.Margin = new Padding(4, 3, 4, 3);
            darkButton1.BackColor = Color.FromArgb(56, 56, 56);
            darkButton1.FlatAppearance.BorderSize = 0;
            darkButton1.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton1.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton1.UseVisualStyleBackColor = false;
            darkButton1.Name = "darkButton1";
            darkButton1.Size = new Size(439, 27);
            darkButton1.TabIndex = 96;
            darkButton1.Text = "Select";
            darkButton1.Click += darkButton1_Click;
            // 
            // treeViewMS1
            // 
            treeViewMS1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            treeViewMS1.BackColor = Color.FromArgb(43, 43, 43);
            treeViewMS1.CollapseSelectedNodeOnly = true;
            treeViewMS1.ForeColor = Color.FromArgb(230, 230, 230);
            treeViewMS1.HideSelection = false;
            treeViewMS1.LineColor = Color.FromArgb(240, 240, 240);
            treeViewMS1.Location = new Point(11, 6);
            treeViewMS1.Margin = new Padding(4, 3, 4, 3);
            treeViewMS1.BorderStyle = BorderStyle.None;
            treeViewMS1.Name = "treeViewMS1";
            treeViewMS1.Size = new Size(438, 445);
            treeViewMS1.TabIndex = 207;
            // 
            // AddObjectives
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(462, 487);
            Controls.Add(treeViewMS1);
            Controls.Add(darkButton1);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            Margin = new Padding(4, 3, 4, 3);
            Name = "AddObjectives";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Objective";
            Load += AddObjectives_Load;
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button darkButton1;
        private Day2eEditor.MultiSelectTreeView treeViewMS1;
    }
}