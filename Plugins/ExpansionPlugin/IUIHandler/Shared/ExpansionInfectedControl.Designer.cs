namespace ExpansionPlugin
{
    partial class ExpansionInfectedControl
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
            groupBox1 = new Day2eEditor.DarkGroupBox();
            textBox1 = new Day2eEditor.DarkTextBox();
            button2 = new Button();
            label3 = new Label();
            button1 = new Button();
            ExpansionLootitemSetAllChanceButton = new Button();
            listBox2 = new ListBox();
            listBox1 = new ListBox();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(ExpansionLootitemSetAllChanceButton);
            groupBox1.Controls.Add(listBox2);
            groupBox1.Controls.Add(listBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(643, 641);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Infected";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(56, 56, 56);
            textBox1.ForeColor = Color.FromArgb(230, 230, 230);
            textBox1.Location = new Point(7, 572);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(627, 23);
            textBox1.TabIndex = 229;
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(9, 601);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.BackColor = Color.FromArgb(76, 194, 255);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            button2.ForeColor = Color.Black;
            button2.UseVisualStyleBackColor = false;
            button2.Name = "button2";
            button2.Size = new Size(625, 27);
            button2.TabIndex = 228;
            button2.Text = "Add String";
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 554);
            label3.Name = "label3";
            label3.Size = new Size(187, 15);
            label3.TabIndex = 227;
            label3.Text = "Add String (Use this for adding AI)";
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(323, 524);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.BackColor = Color.FromArgb(76, 194, 255);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            button1.ForeColor = Color.Black;
            button1.UseVisualStyleBackColor = false;
            button1.Name = "button1";
            button1.Size = new Size(311, 27);
            button1.TabIndex = 226;
            button1.Text = "Add Selected";
            button1.Click += button1_Click;
            // 
            // ExpansionLootitemSetAllChanceButton
            // 
            ExpansionLootitemSetAllChanceButton.FlatStyle = FlatStyle.Flat;
            ExpansionLootitemSetAllChanceButton.Location = new Point(7, 524);
            ExpansionLootitemSetAllChanceButton.Margin = new Padding(4, 3, 4, 3);
            ExpansionLootitemSetAllChanceButton.BackColor = Color.FromArgb(56, 56, 56);
            ExpansionLootitemSetAllChanceButton.FlatAppearance.BorderSize = 0;
            ExpansionLootitemSetAllChanceButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            ExpansionLootitemSetAllChanceButton.ForeColor = Color.FromArgb(230, 230, 230);
            ExpansionLootitemSetAllChanceButton.UseVisualStyleBackColor = false;
            ExpansionLootitemSetAllChanceButton.Name = "ExpansionLootitemSetAllChanceButton";
            ExpansionLootitemSetAllChanceButton.Size = new Size(308, 27);
            ExpansionLootitemSetAllChanceButton.TabIndex = 225;
            ExpansionLootitemSetAllChanceButton.Text = "Remove Selected";
            ExpansionLootitemSetAllChanceButton.Click += ExpansionLootitemSetAllChanceButton_Click;
            // 
            // listBox2
            // 
            listBox2.BackColor = Color.FromArgb(56, 56, 56);
            listBox2.DrawMode = DrawMode.OwnerDrawFixed;
            listBox2.ForeColor = Color.FromArgb(230, 230, 230);
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(323, 49);
            listBox2.BorderStyle = BorderStyle.None;
            listBox2.Name = "listBox2";
            listBox2.SelectionMode = SelectionMode.MultiExtended;
            listBox2.Size = new Size(311, 468);
            listBox2.TabIndex = 3;
            listBox2.DrawItem += listBox_DrawItem;
            // 
            // listBox1
            // 
            listBox1.BackColor = Color.FromArgb(56, 56, 56);
            listBox1.DrawMode = DrawMode.OwnerDrawFixed;
            listBox1.ForeColor = Color.FromArgb(230, 230, 230);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(6, 49);
            listBox1.BorderStyle = BorderStyle.None;
            listBox1.Name = "listBox1";
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            listBox1.Size = new Size(311, 468);
            listBox1.TabIndex = 2;
            listBox1.DrawItem += listBox_DrawItem;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(323, 31);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 1;
            label2.Text = "To Choose From";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 31);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Included";
            // 
            // ExpansionInfectedControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionInfectedControl";
            Size = new Size(643, 641);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private ListBox listBox2;
        private ListBox listBox1;
        private Label label2;
        private Label label1;
        private Day2eEditor.DarkTextBox textBox1;
        private Button button2;
        private Label label3;
        private Button button1;
        private Button ExpansionLootitemSetAllChanceButton;
    }
}
