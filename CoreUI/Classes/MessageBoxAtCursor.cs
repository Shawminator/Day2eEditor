using System.Windows.Forms;

namespace Day2eEditor
{
    public class MessageBoxAtCursor
    {
        // Caption first, the way every caller passes it
        public static DialogResult Show(string caption, string text)
        {
            return DarkMessageBox.ShowAt(Cursor.Position, text, caption);
        }
    }
}
