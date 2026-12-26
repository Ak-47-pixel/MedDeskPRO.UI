using MedDeskPRO.Domain.Common;
using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.Services.Applica.Search;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class PatientListForm : Form
    {
        private const int PageSize = 18;
        private const int SearchDebounceMilliseconds = 350;

        private readonly IPatientAppService patientAppService;
        private readonly BindingList<PatientListItemDto> patientsBinding;
        private readonly Timer searchDebounceTimer;

        private int pageIndex;
        private int totalCount;
        private bool suspendAutoRefresh;

        public PatientListForm(IPatientAppService patientAppService)
        {
            if (patientAppService == null)
                throw new ArgumentNullException(nameof(patientAppService));

            this.patientAppService = patientAppService;
            patientsBinding = new BindingList<PatientListItemDto>();
            searchDebounceTimer = new Timer();

            InitializeComponent();

            patientsGrid.AutoGenerateColumns = false;
            patientsGrid.DataSource = patientsBinding;

            searchDebounceTimer.Interval = SearchDebounceMilliseconds;
            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            ConfigurerTheme();
            InitialiserGrille();
            InitialiserValeursParDefaut();
        }

        private void PatientListForm_Load(object sender, EventArgs e)
        {
            pageIndex = 0;
            ChargerPatients();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (searchDebounceTimer != null)
                {
                    searchDebounceTimer.Stop();
                    searchDebounceTimer.Tick -= SearchDebounceTimer_Tick;
                    searchDebounceTimer.Dispose();
                }

                if (components != null)
                    components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void ConfigurerTheme()
        {
            UiListFormLayout.ApplyStandardListLayout(
                this,
                pnlHeader,
                lblTitre,
                lblSousTitre,
                pnlFiltres,
                pnlStats,
                pnlGridHost,
                pnlFooter,
                new Panel[]
                {
                    pnlTotalPatients,
                    pnlPatientsAvecTelephone,
                    pnlPatientsAvecCin,
                    pnlAgeMoyen
                },
                new Label[]
                {
                    lblRecherche
                },
                new Label[]
                {
                    lblTotalPatients,
                    lblPatientsAvecTelephone,
                    lblPatientsAvecCin,
                    lblAgeMoyen
                },
                new Label[]
                {
                    lblTotalPatientsValeur,
                    lblPatientsAvecTelephoneValeur,
                    lblPatientsAvecCinValeur,
                    lblAgeMoyenValeur
                },
                new TextBoxBase[]
                {
                    txtRecherche
                },
                new DateTimePicker[0],
                new DataGridView[]
                {
                    patientsGrid
                },
                new Button[]
                {
                    btnAjouter
                },
                new Button[]
                {
                    btnPrev,
                    btnNext,
                    btnFacturation,
                    btnSupprimer
                },
                lblPageInfo);

            lblTitre.Text = "Gestion des patients";
            lblSousTitre.Text = "Recherchez, consultez et gérez les dossiers patients du cabinet.";

            lblRecherche.Text = "Recherche";

            btnPrev.Text = "Précédent";
            UiButtonStyles.ApplySecondary(btnAjouter);

            btnNext.Text = "Suivant";
            UiButtonStyles.ApplySecondary(btnAjouter);

            btnAjouter.Text = "Nouveau patient";
            UiButtonStyles.ApplyPrimary(btnAjouter);

            btnSupprimer.Text = "Supprimer";
            UiButtonStyles.ApplyWarning(btnAjouter);

            btnFacturation.Text = "Facturation";
            UiButtonStyles.ApplyTertiary(btnAjouter);


            lblTotalPatients.Text = "Total patients";
            lblPatientsAvecTelephone.Text = "Avec téléphone";
            lblPatientsAvecCin.Text = "Avec CIN";
            lblAgeMoyen.Text = "Âge moyen";

            tlpFiltres.BackColor = Color.Transparent;
            tlpFiltres.ForeColor = UiThemeColors.TextPrimary;
            tlpFiltres.Margin = Padding.Empty;
            tlpFiltres.Padding = Padding.Empty;
        }

        private void InitialiserValeursParDefaut()
        {
            ReinitialiserFiltres(false);
            ReinitialiserAffichage();
        }

        private void ReinitialiserFiltres(bool recharger)
        {
            suspendAutoRefresh = true;

            try
            {
                searchDebounceTimer.Stop();
                txtRecherche.Clear();
            }
            finally
            {
                suspendAutoRefresh = false;
            }

            if (recharger)
            {
                pageIndex = 0;
                ChargerPatients();
            }
        }

        private void ReinitialiserAffichage()
        {
            patientsBinding.Clear();

            totalCount = 0;

            lblTotalPatientsValeur.Text = "0";
            lblPatientsAvecTelephoneValeur.Text = "0";
            lblPatientsAvecCinValeur.Text = "0";
            lblAgeMoyenValeur.Text = "0";
            lblPageInfo.Text = "Page 1 - 0 à 0 sur 0";

            btnPrev.Enabled = true;
            btnNext.Enabled = true;
            btnSupprimer.Enabled = true;
            btnFacturation.Enabled = true;
        }

        private void InitialiserGrille()
        {
            ThemeManager.Instance.ApplyToDataGridView(patientsGrid);

            patientsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            patientsGrid.MultiSelect = false;
            patientsGrid.ReadOnly = true;
            patientsGrid.AllowUserToAddRows = false;
            patientsGrid.AllowUserToDeleteRows = false;
            patientsGrid.AllowUserToResizeRows = false;
            patientsGrid.RowHeadersVisible = false;
            patientsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            patientsGrid.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            patientsGrid.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            patientsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            patientsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            patientsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            patientsGrid.BorderStyle = BorderStyle.None;
            patientsGrid.EnableHeadersVisualStyles = false;
            patientsGrid.ScrollBars = ScrollBars.Both;
            patientsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            patientsGrid.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            patientsGrid.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            patientsGrid.DefaultCellStyle.Font = UiFonts.GridCell;

            patientsGrid.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            patientsGrid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colId.Visible = false;

            colNomComplet.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNomComplet.MinimumWidth = 240;

            colDateNaissance.DefaultCellStyle.Format = "dd/MM/yyyy";
            colDateNaissance.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colDateNaissance.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDateNaissance.Width = 110;

            colCin.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colCin.Width = 130;
            colCin.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colTelephone.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colTelephone.Width = 140;
            colTelephone.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colAge.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colAge.Width = 85;
            colAge.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            DemarrerRechercheDifferee();
        }

        private void DemarrerRechercheDifferee()
        {
            if (suspendAutoRefresh)
                return;

            pageIndex = 0;

            searchDebounceTimer.Stop();
            searchDebounceTimer.Start();
        }

        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
        {
            searchDebounceTimer.Stop();

            if (suspendAutoRefresh)
                return;

            ChargerPatients();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (pageIndex <= 0)
                return;

            searchDebounceTimer.Stop();
            pageIndex--;
            ChargerPatients();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int lastPageIndex = totalCount <= 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)PageSize) - 1;

            if (pageIndex >= lastPageIndex)
                return;

            searchDebounceTimer.Stop();
            pageIndex++;
            ChargerPatients();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            PatientEditForm form = Program.ServiceProvider
                .GetRequiredService<PatientEditForm>();

            try
            {
                form.ChargerPatient(null);

                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    pageIndex = 0;
                    ChargerPatients();
                }
            }
            finally
            {
                form.Dispose();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            PatientListItemDto patient = ObtenirPatientSelectionne();

            if (patient == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un patient.",
                    "Patients",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            PatientEditForm form = Program.ServiceProvider
                .GetRequiredService<PatientEditForm>();

            try
            {
                form.ChargerPatient(patient.Id);

                if (form.ShowDialog(this) == DialogResult.OK)
                    ChargerPatients();
            }
            finally
            {
                form.Dispose();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            PatientListItemDto patient = ObtenirPatientSelectionne();

            if (patient == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un patient.",
                    "Patients",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult confirmation = MessageBox.Show(
                this,
                string.Format("Voulez-vous supprimer le patient {0} ?", patient.NomComplet),
                "Suppression patient",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                patientAppService.Supprimer(patient.Id);

                pageIndex = 0;
                ChargerPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Suppression patient",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnFacturation_Click(object sender, EventArgs e)
        {
            PatientListItemDto patient = ObtenirPatientSelectionne();

            if (patient == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un patient.",
                    "Patients",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (FactureGlobaleManagementForm form = Program.ServiceProvider
                .GetRequiredService<FactureGlobaleManagementForm>())
            {
                form.ChargerPourPatient(patient.Id);
                form.ShowDialog(this);
            }
        }

        private void patientsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            btnModifier_Click(sender, EventArgs.Empty);
        }

        private void patientsGrid_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourEtatActions();
        }

        private void ChargerPatients()
        {
            try
            {
                PatientSearchCriteria criteria = ConstruireCriteria();

                PagedResult<PatientListItemDto> result = patientAppService.Rechercher(
                    criteria,
                    pageIndex,
                    PageSize);

                List<PatientListItemDto> items = result != null && result.Items != null
                    ? result.Items.Where(x => x != null).ToList()
                    : new List<PatientListItemDto>();

                totalCount = result != null ? result.TotalCount : 0;

                if (totalCount > 0 && pageIndex * PageSize >= totalCount)
                {
                    pageIndex = (totalCount - 1) / PageSize;

                    result = patientAppService.Rechercher(
                        criteria,
                        pageIndex,
                        PageSize);

                    items = result != null && result.Items != null
                        ? result.Items.Where(x => x != null).ToList()
                        : new List<PatientListItemDto>();

                    totalCount = result != null ? result.TotalCount : 0;
                }

                RafraichirBinding(items);

                PatientListIndicatorsDto indicators =
                    patientAppService.CalculerIndicateurs(criteria);

                AfficherIndicateurs(indicators, items.Count);
                MettreAJourPagination(items.Count);
                MettreAJourEtatActions();
            }
            catch (Exception ex)
            {
                ReinitialiserAffichage();

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Patients",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private PatientSearchCriteria ConstruireCriteria()
        {
            return new PatientSearchCriteria
            {
                Texte = string.IsNullOrWhiteSpace(txtRecherche.Text)
                    ? null
                    : txtRecherche.Text.Trim()
            };
        }

        private void RafraichirBinding(IList<PatientListItemDto> items)
        {
            patientsBinding.Clear();

            if (items == null)
                return;

            foreach (PatientListItemDto item in items)
                patientsBinding.Add(item);

            if (patientsGrid.Rows.Count > 0)
            {
                patientsGrid.ClearSelection();
                patientsGrid.Rows[0].Selected = true;

                DataGridViewCell firstVisibleCell = patientsGrid.Rows[0]
                    .Cells
                    .Cast<DataGridViewCell>()
                    .FirstOrDefault(c => c.Visible);

                if (firstVisibleCell != null)
                    patientsGrid.CurrentCell = firstVisibleCell;
            }
        }

        private void AfficherIndicateurs(
            PatientListIndicatorsDto indicators,
            int patientsPage)
        {
            if (indicators == null)
            {
                lblTotalPatientsValeur.Text = "0";
                lblPatientsAvecTelephoneValeur.Text = "0";
                lblPatientsAvecCinValeur.Text = "0";
                lblAgeMoyenValeur.Text = "0";

                return;
            }

            lblTotalPatientsValeur.Text = indicators.TotalPatientsFiltres.ToString("N0");
            lblPatientsAvecTelephoneValeur.Text = indicators.PatientsAvecTelephone.ToString("N0");
            lblPatientsAvecCinValeur.Text = indicators.PatientsAvecCin.ToString("N0");
            lblAgeMoyenValeur.Text = indicators.AgeMoyen.ToString("N0");
        }

        private void MettreAJourPagination(int pageItemCount)
        {
            int start = totalCount == 0
                ? 0
                : (pageIndex * PageSize) + 1;

            int end = totalCount == 0
                ? 0
                : start + pageItemCount - 1;

            lblPageInfo.Text = string.Format(
                "Page {0} - {1} à {2} sur {3}",
                pageIndex + 1,
                start,
                end,
                totalCount);

            btnPrev.Enabled = pageIndex > 0;
            btnNext.Enabled = pageIndex + 1 < (int)Math.Ceiling(totalCount / (double)PageSize);
        }

        private PatientListItemDto ObtenirPatientSelectionne()
        {
            return patientsGrid.CurrentRow != null
                ? patientsGrid.CurrentRow.DataBoundItem as PatientListItemDto
                : null;
        }

        private void MettreAJourEtatActions()
        {
            bool hasSelection = ObtenirPatientSelectionne() != null;

            btnSupprimer.Enabled = hasSelection;
            btnFacturation.Enabled = hasSelection;
        }
    }
}