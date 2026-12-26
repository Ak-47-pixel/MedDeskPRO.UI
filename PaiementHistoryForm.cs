using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;

namespace MedDeskPRO.UI
{
    public sealed partial class PaiementHistoryForm : Form
    {
        private readonly IPaiementAppService paiementAppService;
        private readonly IFactureActeAppService factureActeAppService;
        private readonly BindingList<PaiementInActeDto> bindingList;

        private int currentActeId;
        private FactureActeDetailDto currentActe;

        public PaiementHistoryForm(
            IPaiementAppService paiementAppService,
            IFactureActeAppService factureActeAppService)
        {
            this.paiementAppService = paiementAppService ?? throw new ArgumentNullException(nameof(paiementAppService));
            this.factureActeAppService = factureActeAppService ?? throw new ArgumentNullException(nameof(factureActeAppService));

            bindingList = new BindingList<PaiementInActeDto>();

            InitializeComponent();

            dgvPaiements.AutoGenerateColumns = false;
            dgvPaiements.DataSource = bindingList;

            btnSupprimer.Enabled = false;
        }

        public void ChargerActe(int acteId)
        {
            if (acteId <= 0)
                throw new ArgumentOutOfRangeException(nameof(acteId));

            currentActeId = acteId;
            ChargerDonnees();
        }

        private void ChargerDonnees()
        {
            try
            {
                currentActe = factureActeAppService.ObtenirParId(currentActeId);
                if (currentActe == null)
                {
                    MessageBox.Show(
                        this,
                        "Acte introuvable.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                txtActeId.Text = currentActe.Id.ToString();
                txtPatientNom.Text = currentActe.PatientNom ?? string.Empty;
                txtTypeSoins.Text = currentActe.TypedeSoins ?? string.Empty;
                txtCoutActe.Text = currentActe.Cout.ToString("N2");
                txtTotalPaye.Text = currentActe.TotalPaye.ToString("N2");
                txtReste.Text = currentActe.Reste.ToString("N2");

                Text = "Historique paiements - Acte #" + currentActe.Id;

                var paiements = paiementAppService
                    .RechercherPaiementsParActe(currentActeId)
                    .OrderByDescending(p => p.DatePaiement)
                    .ThenByDescending(p => p.Id)
                    .ToList();

                bindingList.Clear();
                foreach (var item in paiements)
                    bindingList.Add(item);

                if (bindingList.Count == 0)
                    lblCount.Text = "Aucun paiement";
                else
                    lblCount.Text = bindingList.Count + (bindingList.Count > 1 ? " paiements" : " paiement");

                MettreAJourEtatActions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Erreur lors du chargement de l'historique : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private PaiementInActeDto ObtenirSelection()
        {
            return dgvPaiements.CurrentRow != null
                ? dgvPaiements.CurrentRow.DataBoundItem as PaiementInActeDto
                : null;
        }

        private void MettreAJourEtatActions()
        {
            btnSupprimer.Enabled = ObtenirSelection() != null;
        }

        private void BtnActualiserClick(object sender, EventArgs e)
        {
            if (currentActeId > 0)
                ChargerDonnees();
        }

        private void BtnSupprimerClick(object sender, EventArgs e)
        {
            var selected = ObtenirSelection();
            if (selected == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un paiement.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                this,
                string.Format(
                    "Supprimer le paiement #{0} du {1} d'un montant de {2:N2} ?",
                    selected.Id,
                    selected.DateAffichage,
                    selected.Montant),
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                paiementAppService.SupprimerPaiement(selected.Id);
                ChargerDonnees();
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Erreur métier",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Erreur lors de la suppression du paiement : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnFermerClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void DgvPaiementsSelectionChanged(object sender, EventArgs e)
        {
            MettreAJourEtatActions();
        }
    }
}