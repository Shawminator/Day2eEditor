using Day2eEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// Lists every item in the Universal Attachment dump that has magazines or attachments,
    /// grouped by parent class, so the user can pick which ones become defined items.
    /// World objects, vehicles, deployed tents, placing ghosts and AI start unticked.
    /// </summary>
    public partial class CapareDefinedItemCreateAllForm : Form
    {
        private FormController controller;
        private bool _updatingChecks = false;

        /// <summary>
        /// Parent classes that are not loot. An item is unticked when its parent, or any
        /// parent further up the chain that is also in the dump, is one of these.
        /// </summary>
        private static readonly HashSet<string> ExcludedParents = new(StringComparer.OrdinalIgnoreCase)
        {
            // Buildings and other world objects
            "HouseNoDestruct", "HouseDestructible", "PowerGeneratorStatic", "Capare_SignalReceiver",
            "BarrelHoles_ColorBase", "FireplaceBase", "FireplaceIndoor", "OvenIndoor", "Capare_Fireplace",
            "BaseBuildingBase", "TerritoryFlag", "Container_Base", "DigitalCodeLock",
            // Vehicles
            "Car", "CarScript", "CivilianSedan", "Hatchback_02", "OffroadHatchback", "Offroad_02", "Sedan_02",
            "Truck_01_Base", "Truck_01_Cargo", "Truck_01_Chassis", "Truck_01_Covered",
            "Boat_01_ColorBase", "Motorbike", "Motorbike_01_ColorBase", "Motorbike_02_ColorBase",
            // Deployed tents
            "TentBase",
            // AI
            "ZombieFemaleBase", "ZombieMaleBase", "DayZInfected", "SurvivorBase"
        };

        /// <summary>
        /// Single classes that are not loot: placed objects and dev/test items
        /// </summary>
        private static readonly HashSet<string> ExcludedItems = new(StringComparer.OrdinalIgnoreCase)
        {
            "GardenPlot", "GardenPlotGreenhouse", "GardenPlotPolytunnel",
            "Torch_Video", "Raycaster", "AliceBag_NearBubble", "AliceBag_FarBubble"
        };

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UniversalAttachmentDump Dump { get; set; }

        /// <summary>
        /// Ticked items, filled when OK is pressed
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<DumpItem> SelectedItems { get; private set; } = new();

        public CapareDefinedItemCreateAllForm()
        {
            InitializeComponent();
            controller = new FormController(
                this,
                panel1,
                null,
                TitleLabel,
                null,
                CloseButton,
                null
            );
        }

        /// <summary>
        /// True when the item has at least one magazine or one slot with something to fit,
        /// otherwise a defined item for it would be empty
        /// </summary>
        public static bool HasAttachments(DumpItem item)
        {
            return item.magazines?.Count > 0 || item.attachmentSlots?.Any(x => x.compatibleItems?.Count > 0) == true;
        }
        private static bool IsExcluded(DumpItem item, Dictionary<string, string> parents)
        {
            if (item.name.StartsWith("Land_", StringComparison.OrdinalIgnoreCase) ||
                item.name.EndsWith("Placing", StringComparison.OrdinalIgnoreCase) ||
                ExcludedItems.Contains(item.name) || ExcludedParents.Contains(item.name))
                return true;

            // Walk up the parents that are in the dump, guarding against loops
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string? parent = item.parentClass;
            while (!string.IsNullOrEmpty(parent) && seen.Add(parent))
            {
                if (ExcludedParents.Contains(parent))
                    return true;
                parent = parents.GetValueOrDefault(parent);
            }
            return false;
        }

        private void CapareDefinedItemCreateAllForm_Load(object sender, EventArgs e)
        {
            var parents = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DumpItem item in Dump.Items)
                parents.TryAdd(item.name, item.parentClass);

            var groups = Dump.Items
                .Where(HasAttachments)
                .GroupBy(x => string.IsNullOrEmpty(x.parentClass) ? "(no parent)" : x.parentClass)
                // Weapons first, then everything else, alphabetically inside each
                .OrderBy(g => g.First().configRoot == "CfgWeapons" ? 0 : 1)
                .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase);

            _updatingChecks = true;
            treeView1.BeginUpdate();
            foreach (var group in groups)
            {
                TreeNode groupTN = new TreeNode($"{group.Key} ({group.Count()})") { Tag = group.Key };
                foreach (DumpItem item in group.OrderBy(x => x.name, StringComparer.OrdinalIgnoreCase))
                {
                    groupTN.Nodes.Add(new TreeNode(item.name) { Tag = item, Checked = !IsExcluded(item, parents) });
                }
                groupTN.Checked = groupTN.Nodes.Cast<TreeNode>().Any(n => n.Checked);
                treeView1.Nodes.Add(groupTN);
            }
            treeView1.EndUpdate();
            _updatingChecks = false;
            UpdateTitle();
        }
        private void UpdateTitle()
        {
            int total = 0, ticked = 0;
            foreach (TreeNode group in treeView1.Nodes)
            {
                foreach (TreeNode item in group.Nodes)
                {
                    total++;
                    if (item.Checked) ticked++;
                }
            }
            TitleLabel.Text = $"Create Defined Items From Universal Attachments : {ticked} of {total} ticked";
        }
        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (_updatingChecks)
                return;

            _updatingChecks = true;
            try
            {
                // Group nodes toggle all their items, items re-check their group
                foreach (TreeNode child in e.Node.Nodes)
                    child.Checked = e.Node.Checked;

                if (e.Node.Parent != null)
                    e.Node.Parent.Checked = e.Node.Parent.Nodes.Cast<TreeNode>().Any(n => n.Checked);
            }
            finally
            {
                _updatingChecks = false;
            }
            UpdateTitle();
        }
        private void OKButton_Click(object sender, EventArgs e)
        {
            SelectedItems = treeView1.Nodes.Cast<TreeNode>()
                .SelectMany(g => g.Nodes.Cast<TreeNode>())
                .Where(n => n.Checked)
                .Select(n => (DumpItem)n.Tag)
                .ToList();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
