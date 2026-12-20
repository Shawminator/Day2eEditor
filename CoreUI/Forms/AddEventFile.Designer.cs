namespace Day2eEditor
{
    partial class AddEventFile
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
            SelectProjectFolderbutton = new Button();
            label2 = new Label();
            textBox1 = new Day2eEditor.DarkTextBox();
            textBox2 = new Day2eEditor.DarkTextBox();
            label3 = new Label();
            button5 = new Button();
            button4 = new Button();
            SuspendLayout();
            // 
            // SelectProjectFolderbutton
            // 
            SelectProjectFolderbutton.BackColor = Color.FromArgb(56, 56, 56);
            SelectProjectFolderbutton.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectProjectFolderbutton.ForeColor = Color.FromArgb(230, 230, 230);
            SelectProjectFolderbutton.Location = new Point(481, 66);
            SelectProjectFolderbutton.FlatStyle = FlatStyle.Flat;
            SelectProjectFolderbutton.FlatAppearance.BorderSize = 0;
            SelectProjectFolderbutton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            SelectProjectFolderbutton.Name = "SelectProjectFolderbutton";
            SelectProjectFolderbutton.Size = new Size(23, 23);
            SelectProjectFolderbutton.TabIndex = 27;
            SelectProjectFolderbutton.Text = "+";
            SelectProjectFolderbutton.UseVisualStyleBackColor = false;
            SelectProjectFolderbutton.Click += SelectProjectFolderbutton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 41);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 28;
            label2.Text = "New Filename";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(98, 38);
            textBox1.BackColor = Color.FromArgb(56, 56, 56);
            textBox1.ForeColor = Color.FromArgb(230, 230, 230);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(406, 23);
            textBox1.TabIndex = 29;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(98, 67);
            textBox2.BackColor = Color.FromArgb(56, 56, 56);
            textBox2.ForeColor = Color.FromArgb(230, 230, 230);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(377, 23);
            textBox2.TabIndex = 31;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 70);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 30;
            label3.Text = "CE Path";
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(76, 194, 255);
            button5.DialogResult = DialogResult.OK;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Location = new Point(13, 96);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            button5.ForeColor = Color.Black;
            button5.Name = "button5";
            button5.Size = new Size(491, 27);
            button5.TabIndex = 35;
            button5.Text = "Import to Economy";
            button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(56, 56, 56);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Location = new Point(10, 9);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button4.ForeColor = Color.FromArgb(230, 230, 230);
            button4.Name = "button4";
            button4.Size = new Size(117, 23);
            button4.TabIndex = 36;
            button4.Text = "Import from XML";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // AddEventFile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(516, 136);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(SelectProjectFolderbutton);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            Name = "AddEventFile";
            Text = "Add New Event File";
            Load += AddEventFile_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button SelectProjectFolderbutton;
        private Label label2;
        private Day2eEditor.DarkTextBox textBox1;
        private Day2eEditor.DarkTextBox textBox2;
        private Label label3;
        private Button button5;
        private Button button4;
    }
}