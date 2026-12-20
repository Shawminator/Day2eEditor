
namespace CaparePlugin
{
    partial class CapareDefinedItemCreateAllForm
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
            OKButton = new Button();
            CancelBtn = new Button();
            treeView1 = new TreeView();
            SuspendLayout();
            //
            // OKButton
            //
            OKButton.FlatStyle = FlatStyle.Flat;
            OKButton.Location = new Point(246, 599);
            OKButton.Margin = new Padding(4, 3, 4, 3);
            OKButton.BackColor = Color.FromArgb(76, 194, 255);
            OKButton.FlatAppearance.BorderSize = 0;
            OKButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            OKButton.ForeColor = Color.Black;
            OKButton.UseVisualStyleBackColor = false;
            OKButton.Name = "OKButton";
            OKButton.Size = new Size(238, 27);
            OKButton.TabIndex = 10;
            OKButton.Text = "OK";
            OKButton.Click += OKButton_Click;
            //
            // CancelBtn
            //
            CancelBtn.DialogResult = DialogResult.Cancel;
            CancelBtn.FlatStyle = FlatStyle.Flat;
            CancelBtn.Location = new Point(14, 599);
            CancelBtn.Margin = new Padding(4, 3, 4, 3);
            CancelBtn.BackColor = Color.FromArgb(56, 56, 56);
            CancelBtn.FlatAppearance.BorderSize = 0;
            CancelBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            CancelBtn.ForeColor = Color.FromArgb(230, 230, 230);
            CancelBtn.UseVisualStyleBackColor = false;
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(225, 27);
            CancelBtn.TabIndex = 11;
            CancelBtn.Text = "Cancel";
            //
            // treeView1
            //
            treeView1.BackColor = Color.FromArgb(43, 43, 43);
            treeView1.CheckBoxes = true;
            treeView1.ForeColor = Color.FromArgb(230, 230, 230);
            treeView1.LineColor = Color.FromArgb(240, 240, 240);
            treeView1.Location = new Point(14, 6);
            treeView1.BorderStyle = BorderStyle.None;
            treeView1.Name = "treeView1";
            treeView1.ShowLines = false;
            treeView1.Size = new Size(470, 587);
            treeView1.TabIndex = 14;
            treeView1.AfterCheck += treeView1_AfterCheck;
            //
            // CapareDefinedItemCreateAllForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(498, 639);
            Controls.Add(treeView1);
            Controls.Add(CancelBtn);
            Controls.Add(OKButton);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            Margin = new Padding(4, 3, 4, 3);
            Name = "CapareDefinedItemCreateAllForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create Defined Items From Universal Attachments";
            Load += CapareDefinedItemCreateAllForm_Load;
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button OKButton;
        private System.Windows.Forms.Button CancelBtn;
        private TreeView treeView1;
    }
}
