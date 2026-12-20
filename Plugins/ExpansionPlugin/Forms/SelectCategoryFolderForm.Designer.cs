
namespace ExpansionPlugin
{
    partial class SelectCategoryFolderForm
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
            treeViewFolders = new TreeView();
            buttonOK = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // treeViewFolders
            // 
            treeViewFolders.BackColor = Color.FromArgb(43, 43, 43);
            treeViewFolders.ForeColor = Color.FromArgb(230, 230, 230);
            treeViewFolders.HideSelection = false;
            treeViewFolders.Location = new Point(10, 5);
            treeViewFolders.Margin = new Padding(3, 2, 3, 2);
            treeViewFolders.BorderStyle = BorderStyle.None;
            treeViewFolders.Name = "treeViewFolders";
            treeViewFolders.ShowLines = false;
            treeViewFolders.Size = new Size(367, 401);
            treeViewFolders.TabIndex = 0;
            treeViewFolders.AfterCheck += treeViewFolders_AfterCheck;
            treeViewFolders.BeforeSelect += treeViewFolders_BeforeSelect;
            treeViewFolders.AfterSelect += treeViewFolders_AfterSelect;
            treeViewFolders.NodeMouseClick += treeViewFolders_NodeMouseClick;
            // 
            // buttonOK
            // 
            buttonOK.FlatStyle = FlatStyle.Flat;
            buttonOK.ForeColor = Color.Black;
            buttonOK.Location = new Point(12, 410);
            buttonOK.Margin = new Padding(3, 2, 3, 2);
            buttonOK.BackColor = Color.FromArgb(76, 194, 255);
            buttonOK.FlatAppearance.BorderSize = 0;
            buttonOK.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(142, 27);
            buttonOK.TabIndex = 1;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = false;
            buttonOK.Click += buttonOK_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.ForeColor = Color.FromArgb(230, 230, 230);
            buttonCancel.Location = new Point(228, 410);
            buttonCancel.Margin = new Padding(3, 2, 3, 2);
            buttonCancel.BackColor = Color.FromArgb(56, 56, 56);
            buttonCancel.FlatAppearance.BorderSize = 0;
            buttonCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(149, 27);
            buttonCancel.TabIndex = 2;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // SelectCategoryFolderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(390, 448);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOK);
            Controls.Add(treeViewFolders);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            Margin = new Padding(3, 2, 3, 2);
            Name = "SelectCategoryFolderForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select Folder";
            ResumeLayout(false);


        }

        #endregion

        private System.Windows.Forms.TreeView treeViewFolders;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
    }
}