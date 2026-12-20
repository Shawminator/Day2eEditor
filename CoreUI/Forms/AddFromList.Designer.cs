
namespace Day2eEditor
{
    partial class AddFromList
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
            darkButton2 = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // darkButton1
            // 
            darkButton1.DialogResult = DialogResult.OK;
            darkButton1.FlatStyle = FlatStyle.Flat;
            darkButton1.Location = new Point(246, 439);
            darkButton1.Margin = new Padding(4, 3, 4, 3);
            darkButton1.BackColor = Color.FromArgb(76, 194, 255);
            darkButton1.FlatAppearance.BorderSize = 0;
            darkButton1.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            darkButton1.ForeColor = Color.Black;
            darkButton1.UseVisualStyleBackColor = false;
            darkButton1.Name = "darkButton1";
            darkButton1.Size = new Size(238, 27);
            darkButton1.TabIndex = 10;
            darkButton1.Text = "OK";
            // 
            // darkButton2
            // 
            darkButton2.DialogResult = DialogResult.Cancel;
            darkButton2.FlatStyle = FlatStyle.Flat;
            darkButton2.Location = new Point(14, 439);
            darkButton2.Margin = new Padding(4, 3, 4, 3);
            darkButton2.BackColor = Color.FromArgb(56, 56, 56);
            darkButton2.FlatAppearance.BorderSize = 0;
            darkButton2.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton2.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton2.UseVisualStyleBackColor = false;
            darkButton2.Name = "darkButton2";
            darkButton2.Size = new Size(225, 27);
            darkButton2.TabIndex = 11;
            darkButton2.Text = "Cancel";
            // 
            // listBox1
            // 
            listBox1.BackColor = Color.FromArgb(56, 56, 56);
            listBox1.DrawMode = DrawMode.OwnerDrawFixed;
            listBox1.ForeColor = Color.FromArgb(230, 230, 230);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(13, 13);
            listBox1.Margin = new Padding(4, 3, 4, 3);
            listBox1.BorderStyle = BorderStyle.None;
            listBox1.Name = "listBox1";
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            listBox1.Size = new Size(471, 420);
            listBox1.TabIndex = 13;
            listBox1.DrawItem += listBox_DrawItem;
            // 
            // AddFromList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(498, 479);
            Controls.Add(listBox1);
            Controls.Add(darkButton2);
            Controls.Add(darkButton1);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            Margin = new Padding(4, 3, 4, 3);
            Name = "AddFromList";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Items from String";
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button darkButton1;
        private System.Windows.Forms.Button darkButton2;
        private ListBox listBox1;
    }
}