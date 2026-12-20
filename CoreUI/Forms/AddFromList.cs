using Day2eEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Day2eEditor
{
    public partial class AddFromList : Day2eEditor.DarkDialog
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TitleLable
        {
            set
            {
                Text = value;
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> GetSelected
        {
            get 
            {

                List<string> selectedTexts = new List<string>();

                foreach (var item in listBox1.SelectedItems)
                {
                    selectedTexts.Add(item.ToString());
                }

                return selectedTexts;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> List
        {
            set
            {
                listBox1.DataSource = value;
            }
        }

        public AddFromList()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Binding the list selects its first item; start with nothing picked so OK only adds what was chosen
            listBox1.ClearSelected();
        }
        #region ListBox Drawing
        private void listBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            ListBox lb = sender as ListBox;
            e.DrawBackground();
            Brush myBrush = Brushes.White;
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                e.Graphics.FillRectangle(DarkTheme.SelectionBrush, e.Bounds);
            }
            else
            {
                myBrush = Brushes.White;
                e.Graphics.FillRectangle(new SolidBrush(((Control)sender).BackColor), e.Bounds);
            }
            e.Graphics.DrawString(lb.Items[e.Index].ToString(), e.Font, myBrush, e.Bounds);
            e.DrawFocusRectangle();
        }
        #endregion
    }
}
