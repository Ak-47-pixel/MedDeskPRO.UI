using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public interface IFormFactory
    {
        TForm Create<TForm>() where TForm : Form;
    }
}
