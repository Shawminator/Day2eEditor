namespace Day2eEditor
{
    partial class AddTypes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddTypes));
            _grid = new Day2eEditor.DarkDataGridView();
            NameGridColumn = new DataGridViewTextBoxColumn();
            nominal = new DataGridViewTextBoxColumn();
            lifetime = new DataGridViewTextBoxColumn();
            restock = new DataGridViewTextBoxColumn();
            min = new DataGridViewTextBoxColumn();
            quantmin = new DataGridViewTextBoxColumn();
            quantmax = new DataGridViewTextBoxColumn();
            cost = new DataGridViewTextBoxColumn();
            Flags = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            Tags = new DataGridViewTextBoxColumn();
            Usages = new DataGridViewTextBoxColumn();
            Values = new DataGridViewTextBoxColumn();
            SelectProjectFolderbutton = new Button();
            label2 = new Label();
            textBox1 = new Day2eEditor.DarkTextBox();
            textBox2 = new Day2eEditor.DarkTextBox();
            label3 = new Label();
            button4 = new Button();
            button2 = new Button();
            button3 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            SuspendLayout();
            // 
            // _grid
            // 
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.Columns.AddRange(new DataGridViewColumn[] { NameGridColumn, nominal, lifetime, restock, min, quantmin, quantmax, cost, Flags, Category, Tags, Usages, Values });
            _grid.Location = new Point(12, 95);
            _grid.Name = "_grid";
            _grid.Size = new Size(1094, 416);
            _grid.TabIndex = 7;
            _grid.CellDoubleClick += _grid_CellDoubleClick;
            _grid.CellFormatting += _grid_CellFormatting;
            _grid.KeyDown += _grid_KeyDown;
            // 
            // NameGridColumn
            // 
            NameGridColumn.HeaderText = "Classname";
            NameGridColumn.Name = "NameGridColumn";
            NameGridColumn.Width = 89;
            // 
            // nominal
            // 
            nominal.HeaderText = "nominal";
            nominal.Name = "nominal";
            nominal.Width = 76;
            // 
            // lifetime
            // 
            lifetime.HeaderText = "lifetime";
            lifetime.Name = "lifetime";
            lifetime.Width = 72;
            // 
            // restock
            // 
            restock.HeaderText = "restock";
            restock.Name = "restock";
            restock.Width = 70;
            // 
            // min
            // 
            min.HeaderText = "min";
            min.Name = "min";
            min.Width = 53;
            // 
            // quantmin
            // 
            quantmin.HeaderText = "quantmin";
            quantmin.Name = "quantmin";
            quantmin.Width = 84;
            // 
            // quantmax
            // 
            quantmax.HeaderText = "quantmax";
            quantmax.Name = "quantmax";
            quantmax.Width = 85;
            // 
            // cost
            // 
            cost.HeaderText = "cost";
            cost.Name = "cost";
            cost.Width = 54;
            // 
            // Flags
            // 
            Flags.HeaderText = "Flags";
            Flags.Name = "Flags";
            Flags.Resizable = DataGridViewTriState.True;
            Flags.SortMode = DataGridViewColumnSortMode.NotSortable;
            Flags.Width = 40;
            // 
            // Category
            // 
            Category.HeaderText = "Category";
            Category.Name = "Category";
            Category.Resizable = DataGridViewTriState.True;
            Category.SortMode = DataGridViewColumnSortMode.NotSortable;
            Category.Width = 61;
            // 
            // Tags
            // 
            Tags.HeaderText = "Tags";
            Tags.Name = "Tags";
            Tags.Width = 56;
            // 
            // Usages
            // 
            Usages.HeaderText = "Usages";
            Usages.Name = "Usages";
            Usages.Width = 69;
            // 
            // Values
            // 
            Values.HeaderText = "Values";
            Values.Name = "Values";
            Values.Width = 65;
            // 
            // SelectProjectFolderbutton
            // 
            SelectProjectFolderbutton.BackColor = Color.FromArgb(56, 56, 56);
            SelectProjectFolderbutton.FlatStyle = FlatStyle.Flat;
            SelectProjectFolderbutton.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectProjectFolderbutton.ForeColor = Color.FromArgb(230, 230, 230);
            SelectProjectFolderbutton.Location = new Point(483, 66);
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
            label2.Location = new Point(12, 41);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 28;
            label2.Text = "New Filename";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(56, 56, 56);
            textBox1.ForeColor = Color.FromArgb(230, 230, 230);
            textBox1.Location = new Point(100, 38);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(406, 23);
            textBox1.TabIndex = 29;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(56, 56, 56);
            textBox2.ForeColor = Color.FromArgb(230, 230, 230);
            textBox2.Location = new Point(100, 67);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(377, 23);
            textBox2.TabIndex = 31;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 70);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 30;
            label3.Text = "CE Path";
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(56, 56, 56);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Location = new Point(12, 6);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button4.ForeColor = Color.FromArgb(230, 230, 230);
            button4.Name = "button4";
            button4.Size = new Size(117, 23);
            button4.TabIndex = 32;
            button4.Text = "Import from XML";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(56, 56, 56);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(135, 6);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button2.ForeColor = Color.FromArgb(230, 230, 230);
            button2.Name = "button2";
            button2.Size = new Size(179, 23);
            button2.TabIndex = 33;
            button2.Text = "Import from Classname List";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(56, 56, 56);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(320, 6);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button3.ForeColor = Color.FromArgb(230, 230, 230);
            button3.Name = "button3";
            button3.Size = new Size(179, 23);
            button3.TabIndex = 34;
            button3.Text = "Import List from ClipBoard";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(76, 194, 255);
            button5.DialogResult = DialogResult.OK;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Location = new Point(927, 6);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            button5.ForeColor = Color.Black;
            button5.Name = "button5";
            button5.Size = new Size(179, 79);
            button5.TabIndex = 35;
            button5.Text = "Import to Economy";
            button5.UseVisualStyleBackColor = false;
            // 
            // AddTypes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(1130, 534);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(SelectProjectFolderbutton);
            Controls.Add(_grid);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimizeBox = false;
            ShowIcon = false;
            Name = "AddTypes";
            Text = "Add Types";
            Load += AddTypes_Load;
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Day2eEditor.DarkDataGridView _grid;
        private DataGridViewTextBoxColumn NameGridColumn;
        private DataGridViewTextBoxColumn nominal;
        private DataGridViewTextBoxColumn lifetime;
        private DataGridViewTextBoxColumn restock;
        private DataGridViewTextBoxColumn min;
        private DataGridViewTextBoxColumn quantmin;
        private DataGridViewTextBoxColumn quantmax;
        private DataGridViewTextBoxColumn cost;
        private DataGridViewTextBoxColumn Flags;
        private DataGridViewTextBoxColumn Category;
        private DataGridViewTextBoxColumn Tags;
        private DataGridViewTextBoxColumn Usages;
        private DataGridViewTextBoxColumn Values;
        private Button SelectProjectFolderbutton;
        private Label label2;
        private Day2eEditor.DarkTextBox textBox1;
        private Day2eEditor.DarkTextBox textBox2;
        private Label label3;
        private Button button4;
        private Button button2;
        private Button button3;
        private Button button5;
    }
}