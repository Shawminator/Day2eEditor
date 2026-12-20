namespace CoreUI.Forms
{
    partial class AdvancedColorPickerForm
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
            btnPickColor = new Button();
            trackBarAlpha = new Day2eEditor.DarkTrackBar();
            lblAlphaValue = new Label();
            panelPreview = new Panel();
            lblColorCode = new Label();
            btnOK = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            lblColorCodeints = new Label();
            ((System.ComponentModel.ISupportInitialize)trackBarAlpha).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnPickColor
            // 
            btnPickColor.Location = new Point(18, 15);
            btnPickColor.BackColor = Color.FromArgb(56, 56, 56);
            btnPickColor.FlatStyle = FlatStyle.Flat;
            btnPickColor.FlatAppearance.BorderSize = 0;
            btnPickColor.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            btnPickColor.ForeColor = Color.FromArgb(230, 230, 230);
            btnPickColor.UseVisualStyleBackColor = false;
            btnPickColor.Name = "btnPickColor";
            btnPickColor.Size = new Size(283, 23);
            btnPickColor.TabIndex = 8;
            btnPickColor.Text = "Pick Base Color";
            btnPickColor.Click += btnPickColor_Click;
            // 
            // trackBarAlpha
            // 
            trackBarAlpha.Location = new Point(18, 53);
            trackBarAlpha.Maximum = 255;
            trackBarAlpha.Name = "trackBarAlpha";
            trackBarAlpha.Size = new Size(200, 45);
            trackBarAlpha.TabIndex = 9;
            trackBarAlpha.Value = 255;
            trackBarAlpha.Scroll += trackBarAlpha_Scroll;
            // 
            // lblAlphaValue
            // 
            lblAlphaValue.AutoSize = true;
            lblAlphaValue.Location = new Point(228, 53);
            lblAlphaValue.Name = "lblAlphaValue";
            lblAlphaValue.Size = new Size(62, 15);
            lblAlphaValue.TabIndex = 10;
            lblAlphaValue.Text = "Alpha: 255";
            // 
            // panelPreview
            // 
            panelPreview.BorderStyle = BorderStyle.FixedSingle;
            panelPreview.Location = new Point(18, 101);
            panelPreview.Name = "panelPreview";
            panelPreview.Size = new Size(100, 100);
            panelPreview.TabIndex = 11;
            // 
            // lblColorCode
            // 
            lblColorCode.AutoSize = true;
            lblColorCode.Location = new Point(124, 101);
            lblColorCode.Name = "lblColorCode";
            lblColorCode.Size = new Size(103, 15);
            lblColorCode.TabIndex = 12;
            lblColorCode.Text = "ARGB: 0xFFFF0000";
            // 
            // btnOK
            // 
            btnOK.Location = new Point(18, 213);
            btnOK.BackColor = Color.FromArgb(76, 194, 255);
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            btnOK.ForeColor = Color.Black;
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(283, 23);
            btnOK.TabIndex = 13;
            btnOK.Text = "OK";
            btnOK.Click += btnOK_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(328, 257);
            panel1.TabIndex = 14;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(lblColorCodeints);
            panel2.Controls.Add(btnPickColor);
            panel2.Controls.Add(btnOK);
            panel2.Controls.Add(panelPreview);
            panel2.Controls.Add(lblAlphaValue);
            panel2.Controls.Add(lblColorCode);
            panel2.Controls.Add(trackBarAlpha);
            panel2.Location = new Point(3, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(322, 254);
            panel2.TabIndex = 15;
            // 
            // lblColorCodeints
            // 
            lblColorCodeints.AutoSize = true;
            lblColorCodeints.Location = new Point(124, 127);
            lblColorCodeints.Name = "lblColorCodeints";
            lblColorCodeints.Size = new Size(103, 15);
            lblColorCodeints.TabIndex = 14;
            lblColorCodeints.Text = "ARGB: 0xFFFF0000";
            // 
            // AdvancedColorPickerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(328, 257);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            Name = "AdvancedColorPickerForm";
            Text = "Pick a Colour";
            ((System.ComponentModel.ISupportInitialize)trackBarAlpha).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnPickColor;
        private Day2eEditor.DarkTrackBar trackBarAlpha;
        private Label lblAlphaValue;
        private Panel panelPreview;
        private Label lblColorCode;
        private Button btnOK;
        private Panel panel1;
        private Panel panel2;
        private Label lblColorCodeints;
    }
}