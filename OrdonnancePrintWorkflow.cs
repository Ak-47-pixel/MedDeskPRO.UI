using System;
using System.Windows.Forms;
using MedDeskPRO.Services.Applica.Interfaces;


namespace MedDeskPRO.UI
{
    public sealed class OrdonnancePrintWorkflow : IOrdonnancePrintWorkflow
    {
        private readonly IOrdonnanceAppService ordonnanceAppService;
        private readonly IOrdonnancePrintService ordonnancePrintService;

        public OrdonnancePrintWorkflow(
            IOrdonnanceAppService ordonnanceAppService,
            IOrdonnancePrintService ordonnancePrintService)
        {
            this.ordonnanceAppService = ordonnanceAppService ?? throw new ArgumentNullException(nameof(ordonnanceAppService));
            this.ordonnancePrintService = ordonnancePrintService ?? throw new ArgumentNullException(nameof(ordonnancePrintService));
        }

        public void AfficherApercu(IWin32Window owner, int ordonnanceId)
        {
            var apercu = ordonnanceAppService.ObtenirApercuPourImpression(ordonnanceId);

            using (var document = ordonnancePrintService.CreatePrintDocument(apercu))
            using (var previewDialog = new PrintPreviewDialog())
            {
                previewDialog.Document = document;
                previewDialog.WindowState = FormWindowState.Maximized;
                previewDialog.ShowIcon = false;
                previewDialog.ShowDialog(owner);
            }
        }

        public void AfficherApercuEtConfirmer(IWin32Window owner, int ordonnanceId)
        {
            AfficherApercu(owner, ordonnanceId);
            ordonnanceAppService.MarquerCommeImprimee(ordonnanceId);
        }
    }
}