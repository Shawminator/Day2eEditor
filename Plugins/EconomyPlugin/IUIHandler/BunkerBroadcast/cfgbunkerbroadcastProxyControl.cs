using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EconomyPlugin
{
    /// <summary>
    /// cfgbunkerbroadcast.json - one entry in proxies (a possible bunker broadcast location)
    /// </summary>
    public partial class cfgbunkerbroadcastProxyControl : UserControl, IUIHandler
    {
        public event Action<BunkerBroadcastProxy> PositionChanged;
        private Type _parentType;
        private BunkerBroadcastProxy _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public cfgbunkerbroadcastProxyControl()
        {
            InitializeComponent();
        }

        public Control GetControl() => this;

        public void LoadFromData(Type parentType, object data, List<TreeNode> selectedNodes)
        {
            _parentType = parentType;
            _data = data as BunkerBroadcastProxy ?? throw new InvalidCastException();
            _nodes = selectedNodes;
            _data.position ??= new Vec3(0f, 0f, 0f);

            _suppressEvents = true;

            posXNUD.Value = (decimal)_data.position.X;
            posYNUD.Value = (decimal)_data.position.Y;
            posZNUD.Value = (decimal)_data.position.Z;

            _suppressEvents = false;
        }
        private void OnPositionEdited()
        {
            if (_nodes?.Count > 0)
                _nodes[^1].Text = ProxyNodeText(_nodes[^1].Index, _data);
            PositionChanged?.Invoke(_data);
        }
        public static string ProxyNodeText(int index, BunkerBroadcastProxy proxy)
        {
            var p = proxy.position;
            return p == null
                ? $"Proxy {index + 1}"
                : string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Proxy {index + 1} ({p.X:0.##}, {p.Y:0.##}, {p.Z:0.##})");
        }
        private void posXNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.position.X = (float)posXNUD.Value;
            OnPositionEdited();
        }
        private void posYNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.position.Y = (float)posYNUD.Value;
            OnPositionEdited();
        }
        private void posZNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.position.Z = (float)posZNUD.Value;
            OnPositionEdited();
        }
    }
}
