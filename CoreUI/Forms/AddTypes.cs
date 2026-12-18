using System.ComponentModel;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Day2eEditor
{
    public partial class AddTypes : Form
    {
        private FormController controller;
        private readonly BindingSource _binding = new();
        public BindingList<TypeEntry> _entries = new BindingList<TypeEntry>();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string moddir
        {
            get { return textBox2.Text; }
            set { textBox2.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string typesname
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }

        // Lookup lists (replace with your actual lists as needed)
        private readonly List<listsCategory> _categories = new List<listsCategory>();
        private readonly List<string> _flags = new List<string>();
        private readonly List<listsTag> _tagOptions = new List<listsTag>();
        private readonly List<object> _usageOptions = new List<object>();
        private readonly List<object> _ValueOptions = new List<object>();

        public AddTypes()
        {
            InitializeComponent();
            controller = new FormController(
                this,
                TitlePanel,
                ResizePanel,
                TitleLabel,
                label1,
                CloseButton,
                null
            );
            PopulateDefs();
            SetupGrid();
            this.Disposed += (s, e) => controller.Dispose();
        }

        private void PopulateDefs()
        {
            _categories.Add(new listsCategory()
            {
                name = "other"
            });
            foreach (listsCategory cat in AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.categories)
            {
                _categories.Add(cat);
            }
            foreach (listsTag tag in AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.tags)
            {
                _tagOptions.Add(tag);
            }
            _flags.AddRange("count_in_cargo", "count_in_hoarder", "count_in_map", "count_in_player", "crafted", "deloot");
            _usageOptions.AddRange(AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.usageflags);
            _usageOptions.AddRange(AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionuserConfig.Data.usageflags);
            _ValueOptions.AddRange(AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.valueflags);
            _ValueOptions.AddRange(AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionuserConfig.Data.valueflags);
        }
        private void SetupGrid()
        {
            _grid.DefaultCellStyle.ForeColor = SystemColors.ActiveCaptionText;
            _grid.AutoGenerateColumns = false;
            NameGridColumn.DataPropertyName = "Name";
            nominal.DataPropertyName = "Nominal";
            lifetime.DataPropertyName = "Lifetime";
            restock.DataPropertyName = "Restock";
            min.DataPropertyName = "Min";
            quantmin.DataPropertyName = "QuantMin";
            quantmax.DataPropertyName = "QuantMax";
            cost.DataPropertyName = "Cost";
            Flags.DataPropertyName = "Flags";
            _grid.Columns["Flags"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Category.DataPropertyName = "Category";
            Tags.DataPropertyName = "Tags";
            _grid.Columns["Tags"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Usages.DataPropertyName = "Usages";
            _grid.Columns["Usages"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Values.DataPropertyName = "Values";
            _grid.Columns["Values"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            _grid.DataSource = _entries;

        }
        private void AddTypes_Load(object sender, EventArgs e)
        {
            var economymanager = AppServices.GetRequired<EconomyManager>();
        }
        private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (_grid.IsCurrentCellInEditMode)
            {
                _grid.EndEdit(); // commit any pending edits
            }
            var entry = _grid.Rows[e.RowIndex].DataBoundItem as TypeEntry;
            if (entry == null) return;
            var cellRect = _grid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
            var screenPoint = _grid.PointToScreen(new Point(cellRect.X, cellRect.Y));
            // Flags column
            if (e.ColumnIndex == _grid.Columns["Flags"].Index)
            {
                var popup = new FlagsEditorForm(_flags, entry.Flags, updatedFlags =>
                {
                    entry.Flags = updatedFlags;
                    _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                    _grid.AutoResizeColumn(e.ColumnIndex, DataGridViewAutoSizeColumnMode.AllCells);
                });

                // Close popup when clicking anywhere else
                popup.Deactivate += (s, args) => popup.Close();

                popup.Location = screenPoint;
                popup.Show();
            }

            // Category column
            else if (e.ColumnIndex == _grid.Columns["Category"].Index)
            {
                string listcatname = "";
                if (entry.Category == null)
                    listcatname = "other";
                else listcatname = entry.Category.Name;

                var popup = new CategoryPopupForm(_categories, new listsCategory() { name = listcatname }, selectedCategory =>
                {
                    entry.ChangeCategory(selectedCategory);
                    _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                    _grid.AutoResizeColumn(e.ColumnIndex, DataGridViewAutoSizeColumnMode.AllCells);
                });

                // Close popup when clicking anywhere else
                popup.Deactivate += (s, args) => popup.Close();

                popup.Location = screenPoint;
                popup.Show();
            }
            // Usages column
            else if (e.ColumnIndex == _grid.Columns["Tags"].Index)
            {
                var popup = new TagsEditorForm(
                    _tagOptions,
                    entry.Tags,
                    addSelectedTag: tag =>
                    {
                        if (tag is listsTag t)
                        {
                            entry.AddNewTag(t);
                        }
                        _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                        _grid.AutoResizeColumn(e.ColumnIndex, DataGridViewAutoSizeColumnMode.AllCells);
                    },
                    removeSelectedTag: tag =>
                    {
                        entry.RemoveTag(tag);
                        _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                        _grid.AutoResizeColumn(e.ColumnIndex, DataGridViewAutoSizeColumnMode.AllCells);
                    }

                );

                // Close popup when clicking anywhere else
                popup.Deactivate += (s, args) => popup.Close();

                popup.Location = screenPoint;
                popup.Show();
            }
            // Usages column
            else if (e.ColumnIndex == _grid.Columns["Usages"].Index)
            {
                var popup = new UsageEditorForm(
                    _usageOptions,
                    entry.Usages,
                    addSelectedUsage: usage =>
                    {
                        if (usage is listsUsage u)
                        {
                            entry.AddNewUsage(u);
                        }
                        else if (usage is user_listsUser uu)
                        {
                            entry.AddNewUserUsage(uu);
                        }
                        _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                        _grid.AutoResizeColumn(e.ColumnIndex, DataGridViewAutoSizeColumnMode.AllCells);
                    },
                    removeSelectedUsage: usage =>
                    {
                        entry.RemoveUsage(usage);
                        _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                        _grid.AutoResizeColumn(e.ColumnIndex, DataGridViewAutoSizeColumnMode.AllCells);
                    }

                );

                // Close popup when clicking anywhere else
                popup.Deactivate += (s, args) => popup.Close();

                popup.Location = screenPoint;
                popup.Show();
            }
            // Values column
            else if (e.ColumnIndex == _grid.Columns["Values"].Index)
            {
                var popup = new ValuesEditorForm(
                    _ValueOptions,
                    entry.Values,
                    addSelectedValue: value =>
                    {
                        if (value is listsValue v)
                        {
                            entry.AddTier(v.name);
                        }
                        else if (value is user_listsUser1 vv)
                        {
                            entry.AddUserTier(vv.name);
                        }
                        _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                        _grid.AutoResizeColumn(e.ColumnIndex, DataGridViewAutoSizeColumnMode.AllCells);
                    },
                    removeSelectedValue: value =>
                    {
                        if (value is listsValue v)
                        {
                            entry.RemoveTier(v.name);
                        }
                        else if (value is user_listsUser1 vv)
                        {
                            entry.RemoveUserTier(vv.name);
                        }
                        _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                        _grid.AutoResizeColumn(e.ColumnIndex, DataGridViewAutoSizeColumnMode.AllCells);
                    }

                );

                // Close popup when clicking anywhere else
                popup.Deactivate += (s, args) => popup.Close();

                popup.Location = screenPoint;
                popup.Show();
            }
        }
        private void _grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_grid.Columns[e.ColumnIndex].Name == "Flags" && e.RowIndex >= 0)
            {
                var entry = _grid.Rows[e.RowIndex].DataBoundItem as TypeEntry;
                if (entry != null && entry.Flags != null)
                {
                    var flags = entry.Flags;
                    e.Value = entry.Flags.ToString();
                }
            }
            if (_grid.Columns[e.ColumnIndex].Name == "Tags" && e.RowIndex >= 0)
            {
                var entry = _grid.Rows[e.RowIndex].DataBoundItem as TypeEntry;
                if (entry != null && entry.Tags != null)
                {
                    List<string> TagString = new();
                    foreach (Tag t in entry.Tags)
                    {
                        TagString.Add(t.ToString());
                    }
                    e.Value = string.Join(", ", TagString);
                }
            }
            if (_grid.Columns[e.ColumnIndex].Name == "Usages" && e.RowIndex >= 0)
            {
                var entry = _grid.Rows[e.RowIndex].DataBoundItem as TypeEntry;
                if (entry != null && entry.Usages != null)
                {
                    List<string> UsageString = new();
                    foreach (Usage u in entry.Usages)
                    {
                        UsageString.Add(u.ToString());
                    }
                    e.Value = string.Join(", ", UsageString);
                }
            }
            if (_grid.Columns[e.ColumnIndex].Name == "Values" && e.RowIndex >= 0)
            {
                var entry = _grid.Rows[e.RowIndex].DataBoundItem as TypeEntry;
                if (entry != null && entry.Values != null)
                {
                    List<string> ValueString = new();
                    foreach (Value v in entry.Values)
                    {
                        ValueString.Add(v.ToString());
                    }
                    e.Value = string.Join(", ", ValueString);
                }
            }
        }
        private void SelectProjectFolderbutton_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.InitialDirectory = AppServices.GetRequired<EconomyManager>().basePath;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBox2.Text = dialog.SelectedPath.Replace(AppServices.GetRequired<EconomyManager>().basePath + "\\", "").Replace("\\", "/");
                moddir = textBox2.Text;
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog();
            if (openfile.ShowDialog() == DialogResult.OK)
            {
                TypesFile newtypes = new TypesFile(openfile.FileName);
                newtypes.Data = TypesConfig.LoadTypesXmlCustom(openfile.FileName, newtypes);
                if (newtypes.HasErrors)
                {
                    MessageBox.Show($"{Path.GetFileName(openfile.FileName)} could not be read, so nothing was imported.\n\n{string.Join("\n", newtypes.Errors)}",
                        "Import Types", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _entries = newtypes.Data.TypeList;
                _grid.DataSource = _entries;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog();
            if (openfile.ShowDialog() == DialogResult.OK)
            {
                ReplaceEntries(ReadPlainList(File.ReadAllText(openfile.FileName)));
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            string clipboardText = Clipboard.GetText()?.Trim();

            if (string.IsNullOrWhiteSpace(clipboardText))
                return;

            try
            {
                ReplaceEntries(LooksLikeXml(clipboardText) ? ReadXmlOrFragment(clipboardText) : ReadPlainList(clipboardText));
            }
            catch (Exception ex)
            {
                MessageBoxAtCursor.Show("Warning",$"Failed to import clipboard data.\r\n\r\n{ex.Message}");
            }

        }
        private bool LooksLikeXml(string text)
        {
            text = text.TrimStart();
            return text.StartsWith("<?xml") ||
                   text.StartsWith("<types") ||
                   text.StartsWith("<type");
        }
        // The list is only replaced once the new entries have been read, so a cancelled or failed import keeps it
        private void ReplaceEntries(List<TypeEntry> entries)
        {
            _entries.Clear();
            foreach (TypeEntry entry in entries)
                _entries.Add(entry);
        }
        private List<TypeEntry> ReadPlainList(string text)
        {
            var entries = new List<TypeEntry>();
            string[] lines = text.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries);

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (line.Length == 0)
                    continue;
                entries.Add(new TypeEntry
                {
                    Name = line,
                    NameSpecified = true,

                    Nominal = 10,
                    NominalSpecified = true,

                    Lifetime = 28800,
                    LifetimeSpecified = true,

                    Restock = 0,
                    RestockSpecified = true,

                    Min = 5,
                    MinSpecified = true,

                    QuantMin = -1,
                    QuantMinSpecified = true,

                    QuantMax = -1,
                    QuantMaxSpecified = true,

                    Cost = 100,
                    CostSpecified = true,

                    Flags = new Flags()
                });
            }
            return entries;
        }
        private List<TypeEntry> ReadXmlOrFragment(string xmlText)
        {
            Types imported;

            // Full document already has <types> root
            if (xmlText.Contains("<types"))
            {
                imported = DeserializeTypes(xmlText);
            }
            else
            {
                // Fragment of one or more <type> nodes only
                string wrapped = $"<types>{xmlText}</types>";
                imported = DeserializeTypes(wrapped);
            }

            return imported?.TypeList?.ToList() ?? new List<TypeEntry>();
        }

        private Types DeserializeTypes(string xml)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Types));

            using StringReader reader = new StringReader(xml);
            return (Types)serializer.Deserialize(reader);
        }
        private List<List<object>> _copiedCells;
        private void _grid_KeyDown(object sender, KeyEventArgs e)
        {
            if (_grid.SelectedCells.Count == 0) return;

            if (e.Control && e.KeyCode == Keys.C)
            {
                CopySelectedCells();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.V)
            {
                PasteCopiedCells();
                e.Handled = true;
            }
        }
        private void CopySelectedCells()
        {
            var selectedCells = _grid.SelectedCells.Cast<DataGridViewCell>()
                                     .OrderBy(c => c.RowIndex)
                                     .ThenBy(c => c.ColumnIndex)
                                     .ToList();

            int minRow = selectedCells.Min(c => c.RowIndex);
            int maxRow = selectedCells.Max(c => c.RowIndex);
            int minCol = selectedCells.Min(c => c.ColumnIndex);
            int maxCol = selectedCells.Max(c => c.ColumnIndex);

            _copiedCells = new List<List<object>>();

            for (int r = minRow; r <= maxRow; r++)
            {
                var rowData = new List<object>();
                for (int c = minCol; c <= maxCol; c++)
                {
                    var entry = (TypeEntry)_grid.Rows[r].DataBoundItem;
                    var property = typeof(TypeEntry).GetProperty(_grid.Columns[c].DataPropertyName);
                    rowData.Add(CopyCellValue(property.GetValue(entry)));
                }
                _copiedCells.Add(rowData);
            }
        }
        private void PasteCopiedCells()
        {
            if (_copiedCells == null || _copiedCells.Count == 0) return;

            // Get the selected cells
            var selectedCells = _grid.SelectedCells.Cast<DataGridViewCell>()
                                      .OrderBy(c => c.RowIndex)
                                      .ThenBy(c => c.ColumnIndex)
                                      .ToList();

            int copiedRows = _copiedCells.Count;
            int copiedCols = _copiedCells[0].Count;

            // Determine bounds of selection
            int minRow = selectedCells.Min(c => c.RowIndex);
            int minCol = selectedCells.Min(c => c.ColumnIndex);

            // Paste only into the selected cells
            foreach (var cell in selectedCells)
            {
                var entry = cell.OwningRow.DataBoundItem as TypeEntry;
                if (entry == null) continue;

                int rOffset = cell.RowIndex - minRow;
                int cOffset = cell.ColumnIndex - minCol;

                // Wrap around if copied block smaller than selection
                var value = _copiedCells[rOffset % copiedRows][cOffset % copiedCols];

                var property = typeof(TypeEntry).GetProperty(_grid.Columns[cell.ColumnIndex].DataPropertyName);
                if (property == null) continue;

                // Handle type conversion safely
                if (value != null && !property.PropertyType.IsAssignableFrom(value.GetType()))
                {
                    try
                    {
                        value = Convert.ChangeType(value, property.PropertyType);
                    }
                    catch
                    {
                        continue; // skip if cannot convert
                    }
                }

                property.SetValue(entry, CopyCellValue(value));
            }

            _grid.Refresh();
        }
        // Flags, category, tags, usages and values are objects, so each pasted cell gets its own copy.
        // Otherwise the rows would share one object and editing one row would change them all.
        private static object CopyCellValue(object value)
        {
            return value switch
            {
                Flags f => f.Clone(),
                Category c => c.Clone(),
                BindingList<Tag> tags => new BindingList<Tag>(tags.Select(x => x.Clone()).ToList()),
                BindingList<Usage> usages => new BindingList<Usage>(usages.Select(x => x.Clone()).ToList()),
                BindingList<Value> values => new BindingList<Value>(values.Select(x => x.Clone()).ToList()),
                _ => value
            };
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            typesname = textBox1.Text;
        }

    }

}


