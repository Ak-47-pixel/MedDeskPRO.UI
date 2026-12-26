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
    /// <summary>
    /// Liste principale des articles de stock.
    /// Structure standard MedDeskPRO : en-tête, filtres, indicateurs, grille et pied de page.
    /// </summary>
    public sealed partial class StockListForm : Form
    {
        private const int PageSize = 18;
        private const int SearchDebounceMilliseconds = 350;

        private readonly IStockModuleAppService stockModuleAppService;
        private readonly IServiceProvider serviceProvider;
        private readonly BindingList<StockListItemDto> stocksBinding;
        private readonly Timer searchDebounceTimer;

        private int pageIndex;
        private int totalCount;
        private bool suspendAutoRefresh;
        private bool isLoading;

        public StockListForm(
            IStockModuleAppService stockModuleAppService,
            IServiceProvider serviceProvider)
        {
            if (stockModuleAppService == null)
                throw new ArgumentNullException(nameof(stockModuleAppService));

            if (serviceProvider == null)
                throw new ArgumentNullException(nameof(serviceProvider));

            this.stockModuleAppService = stockModuleAppService;
            this.serviceProvider = serviceProvider;

            stocksBinding = new BindingList<StockListItemDto>();

            InitializeComponent();

            dgvStocks.AutoGenerateColumns = false;
            dgvStocks.DataSource = stocksBinding;

            searchDebounceTimer = new Timer();
            searchDebounceTimer.Interval = SearchDebounceMilliseconds;
            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            ConfigurerTheme();
            InitialiserGrille();
            InitialiserValeursParDefaut();
        }

        private void StockListForm_Load(object sender, EventArgs e)
        {
            pageIndex = 0;
            ChargerStocks();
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
                    pnlTotalArticles,
                    pnlArticlesSousSeuil,
                    pnlArticlesActifs,
                    pnlValeurStock
                },
                new Label[]
                {
                    lblRecherche,
                    lblEtat
                },
                new Label[]
                {
                    lblTotalArticles,
                    lblArticlesSousSeuil,
                    lblArticlesActifs,
                    lblValeurStock
                },
                new Label[]
                {
                    lblTotalArticlesValeur,
                    lblArticlesSousSeuilValeur,
                    lblArticlesActifsValeur,
                    lblValeurStockValeur
                },
                new TextBoxBase[]
                {
                    txtRecherche
                },
                new DateTimePicker[0],
                new DataGridView[]
                {
                    dgvStocks
                },
                new Button[]
                {
                    btnNouveau
                },
                new Button[]
                {
                    btnPrev,
                    btnNext,
                    btnBasculerActif
                },
                lblPageInfo);

            lblTitre.Text = "Gestion du stock";
            lblSousTitre.Text = "Consultez, recherchez et gérez les articles et niveaux de stock du cabinet.";

            lblRecherche.Text = "Recherche";
            lblEtat.Text = "Filtres rapides";

            chkActifsSeulement.Text = "Actifs seulement";
            chkSousSeuilSeulement.Text = "Sous seuil seulement";

            btnNouveau.Text = "Nouvel article";
            btnBasculerActif.Text = "Activer / Désactiver";
            btnPrev.Text = "Précédent";
            btnNext.Text = "Suivant";

            lblTotalArticles.Text = "Articles";
            lblArticlesSousSeuil.Text = "Sous seuil";
            lblArticlesActifs.Text = "Articles actifs";
            lblValeurStock.Text = "Valeur du stock";

            chkActifsSeulement.BackColor = Color.Transparent;
            chkActifsSeulement.ForeColor = UiThemeColors.TextPrimary;
            chkActifsSeulement.Font = UiFonts.Body;

            chkSousSeuilSeulement.BackColor = Color.Transparent;
            chkSousSeuilSeulement.ForeColor = UiThemeColors.TextPrimary;
            chkSousSeuilSeulement.Font = UiFonts.Body;
        }

        private void InitialiserValeursParDefaut()
        {
            suspendAutoRefresh = true;

            try
            {
                searchDebounceTimer.Stop();

                txtRecherche.Clear();
                chkActifsSeulement.Checked = true;
                chkSousSeuilSeulement.Checked = false;

                pageIndex = 0;
                totalCount = 0;

                lblTotalArticlesValeur.Text = "0";
                lblArticlesSousSeuilValeur.Text = "0";
                lblArticlesActifsValeur.Text = "0";
                lblValeurStockValeur.Text = "0,00";
                lblPageInfo.Text = "Page 1 - 0 à 0 sur 0";

                btnPrev.Enabled = false;
                btnNext.Enabled = false;
            }
            finally
            {
                suspendAutoRefresh = false;
            }

            MettreAJourEtatBoutons();
        }

        private void InitialiserGrille()
        {
            ThemeManager.Instance.ApplyToDataGridView(dgvStocks);

            dgvStocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStocks.MultiSelect = false;
            dgvStocks.ReadOnly = true;
            dgvStocks.AllowUserToAddRows = false;
            dgvStocks.AllowUserToDeleteRows = false;
            dgvStocks.AllowUserToResizeRows = false;
            dgvStocks.RowHeadersVisible = false;
            dgvStocks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvStocks.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            dgvStocks.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            dgvStocks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvStocks.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvStocks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStocks.BorderStyle = BorderStyle.None;
            dgvStocks.EnableHeadersVisualStyles = false;

            dgvStocks.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            dgvStocks.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            dgvStocks.DefaultCellStyle.Font = UiFonts.GridCell;

            dgvStocks.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            dgvStocks.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colStockId.Visible = false;
            colStockId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colStockNomArticle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colStockNomArticle.MinimumWidth = 220;

            colStockUnite.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colStockQuantite.DefaultCellStyle.Format = "N2";
            colStockQuantite.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colStockMinimum.DefaultCellStyle.Format = "N2";
            colStockMinimum.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colStockPrixUnitaire.DefaultCellStyle.Format = "N2";
            colStockPrixUnitaire.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colStockActif.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStockSousSeuil.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            DemarrerRechercheDifferee();
        }

        private void chkActifsSeulement_CheckedChanged(object sender, EventArgs e)
        {
            if (suspendAutoRefresh)
                return;

            searchDebounceTimer.Stop();
            pageIndex = 0;
            ChargerStocks();
        }

        private void chkSousSeuilSeulement_CheckedChanged(object sender, EventArgs e)
        {
            if (suspendAutoRefresh)
                return;

            searchDebounceTimer.Stop();
            pageIndex = 0;
            ChargerStocks();
        }

        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
        {
            searchDebounceTimer.Stop();

            if (suspendAutoRefresh)
                return;

            ChargerStocks();
        }

        private void DemarrerRechercheDifferee()
        {
            if (suspendAutoRefresh)
                return;

            pageIndex = 0;

            searchDebounceTimer.Stop();
            searchDebounceTimer.Start();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (isLoading || pageIndex <= 0)
                return;

            searchDebounceTimer.Stop();
            pageIndex--;
            ChargerStocks();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int lastPageIndex = (int)Math.Ceiling((double)totalCount / PageSize) - 1;

            if (isLoading || pageIndex >= lastPageIndex)
                return;

            searchDebounceTimer.Stop();
            pageIndex++;
            ChargerStocks();
        }

        private void dgvStocks_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourEtatBoutons();
        }

        private void dgvStocks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OuvrirEditionStock();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            try
            {
                using (StockEditForm form = serviceProvider
                    .GetRequiredService<StockEditForm>())
                {
                    form.ChargerPourCreation();

                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        pageIndex = 0;
                        ChargerStocks();
                        SelectionnerStock(form.StockIdCreeOuModifie);
                    }
                }
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible d’ouvrir le formulaire de création.", ex);
            }
        }

        private void btnBasculerActif_Click(object sender, EventArgs e)
        {
            BasculerEtatActifSelection();
        }

        private void ChargerStocks()
        {
            if (isLoading)
                return;

            isLoading = true;
            Cursor = Cursors.WaitCursor;
            MettreAJourEtatBoutons();

            try
            {
                StockSearchCriteria criteria = ConstruireCriteria();

                PagedResult<StockListItemDto> result =
                    stockModuleAppService.RechercherStocks(criteria, pageIndex, PageSize);

                List<StockListItemDto> items = result != null &&
                    result.Items != null
                    ? result.Items.Where(x => x != null).ToList()
                    : new List<StockListItemDto>();

                int currentTotalCount = result != null ? result.TotalCount : 0;

                if (currentTotalCount > 0 && pageIndex * PageSize >= currentTotalCount)
                {
                    pageIndex = (currentTotalCount - 1) / PageSize;

                    result = stockModuleAppService.RechercherStocks(
                        criteria,
                        pageIndex,
                        PageSize);

                    items = result != null && result.Items != null
                        ? result.Items.Where(x => x != null).ToList()
                        : new List<StockListItemDto>();

                    currentTotalCount = result != null ? result.TotalCount : 0;
                }

                totalCount = currentTotalCount;

                RafraichirBinding(items);
                SelectionnerPremiereLigneSiNecessaire();

                // Statistiques calculées en base de données, pas à partir de la page.
                AfficherStatistiques(criteria);

                MettreAJourPagination(items.Count);
            }
            catch (Exception ex)
            {
                ReinitialiserAffichage();
                AfficherErreur("Une erreur est survenue lors du chargement du stock.", ex);
            }
            finally
            {
                isLoading = false;
                Cursor = Cursors.Default;
                MettreAJourEtatBoutons();
            }
        }

        private void AfficherStatistiques(StockSearchCriteria criteria)
        {
            StockStatisticsDto statistiques =
                stockModuleAppService.ObtenirStatistiques(criteria);

            if (statistiques == null)
            {
                lblTotalArticlesValeur.Text = "0";
                lblArticlesSousSeuilValeur.Text = "0";
                lblArticlesActifsValeur.Text = "0";
                lblValeurStockValeur.Text = "0,00";

                return;
            }

            lblTotalArticlesValeur.Text = statistiques.TotalArticles.ToString("N0");
            lblArticlesSousSeuilValeur.Text = statistiques.ArticlesSousSeuil.ToString("N0");
            lblArticlesActifsValeur.Text = statistiques.ArticlesActifs.ToString("N0");
            lblValeurStockValeur.Text = statistiques.ValeurStock.ToString("N2");
        }

        private void RafraichirBinding(IList<StockListItemDto> items)
        {
            stocksBinding.RaiseListChangedEvents = false;

            try
            {
                stocksBinding.Clear();

                if (items == null)
                    return;

                foreach (StockListItemDto item in items)
                {
                    stocksBinding.Add(item);
                }
            }
            finally
            {
                stocksBinding.RaiseListChangedEvents = true;
                stocksBinding.ResetBindings();
            }
        }

        private void ReinitialiserAffichage()
        {
            stocksBinding.Clear();

            totalCount = 0;
            dgvStocks.ClearSelection();
            dgvStocks.CurrentCell = null;

            chkSousSeuilSeulement.Checked = true;
            chkActifsSeulement.Checked = true;

            lblTotalArticlesValeur.Text = "0";
            lblArticlesSousSeuilValeur.Text = "0";
            lblArticlesActifsValeur.Text = "0";
            lblValeurStockValeur.Text = "0,00";
            lblPageInfo.Text = "Page 1 - 0 à 0 sur 0";

            btnPrev.Enabled = false;
            btnNext.Enabled = false;
        }

        private StockSearchCriteria ConstruireCriteria()
        {
            return new StockSearchCriteria
            {
                Texte = string.IsNullOrWhiteSpace(txtRecherche.Text)
                    ? null
                    : txtRecherche.Text.Trim(),

                ActifSeulement = chkActifsSeulement.Checked
                    ? (bool?)true
                    : null,

                SousSeuilSeulement = chkSousSeuilSeulement.Checked
                    ? (bool?)true
                    : null
            };
        }

        private void MettreAJourPagination(int pageItemCount)
        {
            if (totalCount == 0)
            {
                lblPageInfo.Text = "Aucun article trouvé";
                btnPrev.Enabled = false;
                btnNext.Enabled = false;

                return;
            }

            int start = (pageIndex * PageSize) + 1;
            int end = start + pageItemCount - 1;

            if (end > totalCount)
                end = totalCount;

            lblPageInfo.Text = string.Format(
                "Page {0} - {1} à {2} sur {3}",
                pageIndex + 1,
                start,
                end,
                totalCount);

            btnPrev.Enabled = !isLoading && pageIndex > 0;
            btnNext.Enabled = !isLoading && (pageIndex + 1) * PageSize < totalCount;
        }

        private void OuvrirEditionStock()
        {
            StockListItemDto stock = ObtenirStockSelectionne();

            if (stock == null)
            {
                AfficherInformation("Veuillez sélectionner un article de stock.");
                return;
            }

            try
            {
                using (StockEditForm form = serviceProvider
                    .GetRequiredService<StockEditForm>())
                {
                    form.ChargerPourModification(stock.Id);

                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        ChargerStocks();
                        SelectionnerStock(stock.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible d’ouvrir le formulaire de modification.", ex);
            }
        }

        private void BasculerEtatActifSelection()
        {
            StockListItemDto stock = ObtenirStockSelectionne();

            if (stock == null)
            {
                AfficherInformation("Veuillez sélectionner un article de stock.");
                return;
            }

            bool activer = !stock.Actif;
            string actionLabel = activer ? "activer" : "désactiver";

            DialogResult confirmation = MessageBox.Show(
                this,
                string.Format(
                    "Voulez-vous vraiment {0} l’article {1} ?",
                    actionLabel,
                    stock.NomArticle ?? string.Empty),
                "Stock",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnBasculerActif.Enabled = false;

                if (activer)
                    stockModuleAppService.ActiverArticle(stock.Id);
                else
                    stockModuleAppService.DesactiverArticle(stock.Id);

                ChargerStocks();

                if (activer && !chkActifsSeulement.Checked)
                    SelectionnerStock(stock.Id);
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible de modifier l’état de l’article.", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                MettreAJourEtatBoutons();
            }
        }

        private void SelectionnerPremiereLigneSiNecessaire()
        {
            if (dgvStocks.Rows.Count == 0)
            {
                dgvStocks.ClearSelection();
                dgvStocks.CurrentCell = null;

                return;
            }

            dgvStocks.ClearSelection();

            DataGridViewRow firstRow = dgvStocks.Rows[0];
            DataGridViewCell firstVisibleCell = ObtenirPremiereCelluleVisible(firstRow);

            firstRow.Selected = true;
            dgvStocks.CurrentCell = firstVisibleCell;
        }

        private void SelectionnerStock(int? stockId)
        {
            if (!stockId.HasValue || stockId.Value <= 0)
                return;

            if (dgvStocks.Rows.Count == 0)
            {
                dgvStocks.ClearSelection();
                dgvStocks.CurrentCell = null;

                return;
            }

            dgvStocks.ClearSelection();

            foreach (DataGridViewRow row in dgvStocks.Rows)
            {
                StockListItemDto item = row.DataBoundItem as StockListItemDto;

                if (item == null || item.Id != stockId.Value)
                    continue;

                DataGridViewCell visibleCell = ObtenirPremiereCelluleVisible(row);

                row.Selected = true;
                dgvStocks.CurrentCell = visibleCell;

                return;
            }

            SelectionnerPremiereLigneSiNecessaire();
        }

        private DataGridViewCell ObtenirPremiereCelluleVisible(DataGridViewRow row)
        {
            if (row == null)
                return null;

            return row.Cells
                .Cast<DataGridViewCell>()
                .FirstOrDefault(cell =>
                    cell != null &&
                    cell.OwningColumn != null &&
                    cell.OwningColumn.Visible);
        }

        private StockListItemDto ObtenirStockSelectionne()
        {
            return dgvStocks.CurrentRow != null
                ? dgvStocks.CurrentRow.DataBoundItem as StockListItemDto
                : null;
        }

        private void MettreAJourEtatBoutons()
        {
            StockListItemDto stock = ObtenirStockSelectionne();
            bool hasSelection = stock != null;
            bool hasData = totalCount > 0;
            bool canNavigate = !isLoading && hasData;

            btnPrev.Enabled = canNavigate && pageIndex > 0;
            btnNext.Enabled = canNavigate && (pageIndex + 1) * PageSize < totalCount;

            btnNouveau.Enabled = !isLoading;
            btnBasculerActif.Enabled = !isLoading && hasSelection;

            btnBasculerActif.Text = stock == null
                ? "Activer / Désactiver"
                : stock.Actif
                    ? "Désactiver"
                    : "Activer";
        }

        private void AfficherInformation(string message)
        {
            MessageBox.Show(
                this,
                message,
                "Stock",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void AfficherErreur(string contexte, Exception ex)
        {
            string message = contexte;

            if (ex != null && !string.IsNullOrWhiteSpace(ex.Message))
                message += Environment.NewLine + Environment.NewLine + ex.Message;

            MessageBox.Show(
                this,
                message,
                "Stock",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}