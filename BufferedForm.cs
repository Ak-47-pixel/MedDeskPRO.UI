using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public class BufferedForm : Form
    {
        public BufferedForm()
        {
            this.SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            this.UpdateStyles();
        }
    }
}