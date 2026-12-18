using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EconomyPlugin
{
    /// <summary>
    /// cfgbunkerbroadcast.json (Nasdara DLC): tree nodes, panels, right-click menus and map placement of the bunker proxies
    /// </summary>
    public partial class EconomyForm
    {
        private const string BunkerProxiesTag = "BunkerBroadcastProxies";

        private ContextMenuStrip _bunkerBroadcastCM;
        private ToolStripMenuItem _createBunkerBroadcastMenuItem;
        private ToolStripMenuItem _addBunkerProxyMenuItem;
        private ToolStripMenuItem _removeBunkerProxyMenuItem;

        private BunkerBroadcastProxy _selectedBunkerProxy;
        public bool BunkerProxyCopy = false;

        // Called once from the constructor, after the handler dictionaries have been built
        private void InitializeBunkerBroadcast()
        {
            _bunkerBroadcastCM = new ContextMenuStrip
            {
                BackColor = Color.FromArgb(60, 63, 65),
                ShowImageMargin = false
            };
            _createBunkerBroadcastMenuItem = CreateBunkerMenuItem("Create cfgbunkerbroadcast.json", createBunkerBroadcastMenuItem_Click);
            _addBunkerProxyMenuItem = CreateBunkerMenuItem("Add New Bunker Proxy", addBunkerProxyMenuItem_Click);
            _removeBunkerProxyMenuItem = CreateBunkerMenuItem("Remove Bunker Proxy", removeBunkerProxyMenuItem_Click);

            _typeHandlers[typeof(BunkerBroadcastSettings)] = (node, selected) =>
                ShowHandler<IUIHandler>(new cfgbunkerbroadcastSettingsControl(), typeof(cfgbunkerbroadcastConfig), node.Tag as BunkerBroadcastSettings, selected);
            _typeHandlers[typeof(BunkerBroadcastSchedulerSettings)] = (node, selected) =>
                ShowHandler<IUIHandler>(new cfgbunkerbroadcastSchedulerControl(), typeof(cfgbunkerbroadcastConfig), node.Tag as BunkerBroadcastSchedulerSettings, selected);
            _typeHandlers[typeof(BunkerBroadcastPlaybackSettings)] = (node, selected) =>
                ShowHandler<IUIHandler>(new cfgbunkerbroadcastPlaybackControl(), typeof(cfgbunkerbroadcastConfig), node.Tag as BunkerBroadcastPlaybackSettings, selected);
            _typeHandlers[typeof(BunkerBroadcastProxy)] = (node, selected) =>
            {
                var proxy = node.Tag as BunkerBroadcastProxy;
                var control = new cfgbunkerbroadcastProxyControl();
                control.PositionChanged += _ => RedrawBunkerProxies();
                _mapOverlayPanel.Visible = true;
                ShowHandler<IUIHandler>(control, typeof(cfgbunkerbroadcastConfig), proxy, selected);
                SetupBunkerProxyMap(proxy);
                _mapControl.EnsureVisible(new PointF(proxy.position.X, proxy.position.Z));
            };
            _stringHandlers[BunkerProxiesTag] = (node, selected) =>
            {
                _mapOverlayPanel.Visible = true;
                ShowHandler<IUIHandler>(null, null, null, selected);
                SetupBunkerProxyMap(null);
            };

            _typeContextMenus[typeof(BunkerBroadcastProxy)] = node => ShowBunkerMenu(_removeBunkerProxyMenuItem);
            _stringContextMenus[BunkerProxiesTag] = node => ShowBunkerMenu(_addBunkerProxyMenuItem);
            _stringContextMenus["GameplayCategory"] = node =>
            {
                if (_economyManager.cfgbunkerbroadcastConfig == null)
                    ShowBunkerMenu(_createBunkerBroadcastMenuItem);
            };
        }
        private static ToolStripMenuItem CreateBunkerMenuItem(string text, EventHandler onClick)
        {
            var item = new ToolStripMenuItem(text) { ForeColor = SystemColors.Control };
            item.Click += onClick;
            return item;
        }
        private void ShowBunkerMenu(ToolStripMenuItem item)
        {
            _bunkerBroadcastCM.Items.Clear();
            _bunkerBroadcastCM.Items.Add(item);
            _bunkerBroadcastCM.Show(Cursor.Position);
        }

        // ---------------------------------------------------------------- tree
        private TreeNode CreatecfgbunkerbroadcastNodes(cfgbunkerbroadcastConfig config)
        {
            var root = new TreeNode(config.FileName) { Tag = config };
            if (config.Data == null)
                return root;

            root.Nodes.Add(new TreeNode("Bunker Settings") { Tag = config.Data.bunkerSettings });
            root.Nodes.Add(new TreeNode("Scheduler Settings") { Tag = config.Data.schedulerSettings });
            root.Nodes.Add(new TreeNode("Playback Settings") { Tag = config.Data.playbackSettings });

            var proxiesNode = new TreeNode("Proxies") { Tag = BunkerProxiesTag };
            for (int i = 0; i < config.Data.proxies.Count; i++)
                proxiesNode.Nodes.Add(CreateBunkerProxyNode(i, config.Data.proxies[i]));
            root.Nodes.Add(proxiesNode);

            return root;
        }
        private static TreeNode CreateBunkerProxyNode(int index, BunkerBroadcastProxy proxy)
        {
            return new TreeNode(cfgbunkerbroadcastProxyControl.ProxyNodeText(index, proxy)) { Tag = proxy };
        }
        private TreeNode GetBunkerProxiesNode()
        {
            if (currentTreeNode == null) return null;
            if (currentTreeNode.Tag is string s && s == BunkerProxiesTag) return currentTreeNode;
            if (currentTreeNode.Tag is BunkerBroadcastProxy) return currentTreeNode.Parent;
            return null;
        }
        private static void RenumberBunkerProxyNodes(TreeNode proxiesNode)
        {
            foreach (TreeNode child in proxiesNode.Nodes)
                if (child.Tag is BunkerBroadcastProxy proxy)
                    child.Text = cfgbunkerbroadcastProxyControl.ProxyNodeText(child.Index, proxy);
        }

        // ---------------------------------------------------------------- right-click actions
        private void createBunkerBroadcastMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode gameplayNode = currentTreeNode;
            var config = _economyManager.CreateBunkerBroadcastConfig();
            if (config?.Data == null)
                return;

            TreeNode node = CreatecfgbunkerbroadcastNodes(config);
            gameplayNode.Nodes.Add(node);
            EconomyTV.SelectedNode = node;

            if (_economyManager.CFGGameplayConfig?.Data?.WorldsData?.bunkerBroadcastEnabled != true)
                MessageBox.Show("cfgbunkerbroadcast.json has been created with the game's default settings.\n\n" +
                    "The game only reads it when \"bunkerBroadcastEnabled\" is ticked in cfggameplay.json > WorldsData.",
                    "Bunker Broadcast", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void addBunkerProxyMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode proxiesNode = GetBunkerProxiesNode();
            if (proxiesNode == null) return;

            float middle = _projectManager.CurrentProject.MapSize / 2f;
            AddBunkerProxy(proxiesNode, new PointF(middle, middle));
        }
        private void removeBunkerProxyMenuItem_Click(object sender, EventArgs e)
        {
            RemoveSelectedBunkerProxy();
        }
        private void AddBunkerProxy(TreeNode proxiesNode, PointF mapPos)
        {
            var proxy = new BunkerBroadcastProxy { position = new Vec3(mapPos.X, GetBunkerGroundHeight(mapPos), mapPos.Y) };
            _economyManager.cfgbunkerbroadcastConfig.Data.proxies.Add(proxy);

            TreeNode node = CreateBunkerProxyNode(proxiesNode.Nodes.Count, proxy);
            proxiesNode.Nodes.Add(node);
            EconomyTV.SelectedNode = node;
        }
        private bool RemoveSelectedBunkerProxy()
        {
            if (currentTreeNode?.Tag is not BunkerBroadcastProxy proxy)
                return false;

            TreeNode proxiesNode = currentTreeNode.Parent;
            _economyManager.cfgbunkerbroadcastConfig.Data.proxies.Remove(proxy);
            currentTreeNode.Remove();
            RenumberBunkerProxyNodes(proxiesNode);
            return true;
        }
        // Proxies are real 3D positions, so use the terrain height when the map's .xyz height data is available
        private float GetBunkerGroundHeight(PointF mapPos)
        {
            return MapData?.FileExists == true ? MapData.gethieght(mapPos.X, mapPos.Y) : 0f;
        }

        // ---------------------------------------------------------------- map
        // Toolbar hooks: button5 toggles click-to-place, button6 deletes. Return true when handled.
        private bool ToggleBunkerProxyPlacement()
        {
            if (currentTreeNode?.Tag is not BunkerBroadcastProxy && GetBunkerProxiesNode() == null)
                return false;

            BunkerProxyCopy = !BunkerProxyCopy;
            _mapControl.Cursor = BunkerProxyCopy ? Cursors.Cross : Cursors.Hand;
            button5.BackColor = BunkerProxyCopy ? Color.LimeGreen : Color.FromArgb(60, 63, 65);
            return true;
        }
        private void ResetBunkerProxyMap()
        {
            _mapControl.MapDoubleClicked -= MapControl_BunkerProxyDoubleclicked;
            _mapControl.MapsingleClicked -= MapControl_BunkerProxySingleclicked;
            _selectedBunkerProxy = null;
        }
        private void SetupBunkerProxyMap(BunkerBroadcastProxy selected)
        {
            SetupMap(() =>
            {
                _selectedBunkerProxy = selected;
                _mapControl.MapsingleClicked += MapControl_BunkerProxySingleclicked;
                _mapControl.MapDoubleClicked += MapControl_BunkerProxyDoubleclicked;
                DrawBunkerProxies();
            });
        }
        private void RedrawBunkerProxies()
        {
            _mapControl.ClearDrawables();
            DrawBunkerProxies();
        }
        private void DrawBunkerProxies()
        {
            TogglePlacementMode(BunkerProxyCopy);
            var proxies = _economyManager.cfgbunkerbroadcastConfig?.Data?.proxies;
            if (proxies == null)
                return;

            foreach (BunkerBroadcastProxy proxy in proxies)
            {
                if (proxy.position == null)
                    continue;
                bool isSelected = proxy == _selectedBunkerProxy;
                _mapControl.RegisterDrawable(new MarkerDrawable(new PointF(proxy.position.X, proxy.position.Z), _mapControl.MapSize)
                {
                    Color = isSelected ? Color.LimeGreen : Color.Red,
                    Radius = isSelected ? 8 : 6,
                    Scaleradius = false
                });
            }
        }
        private void MapControl_BunkerProxySingleclicked(object sender, MapClickEventArgs e)
        {
            TreeNode proxiesNode = GetBunkerProxiesNode();
            if (proxiesNode == null)
                return;

            if (BunkerProxyCopy)
            {
                AddBunkerProxy(proxiesNode, e.MapCoordinates);
                return;
            }

            // Select the proxy nearest the click, if it is close enough on screen
            PointF clickScreen = _mapControl.MapToScreen(e.MapCoordinates);
            TreeNode closest = null;
            double closestDistance = double.MaxValue;
            foreach (TreeNode child in proxiesNode.Nodes)
            {
                if (child.Tag is not BunkerBroadcastProxy proxy || proxy.position == null)
                    continue;
                PointF screen = _mapControl.MapToScreen(new PointF(proxy.position.X, proxy.position.Z));
                double dx = clickScreen.X - screen.X, dy = clickScreen.Y - screen.Y;
                double distance = Math.Sqrt(dx * dx + dy * dy);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = child;
                }
            }
            if (closest != null && closestDistance < 10.0)
                EconomyTV.SelectedNode = closest;
        }
        private void MapControl_BunkerProxyDoubleclicked(object sender, MapClickEventArgs e)
        {
            if (_selectedBunkerProxy == null || currentTreeNode?.Tag != _selectedBunkerProxy)
                return;

            _selectedBunkerProxy.position = new Vec3(e.MapCoordinates.X, GetBunkerGroundHeight(e.MapCoordinates), e.MapCoordinates.Y);
            currentTreeNode.Text = cfgbunkerbroadcastProxyControl.ProxyNodeText(currentTreeNode.Index, _selectedBunkerProxy);
            // Reload the panel so the X/Y/Z boxes show the new position
            ShowHandler<IUIHandler>(new cfgbunkerbroadcastProxyControl(), typeof(cfgbunkerbroadcastConfig), _selectedBunkerProxy, new List<TreeNode> { currentTreeNode });
            RedrawBunkerProxies();
        }
    }
}
