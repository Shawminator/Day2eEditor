namespace Day2eEditor
{
    partial class DarkMessageBox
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
            IconPB = new PictureBox();
            TextPanel = new Panel();
            MessageL = new Label();
            ButtonPanel = new FlowLayoutPanel();
            Button1 = new Button();
            Button2 = new Button();
            Button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)IconPB).BeginInit();
            TextPanel.SuspendLayout();
            ButtonPanel.SuspendLayout();
            SuspendLayout();
            //
            // IconPB
            //
            IconPB.Location = new Point(20, 20);
            IconPB.Name = "IconPB";
            IconPB.Size = new Size(32, 32);
            IconPB.SizeMode = PictureBoxSizeMode.Zoom;
            IconPB.TabIndex = 0;
            IconPB.TabStop = false;
            //
            // TextPanel
            //
            TextPanel.AutoScroll = true;
            TextPanel.Controls.Add(MessageL);
            TextPanel.Location = new Point(68, 20);
            TextPanel.Name = "TextPanel";
            TextPanel.Size = new Size(300, 40);
            TextPanel.TabIndex = 1;
            //
            // MessageL
            //
            MessageL.AutoSize = true;
            MessageL.ForeColor = Color.FromArgb(230, 230, 230);
            MessageL.Location = new Point(0, 0);
            MessageL.Margin = new Padding(0);
            MessageL.MaximumSize = new Size(520, 0);
            MessageL.Name = "MessageL";
            MessageL.Size = new Size(53, 15);
            MessageL.TabIndex = 0;
            MessageL.Text = "Message";
            MessageL.UseMnemonic = false;
            //
            // ButtonPanel
            //
            ButtonPanel.AutoSize = true;
            ButtonPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ButtonPanel.BackColor = Color.FromArgb(43, 43, 43);
            ButtonPanel.Controls.Add(Button3);
            ButtonPanel.Controls.Add(Button2);
            ButtonPanel.Controls.Add(Button1);
            ButtonPanel.Dock = DockStyle.Bottom;
            ButtonPanel.FlowDirection = FlowDirection.RightToLeft;
            ButtonPanel.Location = new Point(0, 82);
            ButtonPanel.Name = "ButtonPanel";
            ButtonPanel.Padding = new Padding(12, 10, 12, 10);
            ButtonPanel.Size = new Size(400, 50);
            ButtonPanel.TabIndex = 2;
            ButtonPanel.WrapContents = false;
            //
            // Button1
            //
            Button1.AutoSize = true;
            Button1.BackColor = Color.FromArgb(56, 56, 56);
            Button1.FlatAppearance.BorderSize = 0;
            Button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            Button1.FlatStyle = FlatStyle.Flat;
            Button1.ForeColor = Color.FromArgb(230, 230, 230);
            Button1.Margin = new Padding(8, 0, 0, 0);
            Button1.MinimumSize = new Size(88, 30);
            Button1.Name = "Button1";
            Button1.Size = new Size(88, 30);
            Button1.TabIndex = 0;
            Button1.Text = "OK";
            Button1.UseVisualStyleBackColor = false;
            Button1.Click += ResultButton_Click;
            //
            // Button2
            //
            Button2.AutoSize = true;
            Button2.BackColor = Color.FromArgb(56, 56, 56);
            Button2.FlatAppearance.BorderSize = 0;
            Button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            Button2.FlatStyle = FlatStyle.Flat;
            Button2.ForeColor = Color.FromArgb(230, 230, 230);
            Button2.Margin = new Padding(8, 0, 0, 0);
            Button2.MinimumSize = new Size(88, 30);
            Button2.Name = "Button2";
            Button2.Size = new Size(88, 30);
            Button2.TabIndex = 1;
            Button2.Text = "No";
            Button2.UseVisualStyleBackColor = false;
            Button2.Click += ResultButton_Click;
            //
            // Button3
            //
            Button3.AutoSize = true;
            Button3.BackColor = Color.FromArgb(56, 56, 56);
            Button3.FlatAppearance.BorderSize = 0;
            Button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            Button3.FlatStyle = FlatStyle.Flat;
            Button3.ForeColor = Color.FromArgb(230, 230, 230);
            Button3.Margin = new Padding(8, 0, 0, 0);
            Button3.MinimumSize = new Size(88, 30);
            Button3.Name = "Button3";
            Button3.Size = new Size(88, 30);
            Button3.TabIndex = 2;
            Button3.Text = "Cancel";
            Button3.UseVisualStyleBackColor = false;
            Button3.Click += ResultButton_Click;
            //
            // DarkMessageBox
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(400, 132);
            Controls.Add(TextPanel);
            Controls.Add(IconPB);
            Controls.Add(ButtonPanel);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DarkMessageBox";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Message";
            KeyDown += DarkMessageBox_KeyDown;
            ((System.ComponentModel.ISupportInitialize)IconPB).EndInit();
            TextPanel.ResumeLayout(false);
            TextPanel.PerformLayout();
            ButtonPanel.ResumeLayout(false);
            ButtonPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox IconPB;
        private Panel TextPanel;
        private Label MessageL;
        private FlowLayoutPanel ButtonPanel;
        private Button Button1;
        private Button Button2;
        private Button Button3;
    }
}
