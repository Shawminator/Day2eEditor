namespace DayZFileManagerPlugin
{
    partial class FileConflictForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FileConflictForm));
            TitlePanel = new Panel();
            CloseButton = new Button();
            TitleLabel = new Label();
            reasonLabel = new Label();
            columnsTableLayoutPanel = new TableLayoutPanel();
            localHeaderLabel = new Label();
            serverHeaderLabel = new Label();
            localRichTextBox = new RichTextBox();
            serverRichTextBox = new RichTextBox();
            legendLabel = new Label();
            buttonBarPanel = new Panel();
            leftButtonsFlowLayoutPanel = new FlowLayoutPanel();
            nextDiffButton = new Button();
            summaryLabel = new Label();
            rightButtonsFlowLayoutPanel = new FlowLayoutPanel();
            keepLocalButton = new Button();
            useServerButton = new Button();
            skipButton = new Button();
            stopButton = new Button();
            ResizePanel = new Panel();
            TitlePanel.SuspendLayout();
            columnsTableLayoutPanel.SuspendLayout();
            buttonBarPanel.SuspendLayout();
            leftButtonsFlowLayoutPanel.SuspendLayout();
            rightButtonsFlowLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // TitlePanel
            //
            TitlePanel.BackColor = Color.Black;
            TitlePanel.Controls.Add(CloseButton);
            TitlePanel.Controls.Add(TitleLabel);
            TitlePanel.Dock = DockStyle.Top;
            TitlePanel.Location = new Point(0, 0);
            TitlePanel.Name = "TitlePanel";
            TitlePanel.Size = new Size(1284, 28);
            TitlePanel.TabIndex = 0;
            //
            // CloseButton
            //
            CloseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CloseButton.BackColor = Color.Black;
            CloseButton.FlatStyle = FlatStyle.Popup;
            CloseButton.Font = new Font("Segoe UI", 12F);
            CloseButton.ForeColor = Color.DarkRed;
            CloseButton.Location = new Point(1243, 0);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(41, 28);
            CloseButton.TabIndex = 1;
            CloseButton.Text = "X";
            CloseButton.UseVisualStyleBackColor = false;
            //
            // TitleLabel
            //
            TitleLabel.Dock = DockStyle.Fill;
            TitleLabel.ForeColor = Color.FromArgb(75, 110, 175);
            TitleLabel.Location = new Point(0, 0);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(1284, 28);
            TitleLabel.TabIndex = 0;
            TitleLabel.Text = "File Conflict";
            TitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            //
            // reasonLabel
            //
            reasonLabel.Dock = DockStyle.Top;
            reasonLabel.Location = new Point(0, 28);
            reasonLabel.Name = "reasonLabel";
            reasonLabel.Padding = new Padding(8, 8, 8, 0);
            reasonLabel.Size = new Size(1284, 48);
            reasonLabel.TabIndex = 1;
            reasonLabel.Text = "Why the user needs to choose goes here.";
            //
            // columnsTableLayoutPanel
            //
            columnsTableLayoutPanel.ColumnCount = 2;
            columnsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            columnsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            columnsTableLayoutPanel.Controls.Add(localHeaderLabel, 0, 0);
            columnsTableLayoutPanel.Controls.Add(serverHeaderLabel, 1, 0);
            columnsTableLayoutPanel.Controls.Add(localRichTextBox, 0, 1);
            columnsTableLayoutPanel.Controls.Add(serverRichTextBox, 1, 1);
            columnsTableLayoutPanel.Dock = DockStyle.Fill;
            columnsTableLayoutPanel.Location = new Point(0, 76);
            columnsTableLayoutPanel.Name = "columnsTableLayoutPanel";
            columnsTableLayoutPanel.Padding = new Padding(6, 0, 6, 0);
            columnsTableLayoutPanel.RowCount = 2;
            columnsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            columnsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            columnsTableLayoutPanel.Size = new Size(1284, 628);
            columnsTableLayoutPanel.TabIndex = 2;
            //
            // localHeaderLabel
            //
            localHeaderLabel.BackColor = Color.FromArgb(28, 82, 45);
            localHeaderLabel.Dock = DockStyle.Fill;
            localHeaderLabel.Location = new Point(9, 3);
            localHeaderLabel.Margin = new Padding(3, 3, 3, 0);
            localHeaderLabel.Name = "localHeaderLabel";
            localHeaderLabel.Padding = new Padding(6, 0, 0, 0);
            localHeaderLabel.Size = new Size(630, 23);
            localHeaderLabel.TabIndex = 0;
            localHeaderLabel.Text = "Your copy (waiting to upload)";
            localHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // serverHeaderLabel
            //
            serverHeaderLabel.BackColor = Color.FromArgb(30, 62, 105);
            serverHeaderLabel.Dock = DockStyle.Fill;
            serverHeaderLabel.Location = new Point(645, 3);
            serverHeaderLabel.Margin = new Padding(3, 3, 3, 0);
            serverHeaderLabel.Name = "serverHeaderLabel";
            serverHeaderLabel.Padding = new Padding(6, 0, 0, 0);
            serverHeaderLabel.Size = new Size(630, 23);
            serverHeaderLabel.TabIndex = 1;
            serverHeaderLabel.Text = "Server copy";
            serverHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // localRichTextBox
            //
            localRichTextBox.BackColor = Color.FromArgb(60, 63, 65);
            localRichTextBox.DetectUrls = false;
            localRichTextBox.Dock = DockStyle.Fill;
            localRichTextBox.Font = new Font("Consolas", 9F);
            localRichTextBox.ForeColor = SystemColors.Control;
            localRichTextBox.Location = new Point(9, 29);
            localRichTextBox.Name = "localRichTextBox";
            localRichTextBox.ReadOnly = true;
            localRichTextBox.ScrollBars = RichTextBoxScrollBars.Both;
            localRichTextBox.Size = new Size(630, 596);
            localRichTextBox.TabIndex = 2;
            localRichTextBox.Text = "";
            localRichTextBox.WordWrap = false;
            localRichTextBox.VScroll += localRichTextBox_VScroll;
            //
            // serverRichTextBox
            //
            serverRichTextBox.BackColor = Color.FromArgb(60, 63, 65);
            serverRichTextBox.DetectUrls = false;
            serverRichTextBox.Dock = DockStyle.Fill;
            serverRichTextBox.Font = new Font("Consolas", 9F);
            serverRichTextBox.ForeColor = SystemColors.Control;
            serverRichTextBox.Location = new Point(645, 29);
            serverRichTextBox.Name = "serverRichTextBox";
            serverRichTextBox.ReadOnly = true;
            serverRichTextBox.ScrollBars = RichTextBoxScrollBars.Both;
            serverRichTextBox.Size = new Size(630, 596);
            serverRichTextBox.TabIndex = 3;
            serverRichTextBox.Text = "";
            serverRichTextBox.WordWrap = false;
            serverRichTextBox.VScroll += serverRichTextBox_VScroll;
            //
            // legendLabel
            //
            legendLabel.Dock = DockStyle.Bottom;
            legendLabel.ForeColor = Color.DarkGray;
            legendLabel.Location = new Point(0, 704);
            legendLabel.Name = "legendLabel";
            legendLabel.Padding = new Padding(8, 3, 8, 0);
            legendLabel.Size = new Size(1284, 22);
            legendLabel.TabIndex = 3;
            legendLabel.Text = "Yellow: line differs    Green: only in your copy    Blue: only in the server copy    Grey: no matching line";
            //
            // buttonBarPanel
            //
            buttonBarPanel.Controls.Add(leftButtonsFlowLayoutPanel);
            buttonBarPanel.Controls.Add(rightButtonsFlowLayoutPanel);
            buttonBarPanel.Dock = DockStyle.Bottom;
            buttonBarPanel.Location = new Point(0, 726);
            buttonBarPanel.Name = "buttonBarPanel";
            buttonBarPanel.Padding = new Padding(6, 3, 30, 3);
            buttonBarPanel.Size = new Size(1284, 35);
            buttonBarPanel.TabIndex = 4;
            //
            // leftButtonsFlowLayoutPanel
            //
            leftButtonsFlowLayoutPanel.AutoSize = true;
            leftButtonsFlowLayoutPanel.Controls.Add(nextDiffButton);
            leftButtonsFlowLayoutPanel.Controls.Add(summaryLabel);
            leftButtonsFlowLayoutPanel.Dock = DockStyle.Left;
            leftButtonsFlowLayoutPanel.Location = new Point(6, 3);
            leftButtonsFlowLayoutPanel.Name = "leftButtonsFlowLayoutPanel";
            leftButtonsFlowLayoutPanel.Size = new Size(300, 29);
            leftButtonsFlowLayoutPanel.TabIndex = 0;
            leftButtonsFlowLayoutPanel.WrapContents = false;
            //
            // nextDiffButton
            //
            nextDiffButton.BackColor = Color.FromArgb(60, 63, 65);
            nextDiffButton.FlatStyle = FlatStyle.Flat;
            nextDiffButton.Location = new Point(3, 3);
            nextDiffButton.Name = "nextDiffButton";
            nextDiffButton.Size = new Size(140, 23);
            nextDiffButton.TabIndex = 0;
            nextDiffButton.Text = "Next difference (F3)";
            nextDiffButton.UseVisualStyleBackColor = false;
            nextDiffButton.Click += nextDiffButton_Click;
            //
            // summaryLabel
            //
            summaryLabel.AutoSize = true;
            summaryLabel.Location = new Point(156, 7);
            summaryLabel.Margin = new Padding(10, 7, 10, 0);
            summaryLabel.Name = "summaryLabel";
            summaryLabel.Size = new Size(118, 15);
            summaryLabel.TabIndex = 1;
            summaryLabel.Text = "Comparing the files...";
            //
            // rightButtonsFlowLayoutPanel
            //
            rightButtonsFlowLayoutPanel.AutoSize = true;
            rightButtonsFlowLayoutPanel.Controls.Add(keepLocalButton);
            rightButtonsFlowLayoutPanel.Controls.Add(useServerButton);
            rightButtonsFlowLayoutPanel.Controls.Add(skipButton);
            rightButtonsFlowLayoutPanel.Controls.Add(stopButton);
            rightButtonsFlowLayoutPanel.Dock = DockStyle.Right;
            rightButtonsFlowLayoutPanel.Location = new Point(658, 3);
            rightButtonsFlowLayoutPanel.Name = "rightButtonsFlowLayoutPanel";
            rightButtonsFlowLayoutPanel.Size = new Size(596, 29);
            rightButtonsFlowLayoutPanel.TabIndex = 1;
            rightButtonsFlowLayoutPanel.WrapContents = false;
            //
            // keepLocalButton
            //
            keepLocalButton.BackColor = Color.FromArgb(60, 63, 65);
            keepLocalButton.FlatStyle = FlatStyle.Flat;
            keepLocalButton.Location = new Point(3, 3);
            keepLocalButton.Name = "keepLocalButton";
            keepLocalButton.Size = new Size(170, 23);
            keepLocalButton.TabIndex = 0;
            keepLocalButton.Text = "Keep my copy (upload it)";
            keepLocalButton.UseVisualStyleBackColor = false;
            keepLocalButton.Click += keepLocalButton_Click;
            //
            // useServerButton
            //
            useServerButton.BackColor = Color.FromArgb(60, 63, 65);
            useServerButton.FlatStyle = FlatStyle.Flat;
            useServerButton.Location = new Point(179, 3);
            useServerButton.Name = "useServerButton";
            useServerButton.Size = new Size(220, 23);
            useServerButton.TabIndex = 1;
            useServerButton.Text = "Use the server copy (download it)";
            useServerButton.UseVisualStyleBackColor = false;
            useServerButton.Click += useServerButton_Click;
            //
            // skipButton
            //
            skipButton.BackColor = Color.FromArgb(60, 63, 65);
            skipButton.FlatStyle = FlatStyle.Flat;
            skipButton.Location = new Point(405, 3);
            skipButton.Name = "skipButton";
            skipButton.Size = new Size(100, 23);
            skipButton.TabIndex = 2;
            skipButton.Text = "Skip this file";
            skipButton.UseVisualStyleBackColor = false;
            skipButton.Click += skipButton_Click;
            //
            // stopButton
            //
            stopButton.BackColor = Color.FromArgb(60, 63, 65);
            stopButton.FlatStyle = FlatStyle.Flat;
            stopButton.Location = new Point(511, 3);
            stopButton.Name = "stopButton";
            stopButton.Size = new Size(82, 23);
            stopButton.TabIndex = 3;
            stopButton.Text = "Stop";
            stopButton.UseVisualStyleBackColor = false;
            stopButton.Click += stopButton_Click;
            //
            // ResizePanel
            //
            ResizePanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ResizePanel.BackgroundImage = (Image)resources.GetObject("ResizePanel.BackgroundImage");
            ResizePanel.BackgroundImageLayout = ImageLayout.Stretch;
            ResizePanel.Location = new Point(1259, 736);
            ResizePanel.Name = "ResizePanel";
            ResizePanel.Size = new Size(25, 25);
            ResizePanel.TabIndex = 5;
            //
            // FileConflictForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 63, 65);
            CancelButton = skipButton;
            ClientSize = new Size(1284, 761);
            Controls.Add(ResizePanel);
            Controls.Add(columnsTableLayoutPanel);
            Controls.Add(legendLabel);
            Controls.Add(buttonBarPanel);
            Controls.Add(reasonLabel);
            Controls.Add(TitlePanel);
            ForeColor = SystemColors.Control;
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            MinimumSize = new Size(800, 450);
            Name = "FileConflictForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "FileConflictForm";
            Shown += FileConflictForm_Shown;
            KeyDown += FileConflictForm_KeyDown;
            TitlePanel.ResumeLayout(false);
            columnsTableLayoutPanel.ResumeLayout(false);
            buttonBarPanel.ResumeLayout(false);
            buttonBarPanel.PerformLayout();
            leftButtonsFlowLayoutPanel.ResumeLayout(false);
            leftButtonsFlowLayoutPanel.PerformLayout();
            rightButtonsFlowLayoutPanel.ResumeLayout(false);
            rightButtonsFlowLayoutPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel TitlePanel;
        private Button CloseButton;
        private Label TitleLabel;
        private Label reasonLabel;
        private TableLayoutPanel columnsTableLayoutPanel;
        private Label localHeaderLabel;
        private Label serverHeaderLabel;
        private RichTextBox localRichTextBox;
        private RichTextBox serverRichTextBox;
        private Label legendLabel;
        private Panel buttonBarPanel;
        private FlowLayoutPanel leftButtonsFlowLayoutPanel;
        private Button nextDiffButton;
        private Label summaryLabel;
        private FlowLayoutPanel rightButtonsFlowLayoutPanel;
        private Button keepLocalButton;
        private Button useServerButton;
        private Button skipButton;
        private Button stopButton;
        private Panel ResizePanel;
    }
}
