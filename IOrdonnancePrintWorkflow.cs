using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public interface IOrdonnancePrintWorkflow
    {
        void AfficherApercu(IWin32Window owner, int ordonnanceId);
        void AfficherApercuEtConfirmer(IWin32Window owner, int ordonnanceId);
    }
}
