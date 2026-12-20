namespace EconomyPlugin
{
    partial class cfglimitsdefinitionCategoryControl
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
            darkButton83 = new Button();
            textBox3 = new Day2eEditor.DarkTextBox();
            darkButton76 = new Button();
            darkButton27 = new Button();
            listBox9 = new ListBox();
            groupBox79.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox79
            // 
            groupBox79.Controls.Add(darkButton83);
            groupBox79.Controls.Add(textBox3);
            groupBox79.Controls.Add(darkButton76);
            groupBox79.Controls.Add(darkButton27);
            groupBox79.Controls.Add(listBox9);
            groupBox79.Location = new Point(0, 0);
            groupBox79.Margin = new Padding(4, 3, 4, 3);
            groupBox79.Name = "groupBox79";
            groupBox79.Padding = new Padding(4, 3, 4, 3);
            groupBox79.Size = new Size(329, 487);
            groupBox79.TabIndex = 106;
            groupBox79.TabStop = false;
            groupBox79.Text = "Catgeory Definitions";
            // 
            // darkButton83
            // 
            darkButton83.FlatStyle = FlatStyle.Flat;
            darkButton83.Location = new Point(219, 454);
            darkButton83.Margin = new Padding(4, 3, 4, 3);
            darkButton83.BackColor = Color.FromArgb(56, 56, 56);
            darkButton83.FlatAppearance.BorderSize = 0;
            darkButton83.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton83.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton83.UseVisualStyleBackColor = false;
            darkButton83.Name = "darkButton83";
            darkButton83.Size = new Size(100, 27);
            darkButton83.TabIndex = 142;
            darkButton83.Text = "Update";
            darkButton83.Visible = false;
            darkButton83.Click += darkButton83_Click;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.FromArgb(56, 56, 56);
            textBox3.ForeColor = Color.FromArgb(230, 230, 230);
            textBox3.Location = new Point(8, 425);
            textBox3.Margin = new Padding(4, 3, 4, 3);
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(312, 23);
            textBox3.TabIndex = 139;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // darkButton76
            // 
            darkButton76.FlatStyle = FlatStyle.Flat;
            darkButton76.Location = new Point(113, 454);
            darkButton76.Margin = new Padding(4, 3, 4, 3);
            darkButton76.BackColor = Color.FromArgb(56, 56, 56);
            darkButton76.FlatAppearance.BorderSize = 0;
            darkButton76.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton76.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton76.UseVisualStyleBackColor = false;
            darkButton76.Name = "darkButton76";
            darkButton76.Size = new Size(99, 27);
            darkButton76.TabIndex = 138;
            darkButton76.Text = "Remove";
            darkButton76.Click += darkButton76_Click;
            // 
            // darkButton27
            // 
            darkButton27.FlatStyle = FlatStyle.Flat;
            darkButton27.Location = new Point(7, 454);
            darkButton27.Margin = new Padding(4, 3, 4, 3);
            darkButton27.BackColor = Color.FromArgb(76, 194, 255);
            darkButton27.FlatAppearance.BorderSize = 0;
            darkButton27.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            darkButton27.ForeColor = Color.Black;
            darkButton27.UseVisualStyleBackColor = false;
            darkButton27.Name = "darkButton27";
            darkButton27.Size = new Size(99, 27);
            darkButton27.TabIndex = 137;
            darkButton27.Text = "Add";
            darkButton27.Click += darkButton27_Click;
            // 
            // listBox9
            // 
            listBox9.BackColor = Color.FromArgb(56, 56, 56);
            listBox9.DrawMode = DrawMode.OwnerDrawFixed;
            listBox9.ForeColor = Color.FromArgb(230, 230, 230);
            listBox9.FormattingEnabled = true;
            listBox9.Location = new Point(7, 34);
            listBox9.Margin = new Padding(4, 3, 4, 3);
            listBox9.BorderStyle = BorderStyle.None;
            listBox9.Name = "listBox9";
            listBox9.Size = new Size(312, 388);
            listBox9.TabIndex = 98;
            listBox9.DrawItem += listBox_DrawItem;
            listBox9.SelectedIndexChanged += listBox9_SelectedIndexChanged;
            // 
            // cfglimitsdefinitionCategoryControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox79);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "cfglimitsdefinitionCategoryControl";
            Size = new Size(339, 494);
            groupBox79.ResumeLayout(false);
            groupBox79.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox79;
        private Button darkButton83;
        private Day2eEditor.DarkTextBox textBox3;
        private Button darkButton76;
        private Button darkButton27;
        private ListBox listBox9;
    }
}
