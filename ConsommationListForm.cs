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
    public partial class ConsommationListForm : Form
    {
        private const int PageSize = 18;
        private const int SearchDebounceMilliseconds = 350;

        private readonly IConsommationQueryAppService consommationQueryAppService;
        private readonly IServiceProvider serviceProvider;
        private readonly BindingList<ConsommationJournalItemDto> consommationsBinding;
        private readonly Timer searchDebounceTimer;

        private int pageIndex;
        private int totalCount;
        private bool suspendAutoRefresh;

        public ConsommationListForm(
            IConsommationQueryAppService consommationQueryAppService,
            IServiceProvider serviceProvider)
        {
            if (consommationQueryAppService == null)
                throw new ArgumentNullException(nameof(consommationQueryAppService));

            if (serviceProvider == null)
                throw new ArgumentNullException(nameof(serviceProvider));

            this.consommationQueryAppService = consommationQueryAppService;
            this.serviceProvider = serviceProvider;

            consommationsBinding = new BindingList<ConsommationJournalItemDto>();

            InitializeComponent();

            dgvConsommations.AutoGenerateColumns = false;
            dgvConsommations.DataSource = consommationsBinding;

            searchDebounceTimer = new Timer();
            searchDebounceTimer.Interval = SearchDebounceMilliseconds;
            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            ConfigurerTheme();
            InitialiserGrille();
            InitialiserValeursParDefaut();
        }

        private void ConsommationListForm_Load(object sender, EventArgs e)
        {
            pageIndex = 0;
            ChargerConsommations();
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
                    pnlTotalConsommations,
                    pnlTotalQuantite,
                    pnlValeurTotale,
                    pnlArticlesDistincts,
                    pnlDerniereConsommation
                },
                new Label[]
                {
                    lblRecherche,
                    lblAu
                },
                new Label[]
                {
                    lblTotalConsommations,
                    lblTotalQuantite,
                    lblValeurTotale,
                    lblArticlesDistincts,
                    lblDerniereConsommation
                },
                new Label[]
                {
                    lblTotalConsommationsValeur,
                    lblTotalQuantiteValeur,
                    lblValeurTotaleValeur,
                    lblArticlesDistinctsValeur,
                    lblDerniereConsommationValeur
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
                    dgvConsommations
                },
                new Button[]
                {
                    btnConsommer
                },
                new Button[]
                {
                    btnPrev,
                    btnNext
                },
                lblPageInfo);

            btnPrev.Text = "Précédent";
            btnNext.Text = "Suivant";
            btnConsommer.Text = "Nouvelle consommation";

            chkFiltrerParDate.BackColor = Color.Transparent;
            chkFiltrerParDate.ForeColor = UiThemeColors.TextPrimary;
            chkFiltrerParDate.Font = UiFonts.Body;
        }

        private void InitialiserValeursParDefaut()
        {
            ReinitialiserFiltres(false);
            ReinitialiserAffichage();
        }

        private void ReinitialiserAffichage()
        {
            consommationsBinding.Clear();

            totalCount = 0;

            lblTotalConsommationsValeur.Text = "0";
            lblTotalQuantiteValeur.Text = "0,00";
            lblValeurTotaleValeur.Text = "0,00";
            lblArticlesDistinctsValeur.Text = "0";
            lblDerniereConsommationValeur.Text = "-";

            lblPageInfo.Text = "Page 1 - 0 à 0 sur 0";

            btnPrev.Enabled = false;
            btnNext.Enabled = false;
        }

        private void ReinitialiserFiltres(bool recharger)
        {
            suspendAutoRefresh = true;

            try
            {
                searchDebounceTimer.Stop();

                txtRecherche.Clear();
                chkFiltrerParDate.Checked = true;

                dtpDu.Value = DateTime.Today.AddMonths(-1);
                dtpAu.Value = DateTime.Today;

                dtpDu.Enabled = true;
                dtpAu.Enabled = true;
            }
            finally
            {
                suspendAutoRefresh = false;
            }

            if (recharger)
            {
                pageIndex = 0;
                ChargerConsommations();
            }
        }

        private void InitialiserGrille()
        {
            ThemeManager.Instance.ApplyToDataGridView(dgvConsommations);

            dgvConsommations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConsommations.MultiSelect = false;
            dgvConsommations.ReadOnly = true;
            dgvConsommations.AllowUserToAddRows = false;
            dgvConsommations.AllowUserToDeleteRows = false;
            dgvConsommations.AllowUserToResizeRows = false;
            dgvConsommations.RowHeadersVisible = false;
            dgvConsommations.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvConsommations.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            dgvConsommations.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            dgvConsommations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvConsommations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvConsommations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvConsommations.BorderStyle = BorderStyle.None;
            dgvConsommations.EnableHeadersVisualStyles = false;

            dgvConsommations.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            dgvConsommations.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            dgvConsommations.DefaultCellStyle.Font = UiFonts.GridCell;

            dgvConsommations.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            dgvConsommations.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDateConsommation.DefaultCellStyle.Format = "dd/MM/yyyy";
            colDateConsommation.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colQuantite.DefaultCellStyle.Format = "N2";
            colQuantite.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colPrixUnitaire.DefaultCellStyle.Format = "N2";
            colPrixUnitaire.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colValeurConsommation.DefaultCellStyle.Format = "N2";
            colValeurConsommation.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void btnConsommer_Click(object sender, EventArgs e)
        {
            using (StockConsumptionForm form = serviceProvider
                .GetService<StockConsumptionForm>())
            {
                if (form == null)
                {
                    MessageBox.Show(
                        this,
                        "Le formulaire de consommation est indisponible.",
                        "Historique des consommations",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    pageIndex = 0;
                    ChargerConsommations();
                }
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TxtRecherche_TextChanged(object sender, EventArgs e)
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

            ChargerConsommations();
        }

        private void chkFiltrerParDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpDu.Enabled = chkFiltrerParDate.Checked;
            dtpAu.Enabled = chkFiltrerParDate.Checked;

            if (suspendAutoRefresh)
                return;

            searchDebounceTimer.Stop();
            pageIndex = 0;
            ChargerConsommations();
        }

        private void dtpDu_ValueChanged(object sender, EventArgs e)
        {
            if (suspendAutoRefresh || !chkFiltrerParDate.Checked)
                return;

            searchDebounceTimer.Stop();
            pageIndex = 0;
            ChargerConsommations();
        }

        private void dtpAu_ValueChanged(object sender, EventArgs e)
        {
            if (suspendAutoRefresh || !chkFiltrerParDate.Checked)
                return;

            searchDebounceTimer.Stop();
            pageIndex = 0;
            ChargerConsommations();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (pageIndex <= 0)
                return;

            searchDebounceTimer.Stop();
            pageIndex--;
            ChargerConsommations();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int lastPageIndex = (int)Math.Ceiling((double)totalCount / PageSize) - 1;

            if (pageIndex >= lastPageIndex)
                return;

            searchDebounceTimer.Stop();
            pageIndex++;
            ChargerConsommations();
        }

        private void ChargerConsommations()
        {
            try
            {
                ConsommationSearchCriteria criteria = ConstruireCriteria();

                PagedConsommationJournalResultDto result =
                    consommationQueryAppService.RechercherJournal(criteria, pageIndex, PageSize);

                List<ConsommationJournalItemDto> items = result != null &&
                    result.Items != null
                    ? result.Items.Where(x => x != null).ToList()
                    : new List<ConsommationJournalItemDto>();

                int currentTotalCount = result != null ? result.TotalCount : 0;

                if (currentTotalCount > 0 && pageIndex * PageSize >= currentTotalCount)
                {
                    pageIndex = (currentTotalCount - 1) / PageSize;

                    result = consommationQueryAppService.RechercherJournal(
                        criteria,
                        pageIndex,
                        PageSize);

                    items = result != null && result.Items != null
                        ? result.Items.Where(x => x != null).ToList()
                        : new List<ConsommationJournalItemDto>();

                    currentTotalCount = result != null ? result.TotalCount : 0;
                }

                totalCount = currentTotalCount;

                RafraichirBinding(items);
                MettreAJourIndicateurs(result != null ? result.Statistiques : null);
                MettreAJourPagination(items.Count);
            }
            catch (Exception ex)
            {
                ReinitialiserAffichage();

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Historique des consommations",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RafraichirBinding(IList<ConsommationJournalItemDto> items)
        {
            consommationsBinding.Clear();

            if (items == null)
                return;

            foreach (ConsommationJournalItemDto item in items)
            {
                consommationsBinding.Add(item);
            }
        }

        private ConsommationSearchCriteria ConstruireCriteria()
        {
            return new ConsommationSearchCriteria
            {
                Du = chkFiltrerParDate.Checked
                    ? (DateTime?)dtpDu.Value.Date
                    : null,

                Au = chkFiltrerParDate.Checked
                    ? (DateTime?)dtpAu.Value.Date
                    : null,

                Texte = string.IsNullOrWhiteSpace(txtRecherche.Text)
                    ? null
                    : txtRecherche.Text.Trim()
            };
        }

        private void MettreAJourIndicateurs(ConsommationJournalStatsDto stats)
        {
            if (stats == null)
                stats = new ConsommationJournalStatsDto();

            lblTotalConsommationsValeur.Text = stats.TotalConsommations.ToString("N0");
            lblTotalQuantiteValeur.Text = stats.TotalQuantite.ToString("N2");
            lblValeurTotaleValeur.Text = stats.ValeurTotale.ToString("N2");
            lblArticlesDistinctsValeur.Text = stats.ArticlesDistincts.ToString("N0");

            lblDerniereConsommationValeur.Text = stats.DerniereConsommation.HasValue
                ? stats.DerniereConsommation.Value.ToString("dd/MM/yyyy")
                : "-";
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
            btnNext.Enabled = (pageIndex + 1) * PageSize < totalCount;
        }
    }
}