namespace ExpansionPlugin
{
    partial class ExpansionQuestItemConfigControl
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
            darkButton56 = new Button();
            QuestQuestItemsAmountNUD = new Day2eEditor.DarkNumericUpDown();
            label1 = new Label();
            darkLabel32 = new Label();
            QuestItemClassnameTB = new Day2eEditor.DarkTextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)QuestQuestItemsAmountNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(darkButton56);
            groupBox1.Controls.Add(QuestQuestItemsAmountNUD);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(darkLabel32);
            groupBox1.Controls.Add(QuestItemClassnameTB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(397, 100);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Items Info";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // darkButton56
            // 
            darkButton56.FlatStyle = FlatStyle.Flat;
            darkButton56.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            darkButton56.Location = new Point(366, 34);
            darkButton56.BackColor = Color.FromArgb(56, 56, 56);
            darkButton56.FlatAppearance.BorderSize = 0;
            darkButton56.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton56.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton56.UseVisualStyleBackColor = false;
            darkButton56.Name = "darkButton56";
            darkButton56.Size = new Size(23, 23);
            darkButton56.TabIndex = 331;
            darkButton56.Text = "+";
            darkButton56.Click += darkButton56_Click;
            // 
            // QuestQuestItemsAmountNUD
            // 
            QuestQuestItemsAmountNUD.BackColor = Color.FromArgb(56, 56, 56);
            QuestQuestItemsAmountNUD.ForeColor = Color.FromArgb(230, 230, 230);
            QuestQuestItemsAmountNUD.Location = new Point(103, 65);
            QuestQuestItemsAmountNUD.Margin = new Padding(4, 3, 4, 3);
            QuestQuestItemsAmountNUD.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            QuestQuestItemsAmountNUD.BorderStyle = BorderStyle.None;
            QuestQuestItemsAmountNUD.TextAlign = HorizontalAlignment.Right;
            QuestQuestItemsAmountNUD.Name = "QuestQuestItemsAmountNUD";
            QuestQuestItemsAmountNUD.Size = new Size(140, 23);
            QuestQuestItemsAmountNUD.TabIndex = 111;
            QuestQuestItemsAmountNUD.ValueChanged += QuestQuestItemsAmountNUD_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(15, 67);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 110;
            label1.Text = "Amount";
            // 
            // darkLabel32
            // 
            darkLabel32.AutoSize = true;
            darkLabel32.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel32.Location = new Point(15, 37);
            darkLabel32.Margin = new Padding(4, 0, 4, 0);
            darkLabel32.Name = "darkLabel32";
            darkLabel32.Size = new Size(64, 15);
            darkLabel32.TabIndex = 109;
            darkLabel32.Text = "Classname";
            // 
            // QuestItemClassnameTB
            // 
            QuestItemClassnameTB.BackColor = Color.FromArgb(56, 56, 56);
            QuestItemClassnameTB.ForeColor = Color.FromArgb(230, 230, 230);
            QuestItemClassnameTB.Location = new Point(103, 34);
            QuestItemClassnameTB.Margin = new Padding(4, 3, 4, 3);
            QuestItemClassnameTB.BorderStyle = BorderStyle.FixedSingle;
            QuestItemClassnameTB.Name = "QuestItemClassnameTB";
            QuestItemClassnameTB.Size = new Size(256, 23);
            QuestItemClassnameTB.TabIndex = 108;
            QuestItemClassnameTB.TextChanged += QuestItemClassnameTB_TextChanged;
            // 
            // ExpansionQuestItemConfigControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestItemConfigControl";
            Size = new Size(397, 100);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)QuestQuestItemsAmountNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label label1;
        private Label darkLabel32;
        private Day2eEditor.DarkTextBox QuestItemClassnameTB;
        private Day2eEditor.DarkNumericUpDown QuestQuestItemsAmountNUD;
        private Button darkButton56;
    }
}
