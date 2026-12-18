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
            columnsTableLayoutPanel.SuspendLayout();
            buttonBarPanel.SuspendLayout();
            leftButtonsFlowLayoutPanel.SuspendLayout();
            rightButtonsFlowLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // reasonLabel
            //
            reasonLabel.Dock = DockStyle.Top;
            reasonLabel.ForeColor = Color.Gainsboro;
            reasonLabel.Location = new Point(0, 0);
            reasonLabel.Name = "reasonLabel";
            reasonLabel.Padding = new Padding(8, 8, 8, 0);
            reasonLabel.Size = new Size(1284, 48);
            reasonLabel.TabIndex = 3;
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
            columnsTableLayoutPanel.Location = new Point(0, 48);
            columnsTableLayoutPanel.Name = "columnsTableLayoutPanel";
            columnsTableLayoutPanel.Padding = new Padding(6, 0, 6, 0);
            columnsTableLayoutPanel.RowCount = 2;
            columnsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            columnsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            columnsTableLayoutPanel.Size = new Size(1284, 645);
            columnsTableLayoutPanel.TabIndex = 0;
            //
            // localHeaderLabel
            //
            localHeaderLabel.BackColor = Color.FromArgb(28, 82, 45);
            localHeaderLabel.Dock = DockStyle.Fill;
            localHeaderLabel.ForeColor = Color.White;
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
            serverHeaderLabel.ForeColor = Color.White;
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
            localRichTextBox.BackColor = Color.FromArgb(30, 30, 30);
            localRichTextBox.BorderStyle = BorderStyle.None;
            localRichTextBox.DetectUrls = false;
            localRichTextBox.Dock = DockStyle.Fill;
            localRichTextBox.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            localRichTextBox.ForeColor = Color.Gainsboro;
            localRichTextBox.Location = new Point(9, 29);
            localRichTextBox.Name = "localRichTextBox";
            localRichTextBox.ReadOnly = true;
            localRichTextBox.ScrollBars = RichTextBoxScrollBars.ForcedBoth;
            localRichTextBox.Size = new Size(630, 613);
            localRichTextBox.TabIndex = 2;
            localRichTextBox.Text = "";
            localRichTextBox.WordWrap = false;
            localRichTextBox.VScroll += localRichTextBox_VScroll;
            //
            // serverRichTextBox
            //
            serverRichTextBox.BackColor = Color.FromArgb(30, 30, 30);
            serverRichTextBox.BorderStyle = BorderStyle.None;
            serverRichTextBox.DetectUrls = false;
            serverRichTextBox.Dock = DockStyle.Fill;
            serverRichTextBox.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            serverRichTextBox.ForeColor = Color.Gainsboro;
            serverRichTextBox.Location = new Point(645, 29);
            serverRichTextBox.Name = "serverRichTextBox";
            serverRichTextBox.ReadOnly = true;
            serverRichTextBox.ScrollBars = RichTextBoxScrollBars.ForcedBoth;
            serverRichTextBox.Size = new Size(630, 613);
            serverRichTextBox.TabIndex = 3;
            serverRichTextBox.Text = "";
            serverRichTextBox.WordWrap = false;
            serverRichTextBox.VScroll += serverRichTextBox_VScroll;
            //
            // legendLabel
            //
            legendLabel.Dock = DockStyle.Bottom;
            legendLabel.ForeColor = Color.DarkGray;
            legendLabel.Location = new Point(0, 693);
            legendLabel.Name = "legendLabel";
            legendLabel.Padding = new Padding(8, 3, 8, 0);
            legendLabel.Size = new Size(1284, 22);
            legendLabel.TabIndex = 1;
            legendLabel.Text = "Yellow: line differs    Green: only in your copy    Blue: only in the server copy    Grey: no matching line";
            //
            // buttonBarPanel
            //
            buttonBarPanel.BackColor = Color.FromArgb(40, 40, 40);
            buttonBarPanel.Controls.Add(leftButtonsFlowLayoutPanel);
            buttonBarPanel.Controls.Add(rightButtonsFlowLayoutPanel);
            buttonBarPanel.Dock = DockStyle.Bottom;
            buttonBarPanel.Location = new Point(0, 715);
            buttonBarPanel.Name = "buttonBarPanel";
            buttonBarPanel.Padding = new Padding(6);
            buttonBarPanel.Size = new Size(1284, 46);
            buttonBarPanel.TabIndex = 2;
            //
            // leftButtonsFlowLayoutPanel
            //
            leftButtonsFlowLayoutPanel.AutoSize = true;
            leftButtonsFlowLayoutPanel.Controls.Add(nextDiffButton);
            leftButtonsFlowLayoutPanel.Controls.Add(summaryLabel);
            leftButtonsFlowLayoutPanel.Dock = DockStyle.Left;
            leftButtonsFlowLayoutPanel.Location = new Point(6, 6);
            leftButtonsFlowLayoutPanel.Name = "leftButtonsFlowLayoutPanel";
            leftButtonsFlowLayoutPanel.Size = new Size(300, 34);
            leftButtonsFlowLayoutPanel.TabIndex = 0;
            leftButtonsFlowLayoutPanel.WrapContents = false;
            //
            // nextDiffButton
            //
            nextDiffButton.AutoSize = true;
            nextDiffButton.BackColor = Color.FromArgb(60, 63, 65);
            nextDiffButton.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
            nextDiffButton.FlatStyle = FlatStyle.Flat;
            nextDiffButton.ForeColor = Color.Gainsboro;
            nextDiffButton.Location = new Point(4, 2);
            nextDiffButton.Margin = new Padding(4, 2, 4, 2);
            nextDiffButton.Name = "nextDiffButton";
            nextDiffButton.Size = new Size(135, 30);
            nextDiffButton.TabIndex = 0;
            nextDiffButton.Text = "Next difference (F3)";
            nextDiffButton.UseVisualStyleBackColor = false;
            nextDiffButton.Click += nextDiffButton_Click;
            //
            // summaryLabel
            //
            summaryLabel.AutoSize = true;
            summaryLabel.ForeColor = Color.Gainsboro;
            summaryLabel.Location = new Point(153, 9);
            summaryLabel.Margin = new Padding(10, 9, 10, 0);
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
            rightButtonsFlowLayoutPanel.Location = new Point(660, 6);
            rightButtonsFlowLayoutPanel.Name = "rightButtonsFlowLayoutPanel";
            rightButtonsFlowLayoutPanel.Size = new Size(618, 34);
            rightButtonsFlowLayoutPanel.TabIndex = 1;
            rightButtonsFlowLayoutPanel.WrapContents = false;
            //
            // keepLocalButton
            //
            keepLocalButton.AutoSize = true;
            keepLocalButton.BackColor = Color.FromArgb(60, 63, 65);
            keepLocalButton.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
            keepLocalButton.FlatStyle = FlatStyle.Flat;
            keepLocalButton.ForeColor = Color.Gainsboro;
            keepLocalButton.Location = new Point(4, 2);
            keepLocalButton.Margin = new Padding(4, 2, 4, 2);
            keepLocalButton.Name = "keepLocalButton";
            keepLocalButton.Size = new Size(160, 30);
            keepLocalButton.TabIndex = 0;
            keepLocalButton.Text = "Keep my copy (upload it)";
            keepLocalButton.UseVisualStyleBackColor = false;
            keepLocalButton.Click += keepLocalButton_Click;
            //
            // useServerButton
            //
            useServerButton.AutoSize = true;
            useServerButton.BackColor = Color.FromArgb(60, 63, 65);
            useServerButton.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
            useServerButton.FlatStyle = FlatStyle.Flat;
            useServerButton.ForeColor = Color.Gainsboro;
            useServerButton.Location = new Point(172, 2);
            useServerButton.Margin = new Padding(4, 2, 4, 2);
            useServerButton.Name = "useServerButton";
            useServerButton.Size = new Size(215, 30);
            useServerButton.TabIndex = 1;
            useServerButton.Text = "Use the server copy (download it)";
            useServerButton.UseVisualStyleBackColor = false;
            useServerButton.Click += useServerButton_Click;
            //
            // skipButton
            //
            skipButton.AutoSize = true;
            skipButton.BackColor = Color.FromArgb(60, 63, 65);
            skipButton.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
            skipButton.FlatStyle = FlatStyle.Flat;
            skipButton.ForeColor = Color.Gainsboro;
            skipButton.Location = new Point(395, 2);
            skipButton.Margin = new Padding(4, 2, 4, 2);
            skipButton.Name = "skipButton";
            skipButton.Size = new Size(100, 30);
            skipButton.TabIndex = 2;
            skipButton.Text = "Skip this file";
            skipButton.UseVisualStyleBackColor = false;
            skipButton.Click += skipButton_Click;
            //
            // stopButton
            //
            stopButton.AutoSize = true;
            stopButton.BackColor = Color.FromArgb(60, 63, 65);
            stopButton.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
            stopButton.FlatStyle = FlatStyle.Flat;
            stopButton.ForeColor = Color.Gainsboro;
            stopButton.Location = new Point(503, 2);
            stopButton.Margin = new Padding(4, 2, 4, 2);
            stopButton.Name = "stopButton";
            stopButton.Size = new Size(75, 30);
            stopButton.TabIndex = 3;
            stopButton.Text = "Stop";
            stopButton.UseVisualStyleBackColor = false;
            stopButton.Click += stopButton_Click;
            //
            // FileConflictForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            CancelButton = skipButton;
            ClientSize = new Size(1284, 761);
            Controls.Add(columnsTableLayoutPanel);
            Controls.Add(legendLabel);
            Controls.Add(buttonBarPanel);
            Controls.Add(reasonLabel);
            ForeColor = Color.Gainsboro;
            KeyPreview = true;
            MinimumSize = new Size(800, 450);
            Name = "FileConflictForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "File conflict";
            Shown += FileConflictForm_Shown;
            KeyDown += FileConflictForm_KeyDown;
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
    }
}
