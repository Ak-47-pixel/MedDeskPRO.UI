using System.Drawing;
using System.Drawing.Printing;
using MedDeskPRO.Models;

namespace MedDeskPRO.UI
{
    public interface IOrdonnancePrintService
    {
        PrintDocument CreatePrintDocument(OrdonnanceApercuDto apercu);
    }
}