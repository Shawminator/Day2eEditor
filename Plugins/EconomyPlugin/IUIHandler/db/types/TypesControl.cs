using Day2eEditor;
using System.ComponentModel;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EconomyPlugin
{
    public partial class TypesControl : UserControl, IUIHandler
    {
        private Type _parentType;
        private TypeEntry _currentdata;
        private BindingList<TypeEntry> _entries;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public TypesControl()
        {
            InitializeComponent();
            PopulateDefs();
            setNumberofTiers();
        }

        public Control GetControl() => this;
        public void LoadFromData(Type parentType, object data, List<TreeNode> selectedNodes)
        {
            _parentType = parentType;
            _currentdata = data as TypeEntry ?? throw new InvalidCastException();
            _nodes = selectedNodes;
            LoadNodesTotypeslist(_nodes);
            _suppressEvents = true;

            textBox1.Text = _currentdata.Name;
            if (_currentdata.Category == null)
                comboBox1.SelectedIndex = 0;
            else
                comboBox1.SelectedIndex = comboBox1.FindStringExact(_currentdata.Category.Name);
            populateUsage();
            PopulateCounts();
            PopulateFlags();
            PopulateTiers();
            PopulateTags();
            _suppressEvents = false;
        }

        private void LoadNodesTotypeslist(List<TreeNode> selectedNodes)
        {
            _entries = new BindingList<TypeEntry>();
            foreach (TreeNode _node in selectedNodes)
            {
                _entries.Add(_node.Tag as TypeEntry);
            }
        }
        private BindingList<TypeEntry> CloneData(BindingList<TypeEntry> data)
        {
            if (data == null) return new BindingList<TypeEntry>();
            return new BindingList<TypeEntry>(data.Select(d => d.Clone()).ToList());
        }
        private void listBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            ListBox lb = sender as ListBox;
            if (e.Index < 0 || lb.Items.Count == 0) return;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var back = new SolidBrush(selected ? Color.FromArgb(0, 95, 184) : lb.BackColor))
                e.Graphics.FillRectangle(back, e.Bounds);
            var textBounds = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, lb.Items[e.Index].ToString(), e.Font, textBounds, selected ? Color.White : lb.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        // The tab strip is hidden; these two buttons pick the page and follow it when the code changes it.
        private void TierModeRB_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
                tabControl3.SelectedIndex = rb == userDefsRB ? 1 : 0;
        }
        private void tabControl3_SelectedIndexChanged(object sender, EventArgs e)
        {
            setDefsRB.Checked = tabControl3.SelectedIndex == 0;
            userDefsRB.Checked = tabControl3.SelectedIndex == 1;
        }
        // The tab control only reports a change once it is on screen, so set the buttons here too
        private void ShowTierPage(int page)
        {
            tabControl3.SelectedIndex = page;
            setDefsRB.Checked = page == 0;
            userDefsRB.Checked = page == 1;
        }
        private void PopulateTiers()
        {
            List<CheckBox> checkboxes = flowLayoutPanel1.Controls.OfType<CheckBox>().ToList();
            foreach (CheckBox cb in checkboxes)
            {
                cb.Checked = false; ;
            }
            checkboxes = flowLayoutPanel2.Controls.OfType<CheckBox>().ToList();
            foreach (CheckBox cb in checkboxes)
            {
                cb.Checked = false;
            }
            if (_currentdata != null && _currentdata.Values != null)
            {
                for (int i = 0; i < _currentdata.Values.Count; i++)
                {
                    if (_currentdata.Values[i].User != null && _currentdata.Values[i].User.Count() > 0 && _currentdata.Values[i].Name == null)
                    {
                        ShowTierPage(1);
                        // Undefined flags are removed when the files load (see RemoveUndefinedFlags), so a flag
                        // without a checkbox here was only removed from the definitions during this session.
                        var box = flowLayoutPanel2.Controls.OfType<CheckBox>().FirstOrDefault(x => x.Tag.ToString() == _currentdata.Values[i].User);
                        if (box != null)
                            box.Checked = true;
                        else
                            Console.WriteLine($"[WARN] {_currentdata.Name} uses value flag '{_currentdata.Values[i].User}', which is no longer defined in the limits definitions.");
                    }
                    else
                    {
                        ShowTierPage(0);

                        // Undefined flags are removed when the files load (see RemoveUndefinedFlags), so a flag
                        // without a checkbox here was only removed from the definitions during this session.
                        var box = flowLayoutPanel1.Controls.OfType<CheckBox>().FirstOrDefault(x => x.Tag.ToString() == _currentdata.Values[i].Name);
                        if (box != null)
                            box.Checked = true;
                        else
                            Console.WriteLine($"[WARN] {_currentdata.Name} uses value flag '{_currentdata.Values[i].Name}', which is no longer defined in the limits definitions.");
                    }
                }
            }
        }
        public void setNumberofTiers()
        {
            _suppressEvents = true;
            List<CheckBox> checkboxes = flowLayoutPanel1.Controls.OfType<CheckBox>().ToList();

            foreach (CheckBox cb in checkboxes)
            {
                cb.Visible = false;

            }

            int index = AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.valueflags.Count;
            for (int i = 0; i < AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.valueflags.Count; i++)
            {
                listsValue value = AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.valueflags[i];
                CheckBox cb = checkboxes[i];
                cb.Tag = value.name;
                cb.Checked = false;
                cb.Visible = true;
                cb.Text = value.name;
                index--;
            }

            checkboxes = flowLayoutPanel2.Controls.OfType<CheckBox>().ToList();
            checkboxes = checkboxes.OrderBy(x => x.Name).ToList();
            foreach (CheckBox cb in checkboxes)
            {
                cb.Visible = false;
            }


            index = 0;
            foreach (user_listsUser1 user in AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionuserConfig.Data.valueflags)
            {
                CheckBox cb = checkboxes[index];
                cb.Tag = user.name;
                cb.Visible = true;
                cb.Checked = false;
                cb.Text = user.name;
                index++;
            }
            _suppressEvents = false;
        }
        private void PopulateDefs()
        {
            _suppressEvents = true;
            BindingList<listsCategory> newlist = new BindingList<listsCategory>
            {
                new listsCategory()
                {
                    name = "other"
                }
            };
            foreach (listsCategory cat in AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.categories)
            {
                newlist.Add(cat);
            }
            comboBox1.DataSource = newlist;
            comboBox4.DataSource = AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.tags;
            List<object> usagelist = new List<object>();
            usagelist.AddRange(AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.usageflags);
            usagelist.AddRange(AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionuserConfig.Data.usageflags);

            comboBox2.DataSource = usagelist;
            if (comboBox2.Items.Count == 0)
                usageCard.Visible = false;
            else
                usageCard.Visible = true;
            _suppressEvents = false;
        }
        private void PopulateCounts()
        {
            if (typeNomCountNUD.Visible = NomCountCB.Checked = _currentdata.NominalSpecified)
                typeNomCountNUD.Value = (decimal)(_currentdata.Nominal ?? 0);
            if (typeMinCountNUD.Visible = MinCountCB.Checked = _currentdata.MinSpecified)
                typeMinCountNUD.Value = (decimal)(_currentdata.Min ?? 0);
            typeLifetimeNUD.Visible = true;
            typeLifetimeNUD.Value = (decimal)(_currentdata.Lifetime ?? 0);
            if (typeRestockNUD.Visible = RestockCB.Checked = _currentdata.RestockSpecified)
                typeRestockNUD.Value = (decimal)(_currentdata.Restock ?? 0);
            if (typeQuantMINNUD.Visible = QuanMinCB.Checked = _currentdata.QuantMinSpecified)
                typeQuantMINNUD.Value = (decimal)(_currentdata.QuantMin ?? 0);
            if (typeQuantMAXNUD.Visible = QuanMaxCB.Checked = _currentdata.QuantMaxSpecified)
                typeQuantMAXNUD.Value = (decimal)(_currentdata.QuantMax ?? 0);
            if (typeCostNUD.Visible = costCB.Checked = _currentdata.CostSpecified)
                    typeCostNUD.Value = (decimal)(_currentdata.Cost ?? 0);
        }
        private void populateUsage()
        {
            listBox1.DisplayMember = "Name";
            listBox1.ValueMember = "Value";
            if (_currentdata.Usages != null)
            {



                listBox1.DataSource = _currentdata.Usages;
            }
        }
        private void PopulateFlags()
        {
            if (_currentdata.Flags != null)
            {
                checkBox1.Checked = _currentdata.Flags.count_in_cargo == 1 ? true : false;
                checkBox2.Checked = _currentdata.Flags.count_in_hoarder == 1 ? true : false;
                checkBox3.Checked = _currentdata.Flags.count_in_map == 1 ? true : false;
                checkBox4.Checked = _currentdata.Flags.count_in_player == 1 ? true : false;
                checkBox5.Checked = _currentdata.Flags.crafted == 1 ? true : false;
                checkBox6.Checked = _currentdata.Flags.deloot == 1 ? true : false;
            }
            else
            {
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
                checkBox5.Checked = false;
                checkBox6.Checked = false;
            }
        }
        private void PopulateTags()
        {
            listBox2.DisplayMember = "Name";
            listBox2.ValueMember = "Value";
            listBox2.DataSource = _currentdata.Tags;
        }
        private void NomCountCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {
                typeNomCountNUD.Visible = typeentry.NominalSpecified = NomCountCB.Checked;
                typeNomCountNUD.Value = 0;
                typeentry.Nominal = (int)typeNomCountNUD.Value;
            }
            
        }
        private void typeNomCountNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {
                if (typeentry.NominalSpecified)
                {
                    typeentry.Nominal = (int)typeNomCountNUD.Value;
                }
            }
            
        }
        private void MinCountCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeMinCountNUD.Visible = typeentry.MinSpecified = MinCountCB.Checked;
                typeMinCountNUD.Value = 0;
                typeentry.Min = (int)typeMinCountNUD.Value;
            }
            
        }
        private void typeMinCountNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {
                if (typeentry.MinSpecified)
                {
                    typeentry.Min = (int)typeMinCountNUD.Value;
                }
            }
            
        }
        private void typeLifetimeNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeentry.Lifetime = (int)typeLifetimeNUD.Value;
            }
            
        }
        private void RestockCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeRestockNUD.Visible = typeentry.RestockSpecified = RestockCB.Checked;
                typeRestockNUD.Value = 0;
                typeentry.Restock = (int)typeRestockNUD.Value;
            }
            
        }
        private void typeRestockNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                if (typeentry.RestockSpecified)
                {
                    typeentry.Restock = (int)typeRestockNUD.Value;
                }
            }
            
        }
        private void QuanMinCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeQuantMINNUD.Visible = typeentry.QuantMinSpecified = QuanMinCB.Checked;
                typeQuantMINNUD.Value = 0;
                typeentry.QuantMin = (int)typeQuantMINNUD.Value;
            }
            
        }
        private void typeQuantMINNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                if (typeentry.QuantMinSpecified)
                {
                    typeentry.QuantMin = (int)typeQuantMINNUD.Value;
                }
            }
            
        }
        private void QuanMaxCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeQuantMAXNUD.Visible = typeentry.QuantMaxSpecified = QuanMaxCB.Checked;
                typeQuantMAXNUD.Value = 0;
                typeentry.QuantMax = (int)typeQuantMAXNUD.Value;
            }
            
        }
        private void typeQuantMAXNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                if (typeentry.QuantMaxSpecified)
                {
                    typeentry.QuantMax = (int)typeQuantMAXNUD.Value;
                }
            }
            
        }
        private void costCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeCostNUD.Visible = typeentry.CostSpecified = costCB.Checked;
                typeCostNUD.Value = 0;
                typeentry.Cost = (int)typeCostNUD.Value;
            }
            
        }
        private void typeCostNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {

                if (typeentry.CostSpecified)
                {
                    typeentry.Cost = (int)typeCostNUD.Value;
                }
            }
            
        }
        private void TierCheckBoxchanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            CheckBox cb = sender as CheckBox;
            string tier = cb.Tag.ToString();
            foreach (TypeEntry typeentry in _entries)
            {

                if (cb.Checked)
                {
                    typeentry.AddTier(tier);
                }
                else
                    typeentry.RemoveTier(tier);
            }
            _suppressEvents = true;
            PopulateTiers();
            _suppressEvents = false;
            
        }
        private void UserdefiniedTiersChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            CheckBox cb = sender as CheckBox;
            string tier = cb.Tag.ToString();
            foreach (TypeEntry typeentry in _entries)
            {

                if (cb.Checked)
                {
                    if (typeentry.Values != null)
                    {
                        typeentry.RemoveTiers();
                    }
                    typeentry.AddUserTier(tier);
                }
                else
                    typeentry.RemoveUserTier(tier);
            }
            _suppressEvents = true;
            PopulateTiers();
            _suppressEvents = false;
            
        }
        private void Button28_Click(object sender, EventArgs e)
        {
            foreach (TypeEntry typeentry in _entries)
            {

                typeentry.RemoveTiers();
            }
            _suppressEvents = true;
            PopulateTiers();
            _suppressEvents = false;
            
        }
        private void checkBox117_CheckedChanged(object sender, EventArgs e)
        {
            switch (checkBox117.Checked)
            {
                case true:
                    comboBox2.DataSource = AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionuserConfig.Data.usageflags;
                    if (comboBox2.Items.Count == 0)
                        usageCard.Visible = false;
                    else
                        usageCard.Visible = true;
                    break;
                case false:
                    List<object> usagelist = new List<object>();
                    usagelist.AddRange(AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionConfig.Data.usageflags);
                    usagelist.AddRange(AppServices.GetRequired<EconomyManager>().cfglimitsdefinitionuserConfig.Data.usageflags);

                    comboBox2.DataSource = usagelist;
                    if (comboBox2.Items.Count == 0)
                        usageCard.Visible = false;
                    else
                        usageCard.Visible = true;
                    break;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem is listsUsage u)
            {
                foreach (TypeEntry typeentry in _entries)
                {
    
                    typeentry.AddNewUsage(u);
                }
            }
            if (comboBox2.SelectedItem is user_listsUser uu)
            {
                foreach (TypeEntry typeentry in _entries)
                {
    
                    typeentry.AddNewUserUsage(uu);

                }
            }
            
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is not Usage u)
                return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeentry.RemoveUsage(u);
            }
            
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox4.SelectedItem is not listsTag t)
                return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeentry.AddNewTag(t);
            }
            
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem is not Tag t)
                return;
            foreach (TypeEntry typeentry in _entries)
            {

                typeentry.RemoveTag(t);
            }
            
        }
        private void flags_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            foreach (TypeEntry typeentry in _entries)
            {
                // An item with no <flags> line gets one (all 0) when a flag is first ticked
                typeentry.Flags ??= new Flags();
                CheckBox cb = sender as CheckBox;
                switch (cb.Name)
                {
                    case "checkBox1":
                        typeentry.Flags.count_in_cargo = checkBox1.Checked == true ? 1 : 0;
                        break;
                    case "checkBox2":
                        typeentry.Flags.count_in_hoarder = checkBox2.Checked == true ? 1 : 0;
                        break;
                    case "checkBox3":
                        typeentry.Flags.count_in_map = checkBox3.Checked == true ? 1 : 0;
                        break;
                    case "checkBox4":
                        typeentry.Flags.count_in_player = checkBox4.Checked == true ? 1 : 0;
                        break;
                    case "checkBox5":
                        typeentry.Flags.crafted = checkBox5.Checked == true ? 1 : 0;
                        break;
                    case "checkBox6":
                        typeentry.Flags.deloot = checkBox6.Checked == true ? 1 : 0;
                        break;
                }
            }
            
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;

            listsCategory c = comboBox1.SelectedItem as listsCategory;

            TreeNode _lastNode = null; // ensure default value

            foreach (TreeNode tn in _nodes.ToList()) // Avoid modifying collection during iteration
            {
                _lastNode = tn;
                TypeEntry typeentry = tn.Tag as TypeEntry;
                typeentry.ChangeCategory(c);

                // Save expanded state for the moving node
                bool wasExpanded = tn.IsExpanded;

                // Find the top-level category container
                TreeNode root = tn.Parent?.Parent;
                if (root == null) continue; // safety

                // Save expanded state for the root
                bool rootExpanded = root.IsExpanded;

                // Find or create the target category node
                TreeNode categoryNode = root.Nodes
                    .Cast<TreeNode>()
                    .FirstOrDefault(n => n.Text == c.name);

                if (categoryNode == null)
                {
                    categoryNode = new TreeNode(c.name);
                    root.Nodes.Add(categoryNode);
                }

                // Save expanded state of category node
                bool categoryExpanded = categoryNode.IsExpanded;

                // Remove and re-add to new category in alphabetical order
                TreeNode tnparent = tn.Parent;
                tn.Remove();
                if (tnparent.Nodes.Count == 0)
                {
                    tnparent.Remove();
                }
                int insertIndex = 0;
                while (insertIndex < categoryNode.Nodes.Count &&
                       string.Compare(categoryNode.Nodes[insertIndex].Text, tn.Text, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    insertIndex++;
                }
                categoryNode.Nodes.Insert(insertIndex, tn);
            }
            
            if (_lastNode != null && _lastNode.TreeView != null)
            {
                _lastNode.TreeView.SelectedNode = _lastNode;
                _lastNode.EnsureVisible();
                _lastNode.TreeView.Focus();
            }
        }
    }
}
