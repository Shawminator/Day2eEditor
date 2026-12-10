using Day2eEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace EconomyPlugin
{
    /// <summary>
    /// cfgbunkerbroadcast.json - schedulerSettings, including the time periods broadcasts run in
    /// </summary>
    public partial class cfgbunkerbroadcastSchedulerControl : UserControl, IUIHandler
    {
        private Type _parentType;
        private BunkerBroadcastSchedulerSettings _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public cfgbunkerbroadcastSchedulerControl()
        {
            InitializeComponent();
        }

        public Control GetControl() => this;

        public void LoadFromData(Type parentType, object data, List<TreeNode> selectedNodes)
        {
            _parentType = parentType;
            _data = data as BunkerBroadcastSchedulerSettings ?? throw new InvalidCastException();
            _nodes = selectedNodes;
            _data.periods ??= new BindingList<BunkerBroadcastPeriod>();

            _suppressEvents = true;

            batchLifetimeLengthNUD.Value = _data.batchLifetimeLength ?? 1;
            reportIntervalNUD.Value = _data.reportInterval ?? 1;
            RefreshPeriods(_data.periods.Count > 0 ? 0 : -1);

            _suppressEvents = false;
        }
        private BunkerBroadcastPeriod SelectedPeriod => periodsLB.SelectedItem as BunkerBroadcastPeriod;

        private void RefreshPeriods(int selectIndex)
        {
            bool suppress = _suppressEvents;
            _suppressEvents = true;
            periodsLB.Items.Clear();
            foreach (var period in _data.periods)
                periodsLB.Items.Add(period);
            periodsLB.SelectedIndex = Math.Min(selectIndex, periodsLB.Items.Count - 1);
            _suppressEvents = suppress;
            ShowSelectedPeriod();
        }
        private void ShowSelectedPeriod()
        {
            bool suppress = _suppressEvents;
            _suppressEvents = true;
            var period = SelectedPeriod;
            startTimeDTP.Enabled = endTimeDTP.Enabled = removePeriodButton.Enabled = period != null;
            if (period != null)
            {
                startTimeDTP.Value = ToDateTime(period.startTime);
                endTimeDTP.Value = ToDateTime(period.endTime);
            }
            _suppressEvents = suppress;
        }
        private static DateTime ToDateTime(string time)
        {
            if (!BunkerBroadcastPeriod.IsValidTime(time))
                return DateTime.Today;
            return DateTime.Today.AddHours(int.Parse(time[..2])).AddMinutes(int.Parse(time[2..]));
        }
        private static string ToTime(DateTime value) => BunkerBroadcastPeriod.ToTime(value.Hour, value.Minute);

        private void batchLifetimeLengthNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.batchLifetimeLength = (int)batchLifetimeLengthNUD.Value;
        }
        private void reportIntervalNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.reportInterval = (int)reportIntervalNUD.Value;
        }
        private void periodsLB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            ShowSelectedPeriod();
        }
        private void addPeriodButton_Click(object sender, EventArgs e)
        {
            _data.periods.Add(BunkerBroadcastPeriod.CreateDefault());
            RefreshPeriods(_data.periods.Count - 1);
        }
        private void removePeriodButton_Click(object sender, EventArgs e)
        {
            int index = periodsLB.SelectedIndex;
            if (index < 0) return;
            _data.periods.RemoveAt(index);
            RefreshPeriods(index);
        }
        private void startTimeDTP_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || SelectedPeriod == null) return;
            SelectedPeriod.startTime = ToTime(startTimeDTP.Value);
            RefreshPeriods(periodsLB.SelectedIndex);
        }
        private void endTimeDTP_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || SelectedPeriod == null) return;
            SelectedPeriod.endTime = ToTime(endTimeDTP.Value);
            RefreshPeriods(periodsLB.SelectedIndex);
        }
    }
}
