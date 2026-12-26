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
    public partial class RendezVousListForm : Form
    {
        private const int PageSize = 18;
        private const int SearchDebounceMilliseconds = 350;

        private readonly IRendezVousAppService rdvAppService;
        private readonly BindingList<RendezVousListItemDto> rendezVousBinding;
        private readonly Timer searchDebounceTimer;

        private int pageIndex;
        private int totalCount;
        private bool suspendAutoRefresh;
        private bool isLoading;

        public RendezVousListForm(IRendezVousAppService rdvAppService)
        {
            if (rdvAppService == null)
                throw new ArgumentNullException(nameof(rdvAppService));

            this.rdvAppService = rdvAppService;
            rendezVousBinding = new BindingList<RendezVousListItemDto>();

            // Ne pas utiliser new Timer(components) :
            // components peut être null selon la structure du designer actuel.
            searchDebounceTimer = new Timer();

            InitializeComponent();

            dgvRendezVous.AutoGenerateColumns = false;
            dgvRendezVous.DataSource = rendezVousBinding;

            searchDebounceTimer.Interval = SearchDebounceMilliseconds;
            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            FormClosed += RendezVousListForm_FormClosed;

            ConfigurerTheme();
            InitialiserGrille();
            InitialiserValeursParDefaut();
        }

        private void RendezVousListForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (searchDebounceTimer == null)
                return;

            searchDebounceTimer.Stop();
            searchDebounceTimer.Tick -= SearchDebounceTimer_Tick;
            searchDebounceTimer.Dispose();
        }

        private void RendezVousListForm_Load(object sender, EventArgs e)
        {
            pageIndex = 0;
            ChargerRendezVous();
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
                    pnlTotalRdv,
                    pnlRealises,
                    pnlAnnules,
                    pnlDistincts
                },
                new Label[]
                {
                    lblRecherche,
                    lblAu
                },
                new Label[]
                {
                    lblTotalRdvLabel,
                    lblRealisesLabel,
                    lblAnnulesLabel,
                    lblPatientsDistinctsLabel
                },
                new Label[]
                {
                    lblTotalRdvValeur,
                    lblRealisesValeur,
                    lblAnnulesValeur,
                    lblPatientsDistinctsValeur
                },
                new TextBoxBase[]
                {
                    txtRecherche
                },
                new DateTimePicker[]
                {
                    dtpDu,
                    dtpAu
                },
                new DataGridView[]
                {
                    dgvRendezVous
                },
                new Button[]
                {
                    btnAdd
                },
                new Button[]
                {
                    btnPrev,
                    btnNext
                },
                lblPageInfo);

            lblTitre.Text = "Agenda des rendez-vous";
            lblSousTitre.Text = "Consultez et gérez les rendez-vous du cabinet.";

            lblRecherche.Text = "Recherche";
            lblAu.Text = "Au";

            btnPrev.Text = "Précédent";
            btnNext.Text = "Suivant";
            btnAdd.Text = "Nouveau RDV";

            lblTotalRdvLabel.Text = "Total RDV";
            lblRealisesLabel.Text = "Réalisés";
            lblAnnulesLabel.Text = "Annulés";
            lblPatientsDistinctsLabel.Text = "Patients distincts";

            chkFiltrerParDate.BackColor = Color.Transparent;
            chkFiltrerParDate.ForeColor = UiThemeColors.TextPrimary;
            chkFiltrerParDate.Font = UiFonts.Body;

            tlpFiltres.BackColor = Color.Transparent;
            tlpFiltres.ForeColor = UiThemeColors.TextPrimary;
            tlpFiltres.Margin = Padding.Empty;
            tlpFiltres.Padding = Padding.Empty;
        }

        private void InitialiserGrille()
        {
            ThemeManager.Instance.ApplyToDataGridView(dgvRendezVous);

            dgvRendezVous.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRendezVous.MultiSelect = false;
            dgvRendezVous.ReadOnly = true;
            dgvRendezVous.AllowUserToAddRows = false;
            dgvRendezVous.AllowUserToDeleteRows = false;
            dgvRendezVous.AllowUserToResizeRows = false;
            dgvRendezVous.RowHeadersVisible = false;
            dgvRendezVous.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvRendezVous.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            dgvRendezVous.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            dgvRendezVous.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvRendezVous.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvRendezVous.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRendezVous.BorderStyle = BorderStyle.None;
            dgvRendezVous.EnableHeadersVisualStyles = false;
            dgvRendezVous.ScrollBars = ScrollBars.Both;
            dgvRendezVous.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvRendezVous.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            dgvRendezVous.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            dgvRendezVous.DefaultCellStyle.Font = UiFonts.GridCell;

            dgvRendezVous.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            dgvRendezVous.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colId.Visible = false;

            colDate.Width = 95;
            colHeure.Width = 75;

            colPatient.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPatient.MinimumWidth = 200;

            colMotif.Width = 180;
            colStatut.Width = 110;
            colTelephone.Width = 120;

            colStatut.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void InitialiserValeursParDefaut()
        {
            suspendAutoRefresh = true;

            try
            {
                txtRecherche.Clear();

                chkFiltrerParDate.Checked = true;

                dtpDu.Value = DateTime.Today.AddMonths(-1);
                dtpAu.Value = DateTime.Today;

                dtpDu.Enabled = true;
                dtpAu.Enabled = true;

                ReinitialiserAffichage();
            }
            finally
            {
                suspendAutoRefresh = false;
            }
        }

        private RendezVousSearchCriteria ConstruireCriteria()
        {
            return new RendezVousSearchCriteria
            {
                Texte = string.IsNullOrWhiteSpace(txtRecherche.Text)
                    ? null
                    : txtRecherche.Text.Trim(),

                From = chkFiltrerParDate.Checked
                    ? (DateTime?)dtpDu.Value.Date
                    : null,

                To = chkFiltrerParDate.Checked
                    ? (DateTime?)dtpAu.Value.Date
                    : null
            };
        }

        private void ChargerRendezVous()
        {
            if (isLoading)
                return;

            isLoading = true;
            MettreAJourEtatNavigation(false);

            try
            {
                RendezVousSearchCriteria criteria = ConstruireCriteria();

                PagedRendezVousResultDto result = rdvAppService.Rechercher(
                    criteria,
                    pageIndex,
                    PageSize);

                List<RendezVousListItemDto> items = ExtractItems(result);

                totalCount = result != null ? result.TotalCount : 0;

                if (totalCount > 0 && pageIndex * PageSize >= totalCount)
                {
                    pageIndex = (totalCount - 1) / PageSize;

                    result = rdvAppService.Rechercher(
                        criteria,
                        pageIndex,
                        PageSize);

                    items = ExtractItems(result);

                    totalCount = result != null ? result.TotalCount : 0;
                }

                RafraichirBinding(items);
                MettreAJourPagination(items.Count);
                MettreAJourIndicateurs(result != null ? result.Statistics : null);
            }
            catch (Exception ex)
            {
                ReinitialiserAffichage();

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Rendez-vous",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
                MettreAJourEtatNavigation(true);
            }
        }

        private static List<RendezVousListItemDto> ExtractItems(PagedRendezVousResultDto result)
        {
            if (result == null || result.Items == null)
                return new List<RendezVousListItemDto>();

            return result
                .Items
                .Where(x => x != null)
                .ToList();
        }

        private void RafraichirBinding(IList<RendezVousListItemDto> items)
        {
            rendezVousBinding.RaiseListChangedEvents = false;

            try
            {
                rendezVousBinding.Clear();

                if (items != null)
                {
                    foreach (RendezVousListItemDto item in items)
                        rendezVousBinding.Add(item);
                }
            }
            finally
            {
                rendezVousBinding.RaiseListChangedEvents = true;
                rendezVousBinding.ResetBindings();
            }

            dgvRendezVous.ClearSelection();
            dgvRendezVous.Refresh();
        }

        private void ReinitialiserAffichage()
        {
            rendezVousBinding.Clear();

            totalCount = 0;

            lblTotalRdvValeur.Text = "0";
            lblRealisesValeur.Text = "0";
            lblAnnulesValeur.Text = "0";
            lblPatientsDistinctsValeur.Text = "0";
            lblPageInfo.Text = "Page 1 - 0 à 0 sur 0";

            btnPrev.Enabled = false;
            btnNext.Enabled = false;
        }

        private void MettreAJourIndicateurs(RendezVousStatisticsDto statistics)
        {
            if (statistics == null)
                statistics = new RendezVousStatisticsDto();

            lblTotalRdvValeur.Text = statistics.TotalRendezVous.ToString("N0");
            lblRealisesValeur.Text = statistics.Realises.ToString("N0");
            lblAnnulesValeur.Text = statistics.Annules.ToString("N0");
            lblPatientsDistinctsValeur.Text = statistics.PatientsDistincts.ToString("N0");
        }

        private bool StatutContient(RendezVousListItemDto item, params string[] valeurs)
        {
            string statut = item == null ||
                string.IsNullOrWhiteSpace(item.StatutTexte)
                ? string.Empty
                : item.StatutTexte.ToLowerInvariant();

            return valeurs.Any(statut.Contains);
        }

        private void MettreAJourPagination(int pageItemCount)
        {
            if (totalCount == 0 || pageItemCount == 0)
            {
                lblPageInfo.Text = "Aucun rendez-vous trouvé";
                btnPrev.Enabled = false;
                btnNext.Enabled = false;

                return;
            }

            int start = (pageIndex * PageSize) + 1;
            int end = start + pageItemCount - 1;

            lblPageInfo.Text = string.Format(
                "Page {0} - {1} à {2} sur {3}",
                pageIndex + 1,
                start,
                end,
                totalCount);

            MettreAJourEtatNavigation(true);
        }

        private void MettreAJourEtatNavigation(bool autoriser)
        {
            bool enabled = autoriser && !isLoading && totalCount > 0;

            btnPrev.Enabled = enabled && pageIndex > 0;
            btnNext.Enabled = enabled && (pageIndex + 1) * PageSize < totalCount;
        }

        private void DemarrerRechercheDifferee()
        {
            if (suspendAutoRefresh || isLoading)
                return;

            pageIndex = 0;

            searchDebounceTimer.Stop();
            searchDebounceTimer.Start();
        }

        private void TxtRecherche_TextChanged(object sender, EventArgs e)
        {
            DemarrerRechercheDifferee();
        }

        private void ChkFiltrerParDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpDu.Enabled = chkFiltrerParDate.Checked;
            dtpAu.Enabled = chkFiltrerParDate.Checked;

            if (!suspendAutoRefresh)
            {
                pageIndex = 0;
                ChargerRendezVous();
            }
        }

        private void DtpDu_ValueChanged(object sender, EventArgs e)
        {
            if (!suspendAutoRefresh && chkFiltrerParDate.Checked)
                DemarrerRechercheDifferee();
        }

        private void DtpAu_ValueChanged(object sender, EventArgs e)
        {
            if (!suspendAutoRefresh && chkFiltrerParDate.Checked)
                DemarrerRechercheDifferee();
        }

        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
        {
            searchDebounceTimer.Stop();

            if (!suspendAutoRefresh)
                ChargerRendezVous();
        }

        private RendezVousListItemDto ObtenirSelection()
        {
            return dgvRendezVous.CurrentRow != null
                ? dgvRendezVous.CurrentRow.DataBoundItem as RendezVousListItemDto
                : null;
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (isLoading || pageIndex <= 0)
                return;

            searchDebounceTimer.Stop();
            pageIndex--;
            ChargerRendezVous();
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (isLoading || (pageIndex + 1) * PageSize >= totalCount)
                return;

            searchDebounceTimer.Stop();
            pageIndex++;
            ChargerRendezVous();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            RendezVousEditForm form = Program.ServiceProvider
                .GetRequiredService<RendezVousEditForm>();

            try
            {
                form.ChargerRendezVous(null);

                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    pageIndex = 0;
                    ChargerRendezVous();
                }
            }
            finally
            {
                form.Dispose();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            RendezVousListItemDto rdv = ObtenirSelection();

            if (rdv == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un rendez-vous.",
                    "Rendez-vous",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string message = string.Format(
                "Supprimer le rendez-vous de {0} ({1}) le {2} à {3} ?",
                rdv.PatientNom,
                rdv.PatientCin,
                rdv.DateAffichage,
                rdv.HeureAffichage);

            if (MessageBox.Show(
                this,
                message,
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            rdvAppService.Supprimer(rdv.Id);

            pageIndex = 0;
            ChargerRendezVous();
        }

        private void DgvRendezVous_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            RendezVousListItemDto rdv = ObtenirSelection();

            if (rdv == null)
                return;

            RendezVousEditForm form = Program.ServiceProvider
                .GetRequiredService<RendezVousEditForm>();

            try
            {
                form.ChargerRendezVous(rdv.Id);

                if (form.ShowDialog(this) == DialogResult.OK)
                    ChargerRendezVous();
            }
            finally
            {
                form.Dispose();
            }
        }
    }
}