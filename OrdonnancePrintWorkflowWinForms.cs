using System;
using System.Windows.Forms;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.Services.Applica.Ordonnances.Services;

namespace MedDeskPRO.UI
{
    public sealed class OrdonnancePrintWorkflowWinForms : IOrdonnancePrintWorkflow
    {
        private readonly IOrdonnancePrintPreparationService preparationService;
        private readonly IOrdonnancePrintService printService;

        public OrdonnancePrintWorkflowWinForms(
            IOrdonnancePrintPreparationService preparationService,
            IOrdonnancePrintService printService)
        {
            this.preparationService = preparationService ?? throw new ArgumentNullException(nameof(preparationService));
            this.printService = printService ?? throw new ArgumentNullException(nameof(printService));
        }

        public void AfficherApercu(IWin32Window owner, int ordonnanceId)
        {
            var apercu = preparationService.PreparerApercu(ordonnanceId);

            using (var document = printService.CreatePrintDocument(apercu))
            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = document;
                preview.WindowState = FormWindowState.Maximized;
                preview.ShowIcon = false;
                preview.ShowDialog(owner);
            }
        }

        public void AfficherApercuEtConfirmer(IWin32Window owner, int ordonnanceId)
        {
            AfficherApercu(owner, ordonnanceId);
            preparationService.ConfirmerImpression(ordonnanceId);
        }
    }
}