namespace CaparePlugin
{
    partial class CapareDynamicMusicLocationControl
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
            m_SoundSetL = new Label();
            m_SoundSetTB = new Day2eEditor.DarkTextBox();
            m_TimeOfDayL = new Label();
            m_TimeOfDayComboBox = new Day2eEditor.DarkComboBox();
            m_runImmediatelyL = new Label();
            m_runImmediatelyCB = new Day2eEditor.DarkCheckBox();
            groupBox1.SuspendLayout();

            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(m_SoundSetL);
            groupBox1.Controls.Add(m_SoundSetTB);
            groupBox1.Controls.Add(m_TimeOfDayL);
            groupBox1.Controls.Add(m_TimeOfDayComboBox);
            groupBox1.Controls.Add(m_runImmediatelyL);
            groupBox1.Controls.Add(m_runImmediatelyCB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 127);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Static Location Track";
            //
            // m_SoundSetL
            //
            m_SoundSetL.AutoSize = true;
            m_SoundSetL.ForeColor = Color.FromArgb(230, 230, 230);
            m_SoundSetL.Location = new Point(11, 37);
            m_SoundSetL.Margin = new Padding(4, 0, 4, 0);
            m_SoundSetL.Name = "m_SoundSetL";
            m_SoundSetL.Size = new Size(63, 15);
            m_SoundSetL.TabIndex = 0;
            m_SoundSetL.Text = "Sound Set";
            //
            // m_SoundSetTB
            //
            m_SoundSetTB.BackColor = Color.FromArgb(56, 56, 56);
            m_SoundSetTB.ForeColor = Color.FromArgb(230, 230, 230);
            m_SoundSetTB.Location = new Point(190, 34);
            m_SoundSetTB.Margin = new Padding(4, 3, 4, 3);
            m_SoundSetTB.BorderStyle = BorderStyle.FixedSingle;
            m_SoundSetTB.Name = "m_SoundSetTB";
            m_SoundSetTB.Size = new Size(230, 23);
            m_SoundSetTB.TabIndex = 1;
            m_SoundSetTB.TextChanged += m_SoundSetTB_TextChanged;
            //
            // m_TimeOfDayL
            //
            m_TimeOfDayL.AutoSize = true;
            m_TimeOfDayL.ForeColor = Color.FromArgb(230, 230, 230);
            m_TimeOfDayL.Location = new Point(11, 66);
            m_TimeOfDayL.Margin = new Padding(4, 0, 4, 0);
            m_TimeOfDayL.Name = "m_TimeOfDayL";
            m_TimeOfDayL.Size = new Size(77, 15);
            m_TimeOfDayL.TabIndex = 2;
            m_TimeOfDayL.Text = "Time Of Day";
            //
            // m_TimeOfDayComboBox
            //
            m_TimeOfDayComboBox.BackColor = Color.FromArgb(56, 56, 56);
            m_TimeOfDayComboBox.ForeColor = Color.FromArgb(230, 230, 230);
            m_TimeOfDayComboBox.FormattingEnabled = true;
            m_TimeOfDayComboBox.Location = new Point(190, 63);
            m_TimeOfDayComboBox.Margin = new Padding(4, 3, 4, 3);
            m_TimeOfDayComboBox.Name = "m_TimeOfDayComboBox";
            m_TimeOfDayComboBox.Size = new Size(230, 23);
            m_TimeOfDayComboBox.TabIndex = 3;
            m_TimeOfDayComboBox.SelectedIndexChanged += m_TimeOfDayComboBox_SelectedIndexChanged;
            //
            // m_runImmediatelyL
            //
            m_runImmediatelyL.AutoSize = true;
            m_runImmediatelyL.ForeColor = Color.FromArgb(230, 230, 230);
            m_runImmediatelyL.Location = new Point(11, 95);
            m_runImmediatelyL.Margin = new Padding(4, 0, 4, 0);
            m_runImmediatelyL.Name = "m_runImmediatelyL";
            m_runImmediatelyL.Size = new Size(105, 15);
            m_runImmediatelyL.TabIndex = 4;
            m_runImmediatelyL.Text = "Run Immediately";
            //
            // m_runImmediatelyCB
            //
            m_runImmediatelyCB.AutoSize = true;
            m_runImmediatelyCB.Location = new Point(190, 95);
            m_runImmediatelyCB.Margin = new Padding(4, 3, 4, 3);
            m_runImmediatelyCB.Name = "m_runImmediatelyCB";
            m_runImmediatelyCB.Size = new Size(15, 14);
            m_runImmediatelyCB.TabIndex = 5;
            m_runImmediatelyCB.CheckedChanged += m_runImmediatelyCB_CheckedChanged;
            //
            // CapareDynamicMusicLocationControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareDynamicMusicLocationControl";
            Size = new Size(435, 133);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();

            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label m_SoundSetL;
        private Day2eEditor.DarkTextBox m_SoundSetTB;
        private Label m_TimeOfDayL;
        private Day2eEditor.DarkComboBox m_TimeOfDayComboBox;
        private Label m_runImmediatelyL;
        private Day2eEditor.DarkCheckBox m_runImmediatelyCB;
    }
}
