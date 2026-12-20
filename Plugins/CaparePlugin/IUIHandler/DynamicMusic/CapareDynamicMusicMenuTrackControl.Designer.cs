namespace CaparePlugin
{
    partial class CapareDynamicMusicMenuTrackControl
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
            groupBox1.SuspendLayout();

            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(m_SoundSetL);
            groupBox1.Controls.Add(m_SoundSetTB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 69);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Menu Track";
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
            // CapareDynamicMusicMenuTrackControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareDynamicMusicMenuTrackControl";
            Size = new Size(435, 75);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();

            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label m_SoundSetL;
        private Day2eEditor.DarkTextBox m_SoundSetTB;
    }
}
