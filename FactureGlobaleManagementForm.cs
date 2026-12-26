using MedDeskPRO.Domain.Enums;
using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.Services.Applica.AppServices;
using MedDeskPRO.Services.Applica.Search;
using MedDeskPRO.UI.Theming;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class FactureGlobaleManagementForm : Form
    {
        private readonly IFactureGlobaleAppService factureGlobaleAppService;
        private readonly IFactureActeAppService factureActeAppService;
        private readonly IPatientAppService patientAppService;
        private readonly FactureGlobalePrintRenderer printRenderer;

        private BindingList<FactureActeListItemDto> actesBinding;
        private FactureGlobaleDetailDto currentFactureDetails;
        private int currentPatientId;
        private bool isLoadingFacture;

        public FactureGlobaleManagementForm(
            IFactureGlobaleAppService factureGlobaleAppService,
            IFactureActeAppService factureActeAppService,
            IPatientAppService patientAppService)
        {
            this.factureGlobaleAppService = factureGlobaleAppService
                ?? throw new ArgumentNullException(nameof(factureGlobaleAppService));

            this.factureActeAppService = factureActeAppService
                ?? throw new ArgumentNullException(nameof(factureActeAppService));

            this.patientAppService = patientAppService
                ?? throw new ArgumentNullException(nameof(patientAppService));

            printRenderer = new FactureGlobalePrintRenderer();

            InitializeComponent();
            InitialiserBindings();
            AppliquerTheme();
            AppliquerStyleGrilleActes();
            InitialiserEtatInitial();

            this.EnableResponsiveScaling();
        }

        public void ChargerPourPatient(int patientId)
        {
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(patientId),
                    "L'identifiant du patient doit être strictement positif.");

            currentPatientId = patientId;

            ChargerEntetePatient(patientId);
            ChargerFactureUnique();
        }

        private void InitialiserBindings()
        {
            actesBinding = new BindingList<FactureActeListItemDto>();

            dgvActes.AutoGenerateColumns = false;
            dgvActes.DataSource = actesBinding;

            colActeDate.DataPropertyName = nameof(FactureActeListItemDto.DateActe);
            colActeDate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colActeLibelle.DataPropertyName = nameof(FactureActeListItemDto.TypedeSoins);
            colActeMedecin.DataPropertyName = nameof(FactureActeListItemDto.MedecinNom);

            colActeMontant.DataPropertyName = nameof(FactureActeListItemDto.CoutActe);
            colActeMontant.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colActePaye.DataPropertyName = nameof(FactureActeListItemDto.TotalPaye);
            colActePaye.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colActeReste.DataPropertyName = nameof(FactureActeListItemDto.Reste);
            colActeReste.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colActeStatut.DataPropertyName = nameof(FactureActeListItemDto.StatutTexte);
            colActeStatut.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvActes.SelectionChanged -= DgvActesSelectionChanged;
            dgvActes.SelectionChanged += DgvActesSelectionChanged;

            dgvActes.CellFormatting -= DgvActesCellFormatting;
            dgvActes.CellFormatting += DgvActesCellFormatting;
        }

        private void InitialiserEtatInitial()
        {
            currentPatientId = 0;
            currentFactureDetails = null;

            txtPatient.Clear();
            ViderDetails();
            MettreAJourEtatActions();
        }

        private void AppliquerTheme()
        {
            ThemeManager.Instance.ApplyToForm(this);
            ThemeManager.Instance.ApplyToControlTree(this);

            AppliquerSurfaceNeutre(tlpRoot);
            AppliquerSurfaceNeutre(pnlBody);
            AppliquerSurfaceNeutre(tlpBody);
            AppliquerSurfaceNeutre(pnlContent);
            AppliquerSurfaceNeutre(tlpContent);

            UiSurfaceStyles.ApplyHeaderPanel(pnlHeader);
            UiSurfaceStyles.ApplyTitleLabel(lblTitre);
            UiSurfaceStyles.ApplyCaptionLabel(lblSousTitre);

            pnlHeaderDivider.BackColor = UiThemeColors.Divider;

            tlpHeader.BackColor = Color.Transparent;
            tlpHeader.ForeColor = UiThemeColors.TextPrimary;

            pnlContent.BackColor = UiThemeColors.AppBackground;
            pnlBottomActions.BackColor = UiThemeColors.AppBackground;
            pnlFooterDivider.BackColor = UiThemeColors.Divider;

            UiSurfaceStyles.ApplyFooterPanel(pnlFooter);

            tlpFooter.BackColor = Color.Transparent;
            tlpFooter.ForeColor = UiThemeColors.TextPrimary;

            flpActions.BackColor = Color.Transparent;
            flpActions.ForeColor = UiThemeColors.TextPrimary;

            ConfigurerGroupBox(grpContext);
            ConfigurerGroupBox(grpDetails);
            ConfigurerGroupBox(grpActes);

            ConfigurerLabelSecondaire(lblPatient);
            ConfigurerLabelSecondaire(lblLibelle);
            ConfigurerLabelSecondaire(lblStatut);
            ConfigurerLabelSecondaire(lblDateCreation);
            ConfigurerLabelSecondaire(lblTotalCout);
            ConfigurerLabelSecondaire(lblTotalPayer);
            ConfigurerLabelSecondaire(lblTotalReste);

            AppliquerStyleTextBoxLectureSeule(txtPatient, false);
            AppliquerStyleTextBoxEdition(txtLibelle);
            AppliquerStyleTextBoxLectureSeule(txtStatut, true);
            AppliquerStyleTextBoxLectureSeule(txtDateCreation, true);
            AppliquerStyleTextBoxLectureSeule(txtTotalCout, true);
            AppliquerStyleTextBoxLectureSeule(txtTotalPayer, true);
            AppliquerStyleTextBoxLectureSeule(txtTotalReste, true);

            UiButtonStyles.ApplyPrimary(btnRenommer);
            UiButtonStyles.ApplySecondary(btnImprimer);
            UiButtonStyles.ApplySecondary(btnFermer);

            btnRenommer.Text = "Enregistrer le libellé";
            btnImprimer.Text = "Imprimer";
            btnFermer.Text = "Fermer";

            ThemeManager.Instance.ApplyToDataGridView(dgvActes);
        }

        private static void AppliquerSurfaceNeutre(Control control)
        {
            if (control == null)
                return;

            control.BackColor = UiThemeColors.AppBackground;
            control.ForeColor = UiThemeColors.TextPrimary;
        }

        private static void ConfigurerGroupBox(GroupBox groupBox)
        {
            if (groupBox == null)
                return;

            groupBox.BackColor = UiThemeColors.Surface;
            groupBox.ForeColor = UiThemeColors.TextPrimary;
            groupBox.Font = UiFonts.SectionTitle;
            groupBox.Padding = new Padding(
                UiMetrics.Spacing.Medium,
                UiMetrics.Spacing.Large,
                UiMetrics.Spacing.Medium,
                UiMetrics.Spacing.Medium);
        }

        private static void ConfigurerLabelSecondaire(Label label)
        {
            UiSurfaceStyles.ApplySectionLabel(label);
        }

        private static void AppliquerStyleTextBoxLectureSeule(TextBox textBox, bool compact)
        {
            if (textBox == null)
                return;

            textBox.BackColor = UiThemeColors.SurfaceAlt;
            textBox.ForeColor = UiThemeColors.TextPrimary;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.ReadOnly = true;
            textBox.Font = compact ? UiFonts.Input : UiFonts.Body;
        }

        private static void AppliquerStyleTextBoxEdition(TextBox textBox)
        {
            if (textBox == null)
                return;

            ThemeManager.Instance.ApplyToTextBoxBase(textBox);
            textBox.ReadOnly = false;
        }

        private void AppliquerStyleGrilleActes()
        {
            ConfigurerGrille(dgvActes);
        }

        private static void ConfigurerGrille(DataGridView grid)
        {
            if (grid == null)
                return;

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.EnableHeadersVisualStyles = false;

            ThemeManager.Instance.ApplyToDataGridView(grid);
        }

        private void ChargerEntetePatient(int patientId)
        {
            var patient = patientAppService.ObtenirParId(patientId);

            if (patient == null)
                throw new InvalidOperationException("Patient introuvable.");

            txtPatient.Text = patient.NomComplet ?? string.Empty;
            Text = $"Facture globale - {patient.NomComplet ?? "Patient"}";
            lblSousTitre.Text = "Vue synthétique des actes, coûts et paiements du patient.";
        }

        private void ChargerFactureUnique()
        {
            if (currentPatientId <= 0)
            {
                currentFactureDetails = null;
                ViderDetails();
                MettreAJourEtatActions();
                return;
            }

            var facture = factureGlobaleAppService
                .RechercherParPatient(currentPatientId)
                .OrderByDescending(f => f.Id)
                .FirstOrDefault();

            if (facture == null)
            {
                currentFactureDetails = null;
                ViderDetails();
                MettreAJourEtatActions();
                return;
            }

            ChargerDetailsFacture(facture.Id);
        }

        private void ChargerDetailsFacture(int factureId)
        {
            if (factureId <= 0)
                throw new ArgumentOutOfRangeException(nameof(factureId));

            if (isLoadingFacture)
                return;

            isLoadingFacture = true;

            try
            {
                var dto = factureGlobaleAppService.ObtenirParId(factureId);

                if (dto == null)
                {
                    currentFactureDetails = null;
                    ViderDetails();
                    MettreAJourEtatActions();
                    return;
                }

                currentFactureDetails = dto;

                txtLibelle.Text = dto.Libelle ?? string.Empty;
                txtStatut.Text = ObtenirStatutAffichage(dto);
                txtDateCreation.Text = dto.DateCreation.ToString("ddMMyyyy HH:mm");

                txtTotalCout.Text = dto.TotalCout.ToString("N2");
                txtTotalPayer.Text = dto.TotalPayer.ToString("N2");
                txtTotalReste.Text = dto.TotalReste.ToString("N2");

                AppliquerStyleStatut(txtStatut, dto.Statut);
                AppliquerStyleTotaux(dto);

                ChargerActesDepuisFactureActeAppService();
            }
            finally
            {
                isLoadingFacture = false;
                MettreAJourEtatActions();
            }
        }

        private void ChargerActesDepuisFactureActeAppService()
        {
            if (currentPatientId <= 0)
            {
                RemplacerActesDansLaGrille(Enumerable.Empty<FactureActeListItemDto>());
                return;
            }

            var criteria = new ActeFactureSearchCriteria
            {
                PatientId = currentPatientId,
                Du = null,
                Au = null,
                MedecinId = null
            };

            var result = factureActeAppService.Rechercher(criteria, 0, int.MaxValue);

            var actes = result == null || result.Items == null
                ? Enumerable.Empty<FactureActeListItemDto>()
                : result.Items.Where(a => a != null);

            RemplacerActesDansLaGrille(actes);
        }
        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);

            RafraichirApresPaiement();
        }
        public void RafraichirApresPaiement()
        {
            if (IsDisposed || Disposing)
                return;

            if (currentPatientId <= 0)
                return;

            ChargerFactureUnique();
        }

        private void RemplacerActesDansLaGrille(IEnumerable<FactureActeListItemDto> actes)
        {
            if (dgvActes == null || dgvActes.IsDisposed)
                return;

            try
            {
                dgvActes.SuspendLayout();
                dgvActes.DataSource = null;

                actesBinding.Clear();

                if (actes != null)
                {
                    foreach (var acte in actes
                        .Where(a => a != null)
                        .OrderByDescending(a => a.DateActe)
                        .ThenByDescending(a => a.ActeId))
                    {
                        actesBinding.Add(acte);
                    }
                }

                dgvActes.AutoGenerateColumns = false;
                dgvActes.DataSource = actesBinding;

                if (actesBinding.Count > 0 &&
                    dgvActes.Rows.Count > 0 &&
                    colActeDate != null &&
                    colActeDate.Index >= 0)
                {
                    dgvActes.ClearSelection();
                    dgvActes.Rows[0].Selected = true;
                    dgvActes.CurrentCell = dgvActes.Rows[0].Cells[colActeDate.Index];
                }
                else
                {
                    dgvActes.ClearSelection();
                }
            }
            finally
            {
                dgvActes.ResumeLayout();
            }
        }

        private void AppliquerStyleStatut(TextBox textBox, TraitementGlobalStatut statut)
        {
            if (textBox == null)
                return;

            textBox.BackColor = UiThemeColors.SurfaceAlt;
            textBox.ForeColor = UiThemeColors.TextPrimary;

            switch (statut)
            {
                case TraitementGlobalStatut.Cloture:
                    textBox.BackColor = UiThemeColors.SuccessSoft;
                    textBox.ForeColor = UiThemeColors.Success;
                    break;

                case TraitementGlobalStatut.EnCours:
                    textBox.BackColor = UiThemeColors.WarningSoft;
                    textBox.ForeColor = UiThemeColors.Warning;
                    break;
            }
        }

        private void AppliquerStyleTotaux(FactureGlobaleDetailDto dto)
        {
            txtTotalCout.BackColor = UiThemeColors.SurfaceAlt;
            txtTotalPayer.BackColor = UiThemeColors.SurfaceAlt;
            txtTotalReste.BackColor = UiThemeColors.SurfaceAlt;

            txtTotalCout.ForeColor = UiThemeColors.TextPrimary;
            txtTotalPayer.ForeColor = UiThemeColors.TextPrimary;
            txtTotalReste.ForeColor = dto != null && dto.TotalReste > 0m
                ? UiThemeColors.Warning
                : UiThemeColors.Success;
        }

        private static string ObtenirStatutAffichage(FactureGlobaleDetailDto dto)
        {
            if (dto == null)
                return string.Empty;

            if (!string.IsNullOrWhiteSpace(dto.StatutTexte))
                return dto.StatutTexte;

            switch (dto.Statut)
            {
                case TraitementGlobalStatut.Cloture:
                    return "Clôturée";

                case TraitementGlobalStatut.EnCours:
                    return "En cours";

                default:
                    return dto.Statut.ToString();
            }
        }

        private void ViderDetails()
        {
            txtLibelle.Clear();
            txtStatut.Clear();
            txtDateCreation.Clear();
            txtTotalCout.Clear();
            txtTotalPayer.Clear();
            txtTotalReste.Clear();

            txtStatut.BackColor = UiThemeColors.SurfaceAlt;
            txtStatut.ForeColor = UiThemeColors.TextPrimary;

            txtTotalCout.BackColor = UiThemeColors.SurfaceAlt;
            txtTotalPayer.BackColor = UiThemeColors.SurfaceAlt;
            txtTotalReste.BackColor = UiThemeColors.SurfaceAlt;
            txtTotalReste.ForeColor = UiThemeColors.TextPrimary;

            RemplacerActesDansLaGrille(Enumerable.Empty<FactureActeListItemDto>());
        }

        private void MettreAJourEtatActions()
        {
            bool hasFacture = currentFactureDetails != null;

            btnRenommer.Enabled = hasFacture;
            btnImprimer.Enabled = hasFacture;
            txtLibelle.ReadOnly = !hasFacture;
            txtStatut.ReadOnly = true;
        }

        private void BtnRenommerClick(object sender, EventArgs e)
        {
            SafeExecute(() =>
            {
                if (currentFactureDetails == null)
                    return;

                string nouveauLibelle = (txtLibelle.Text ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(nouveauLibelle))
                    throw new InvalidOperationException("Le libellé est obligatoire.");

                factureGlobaleAppService.Renommer(currentFactureDetails.Id, nouveauLibelle);

                ChargerFactureUnique();

                MessageBox.Show(
                    this,
                    "Libellé mis à jour.",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }, "Erreur");
        }

        private void BtnImprimerClick(object sender, EventArgs e)
        {
            SafeExecute(() =>
            {
                if (currentFactureDetails == null)
                {
                    MessageBox.Show(
                        this,
                        "Aucune facture globale à imprimer.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                var facture = factureGlobaleAppService.ObtenirParId(currentFactureDetails.Id);

                if (facture == null)
                    throw new InvalidOperationException("Impossible de charger la facture globale.");

                if (facture.Actes == null || facture.Actes.Count == 0)
                {
                    var confirm = MessageBox.Show(
                        this,
                        "Cette facture globale ne contient aucun acte. Voulez-vous l'imprimer quand même ?",
                        "Confirmation",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes)
                        return;
                }

                printRenderer.ShowPreview(this, facture, txtPatient.Text);
            }, "Erreur d'impression");
        }

        private void DgvActesSelectionChanged(object sender, EventArgs e)
        {
            MettreAJourEtatActions();
        }

        private void DgvActesCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvActes == null || dgvActes.IsDisposed)
                return;

            if (e.RowIndex < 0 || e.RowIndex >= dgvActes.Rows.Count)
                return;

            if (colActeReste == null || e.ColumnIndex != colActeReste.Index)
                return;

            var item = dgvActes.Rows[e.RowIndex].DataBoundItem as FactureActeListItemDto;

            if (item == null)
                return;

            e.CellStyle.Font = UiFonts.BodyBold;

            if (item.Reste == 0m)
                e.CellStyle.ForeColor = UiThemeColors.Success;
            else if (item.TotalPaye > 0m)
                e.CellStyle.ForeColor = UiThemeColors.Warning;
            else
                e.CellStyle.ForeColor = UiThemeColors.Danger;
        }

        private void BtnFermerClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void SafeExecute(Action action, string titreErreur)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    titreErreur,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}