using Day2eEditor;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// Picks one class name from the economy types, for the small "..." buttons next to class name boxes
    /// </summary>
    public static class CapareTypePicker
    {
        /// <summary>Returns the picked class name, or null if the picker was cancelled or nothing was picked.</summary>
        public static string? PickOne()
        {
            using AddItemfromTypes form = new AddItemfromTypes
            {
                UseMultipleOfSameItem = false,
                UseOnlySingleItem = true
            };
            if (form.ShowDialog() != DialogResult.OK)
                return null;

            string? item = form.AddedTypes.FirstOrDefault();
            return string.IsNullOrEmpty(item) ? null : item;
        }
    }
}
