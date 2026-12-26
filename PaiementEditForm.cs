using System;
using System.Linq;
using System.Windows.Forms;
using MedDeskPRO.Domain.Enums;
using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;

namespace MedDeskPRO.UI
{
    public sealed partial class PaiementEditForm : Form
    {
        private readonly IPaiementAppService paiementAppService;
        private readonly IFactureActeAppService factureActeAppService;

        private int currentPatientId;
        private int currentActeId;
        private decimal currentReste;

        public PaiementEditForm(
            IPaiementAppService paiementAppService,
            IFactureActeAppService factureActeAppService)
        {
            this.paiementAppService = paiementAppService ?? throw new ArgumentNullException(nameof(paiementAppService));
            this.factureActeAppService = factureActeAppService ?? throw new ArgumentNullException(nameof(factureActeAppService));

            InitializeComponent();
            InitialiserModesPaiement();

            dtpDatePaiement.Value = DateTime.Today;
            nudMontant.DecimalPlaces = 2;
            nudMontant.Minimum = 0.01m;
            nudMontant.Maximum = 100000000m;
            nudMontant.TextAlign = HorizontalAlignment.Right;
        }

        public void ChargerActe(int acteId)
        {
            try
            {
                var dto = factureActeAppService.ObtenirParId(acteId);
                if (dto == null)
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

                currentActeId = dto.Id;
                currentPatientId = dto.PatientId;
                currentReste = dto.Reste;

                txtActeId.Text = dto.Id.ToString();
                txtPatientId.Text = dto.PatientId.ToString();
                txtPatientNom.Text = dto.PatientNom ?? string.Empty;
                txtTypeSoins.Text = dto.TypedeSoins ?? string.Empty;
                txtCoutActe.Text = dto.Cout.ToString("N2");
                txtTotalPaye.Text = dto.TotalPaye.ToString("N2");
                txtReste.Text = dto.Reste.ToString("N2");

                if (dto.Reste > 0m)
                {
                    nudMontant.Maximum = dto.Reste;
                    nudMontant.Value = dto.Reste;
                    nudMontant.Enabled = true;
                    btnSave.Enabled = true;
                }
                else
                {
                    nudMontant.Value = nudMontant.Minimum;
                    nudMontant.Enabled = false;
                    btnSave.Enabled = false;

                    MessageBox.Show(
                        this,
                        "Cet acte est déjà totalement réglé.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                Text = $"Nouveau paiement - Acte #{dto.Id}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Erreur lors du chargement de l'acte : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void InitialiserModesPaiement()
        {
            cmbModePaiement.DataSource = Enum
                .GetValues(typeof(ModePaiement))
                .Cast<ModePaiement>()
                .ToList();

            cmbModePaiement.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void BtnSaveClick(object sender, EventArgs e)
        {
            try
            {
                if (currentPatientId <= 0)
                {
                    MessageBox.Show(
                        this,
                        "Patient invalide.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (currentActeId <= 0)
                {
                    MessageBox.Show(
                        this,
                        "Acte invalide.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (nudMontant.Value <= 0m)
                {
                    MessageBox.Show(
                        this,
                        "Le montant doit être supérieur à zéro.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (currentReste > 0m && nudMontant.Value > currentReste)
                {
                    MessageBox.Show(
                        this,
                        "Le montant dépasse le reste à payer.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (dtpDatePaiement.Value.Date > DateTime.Today.AddDays(1))
                {
                    MessageBox.Show(
                        this,
                        "La date de paiement ne peut pas être trop éloignée dans le futur.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (cmbModePaiement.SelectedItem == null)
                {
                    MessageBox.Show(
                        this,
                        "Le mode de paiement est obligatoire.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var dto = new PaiementInActeCreateDto
                {
                    PatientId = currentPatientId,
                    ActeId = currentActeId,
                    Montant = nudMontant.Value,
                    ModePaiement = (ModePaiement)cmbModePaiement.SelectedItem,
                    DatePaiement = dtpDatePaiement.Value.Date,
                    Commentaire = txtCommentaire.Text?.Trim()
                };

                paiementAppService.EnregistrerPaiement(dto);

                MessageBox.Show(
                    this,
                    "Paiement enregistré avec succès.",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Erreur de validation",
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
                    "Erreur lors de l'enregistrement du paiement : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnCancelClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}