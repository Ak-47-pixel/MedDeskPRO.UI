using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Facturation.Queries;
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
    public sealed partial class PaiementListForm : BufferedForm
    {
        private const int PageSize = 18;
        private const int SearchDebounceMilliseconds = 350;

        private readonly IRechercherPaiementsParDateHandler handler;
        private readonly BindingList<PaiementListItemDto> paiementsBinding;
        private readonly Timer searchDebounceTimer;
        private readonly bool isDesignMode;
        private readonly IServiceProvider serviceProvider;

        private List<PaiementListItemDto> paiementsCache = new List<PaiementListItemDto>();

        private int pageIndex;
        private int totalCount;
        private bool suspendAutoRefresh;
        private bool isLoading;

        /// <summary>
        /// Constructeur utilisé par le Windows Forms Designer.
        /// </summary>
        public PaiementListForm()
            : this(null, null)
        {
        }

        /// <summary>
        /// Constructeur principal utilisé à l’exécution.
        /// Les dépendances peuvent être nulles uniquement en mode design.
        /// </summary>
        public PaiementListForm(
            IRechercherPaiementsParDateHandler handler,
            IServiceProvider serviceProvider)
        {
            this.handler = handler;
            this.serviceProvider = serviceProvider;

            isDesignMode = LicenseManager.UsageMode == LicenseUsageMode.Designtime;

            paiementsBinding = new BindingList<PaiementListItemDto>();

            searchDebounceTimer = new Timer();
            searchDebounceTimer.Interval = SearchDebounceMilliseconds;

            InitializeComponent();

            dgvPaiements.AutoGenerateColumns = false;
            dgvPaiements.DataSource = paiementsBinding;

            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;
            FormClosed += PaiementListForm_FormClosed;
            Load += PaiementListForm_Load;

            if (isDesignMode)
                return;

            if (handler == null)
                throw new ArgumentNullException(nameof(handler));

            if (serviceProvider == null)
                throw new ArgumentNullException(nameof(serviceProvider));

            ConfigurerRuntime();
        }

        private void ConfigurerRuntime()
        {
            ConfigurerTheme();
            InitialiserGrille();
            InitialiserValeursParDefaut();
        }

        private bool IsDesignTime()
        {
            return isDesignMode ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }

        private void PaiementListForm_Load(object sender, EventArgs e)
        {
            if (IsDesignTime() || handler == null)
                return;

            pageIndex = 0;
            ChargerPaiements();
        }

        private void PaiementListForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            searchDebounceTimer.Stop();
            searchDebounceTimer.Tick -= SearchDebounceTimer_Tick;
            searchDebounceTimer.Dispose();
        }

        private void ConfigurerTheme()
        {
            if (IsDesignTime())
                return;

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
                    pnlTotalPaiements,
                    pnlTotalEncaisse,
                    pnlResteGlobal,
                    pnlDernierPaiement
                },
                new Label[]
                {
                    lblRecherche,
                    lblAu
                },
                new Label[]
                {
                    lblTotalPaiements,
                    lblTotalEncaisse,
                    lblResteGlobal,
                    lblDernierPaiement
                },
                new Label[]
                {
                    lblTotalPaiementsValeur,
                    lblTotalEncaisseValeur,
                    lblResteGlobalValeur,
                    lblDernierPaiementValeur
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
                    dgvPaiements
                },
                new Button[]
                {
                    btnAjouter
                },
                new Button[]
                {
                    btnPrecedent,
                    btnSuivant
                },
                lblStatut);

            lblTitre.Text = "Historique des paiements";
            lblSousTitre.Text = "Recherchez, filtrez et consultez les paiements enregistrés.";

            lblRecherche.Text = "Recherche";
            lblAu.Text = "Au";

            btnPrecedent.Text = "Précédent";
            btnSuivant.Text = "Suivant";
            btnAjouter.Text = "Nouveau paiement";

            lblTotalPaiements.Text = "Total paiements";
            lblTotalEncaisse.Text = "Total encaissé";
            lblResteGlobal.Text = "Reste global";
            lblDernierPaiement.Text = "Dernier paiement";

            lblStatut.ForeColor = UiThemeColors.TextSecondary;
            lblStatut.Font = UiFonts.Caption;
            lblStatut.BackColor = Color.Transparent;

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
            if (IsDesignTime())
                return;

            ThemeManager.Instance.ApplyToDataGridView(dgvPaiements);

            dgvPaiements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPaiements.MultiSelect = false;
            dgvPaiements.ReadOnly = true;
            dgvPaiements.AllowUserToAddRows = false;
            dgvPaiements.AllowUserToDeleteRows = false;
            dgvPaiements.AllowUserToResizeRows = false;
            dgvPaiements.RowHeadersVisible = false;
            dgvPaiements.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvPaiements.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            dgvPaiements.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            dgvPaiements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvPaiements.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvPaiements.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPaiements.BorderStyle = BorderStyle.None;
            dgvPaiements.EnableHeadersVisualStyles = false;
            dgvPaiements.ScrollBars = ScrollBars.Both;
            dgvPaiements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvPaiements.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            dgvPaiements.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            dgvPaiements.DefaultCellStyle.Font = UiFonts.GridCell;

            dgvPaiements.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            dgvPaiements.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colDatePaiement.DefaultCellStyle.Format = "dd/MM/yyyy";
            colDatePaiement.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colDateActe.DefaultCellStyle.Format = "dd/MM/yyyy";
            colDateActe.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colMontant.DefaultCellStyle.Format = "N2";
            colMontant.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colResteApresPaiement.DefaultCellStyle.Format = "N2";
            colResteApresPaiement.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colPatientNom.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPatientNom.MinimumWidth = 180;

            colTypeDeSoins.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTypeDeSoins.MinimumWidth = 180;

            colModePaiement.Width = 110;
            colUtilisateurNom.Width = 140;
            colPatientCin.Width = 120;
        }

        private void InitialiserValeursParDefaut()
        {
            if (IsDesignTime())
                return;

            suspendAutoRefresh = true;

            try
            {
                txtRecherche.Clear();

                chkFiltrerParDate.Checked = true;

                dtpDu.Value = DateTime.Today;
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

        private void ChargerPaiements()
        {
            if (IsDesignTime() || handler == null || isLoading)
                return;

            isLoading = true;

            try
            {
                DateTime? du = chkFiltrerParDate.Checked
                    ? (DateTime?)dtpDu.Value.Date
                    : null;

                DateTime? au = chkFiltrerParDate.Checked
                    ? (DateTime?)dtpAu.Value.Date
                    : null;

                IEnumerable<PaiementListItemDto> source = handler.Handle(
                    new RechercherPaiementsParPeriodeQuery(du, au));

                List<PaiementListItemDto> result = source != null
                    ? source.Where(x => x != null).ToList()
                    : new List<PaiementListItemDto>();

                string search = txtRecherche.Text != null
                    ? txtRecherche.Text.Trim()
                    : string.Empty;

                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.ToLowerInvariant();

                    result = result
                        .Where(x =>
                            Contient(x.PatientNom, search) ||
                            Contient(x.PatientCin, search) ||
                            Contient(x.TypeDeSoins, search) ||
                            Contient(x.ModePaiementTexte, search) ||
                            Contient(x.UtilisateurNom, search))
                        .ToList();
                }

                totalCount = result.Count;

                int pageCount = Math.Max(
                    1,
                    (int)Math.Ceiling(totalCount / (double)PageSize));

                if (pageIndex >= pageCount)
                    pageIndex = pageCount - 1;

                paiementsCache = result;

                List<PaiementListItemDto> pageItems = result
                    .Skip(pageIndex * PageSize)
                    .Take(PageSize)
                    .ToList();

                RafraichirBinding(pageItems);
                MettreAJourIndicateurs(result);
                MettreAJourPagination(pageItems.Count);
            }
            catch (Exception ex)
            {
                ReinitialiserAffichage();

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Historique des paiements",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
                MettreAJourNavigation();
            }
        }

        private static bool Contient(string value, string search)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                value.ToLowerInvariant().Contains(search);
        }

        private void RafraichirBinding(IList<PaiementListItemDto> items)
        {
            paiementsBinding.RaiseListChangedEvents = false;

            try
            {
                paiementsBinding.Clear();

                foreach (PaiementListItemDto item in items ?? new List<PaiementListItemDto>())
                {
                    paiementsBinding.Add(item);
                }
            }
            finally
            {
                paiementsBinding.RaiseListChangedEvents = true;
                paiementsBinding.ResetBindings();
            }

            dgvPaiements.ClearSelection();

            if (dgvPaiements.Rows.Count > 0)
                dgvPaiements.Rows[0].Selected = true;
        }

        private void ReinitialiserAffichage()
        {
            paiementsBinding.Clear();
            paiementsCache.Clear();

            totalCount = 0;

            lblTotalPaiementsValeur.Text = "0";
            lblTotalEncaisseValeur.Text = "0,00";
            lblResteGlobalValeur.Text = "0,00";
            lblDernierPaiementValeur.Text = "-";

            lblStatut.Text = "Page 1 - 0 à 0 sur 0";

            btnPrecedent.Enabled = false;
            btnSuivant.Enabled = false;

            MettreAJourEtatActions();
        }

        private void MettreAJourIndicateurs(IEnumerable<PaiementListItemDto> items)
        {
            List<PaiementListItemDto> list = (items ?? Enumerable.Empty<PaiementListItemDto>())
                .ToList();

            lblTotalPaiementsValeur.Text = list.Count.ToString("N0");
            lblTotalEncaisseValeur.Text = list.Sum(x => x.Montant).ToString("N2");
            lblResteGlobalValeur.Text = list.Sum(x => x.ResteApresPaiement).ToString("N2");

            lblDernierPaiementValeur.Text = list.Any()
                ? list.Max(x => x.DatePaiement).ToString("dd/MM/yyyy")
                : "-";
        }

        private void MettreAJourPagination(int pageItemCount)
        {
            if (totalCount == 0)
            {
                lblStatut.Text = "Aucun paiement trouvé";
                return;
            }

            int start = (pageIndex * PageSize) + 1;
            int end = start + pageItemCount - 1;

            lblStatut.Text = string.Format(
                "Page {0} - {1} à {2} sur {3}",
                pageIndex + 1,
                start,
                end,
                totalCount);
        }

        private void MettreAJourNavigation()
        {
            bool enabled = !isLoading && totalCount > 0;

            btnPrecedent.Enabled = enabled && pageIndex > 0;
            btnSuivant.Enabled = enabled && (pageIndex + 1) * PageSize < totalCount;
        }

        private void MettreAJourEtatActions()
        {
            bool selected = ObtenirSelection() != null;
        }

        private void DemarrerRechercheDifferee()
        {
            if (suspendAutoRefresh || isLoading)
                return;

            pageIndex = 0;

            searchDebounceTimer.Stop();
            searchDebounceTimer.Start();
        }

        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
        {
            searchDebounceTimer.Stop();

            if (!suspendAutoRefresh)
                ChargerPaiements();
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
                ChargerPaiements();
            }
        }

        private void DtpDu_ValueChanged(object sender, EventArgs e)
        {
            if (!suspendAutoRefresh)
                DemarrerRechercheDifferee();
        }

        private void DtpAu_ValueChanged(object sender, EventArgs e)
        {
            if (!suspendAutoRefresh)
                DemarrerRechercheDifferee();
        }

        private void BtnPrecedent_Click(object sender, EventArgs e)
        {
            if (isLoading || pageIndex <= 0)
                return;

            pageIndex--;
            ChargerPaiements();
        }

        private void BtnSuivant_Click(object sender, EventArgs e)
        {
            if (isLoading || (pageIndex + 1) * PageSize >= totalCount)
                return;

            pageIndex++;
            ChargerPaiements();
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            MainForm mainForm = Parent == null
                ? null
                : Parent.FindForm() as MainForm;

            if (mainForm != null && !mainForm.IsDisposed)
            {
                mainForm.OuvrirActeFactureListForm();
                return;
            }

            if (serviceProvider == null)
            {
                AfficherMessage("Le conteneur de dépendances est indisponible.");
                return;
            }

            try
            {
                ActeFactureListForm form = serviceProvider.GetService(
                    typeof(ActeFactureListForm)) as ActeFactureListForm;

                if (form == null)
                {
                    AfficherMessage("Le module de facturation est indisponible.");
                    return;
                }

                using (form)
                {
                    form.ShowDialog(this);
                }

                pageIndex = 0;
                ChargerPaiements();
            }
            catch (Exception ex)
            {
                AfficherMessage(
                    "Erreur lors de l’ouverture du module de facturation : " + ex.Message);
            }
        }

        private void DgvPaiements_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            AfficherSelection();
        }

        private void DgvPaiements_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourEtatActions();
        }

        private void AfficherMessage(string message)
        {
            MessageBox.Show(
                this,
                message,
                "Historique des paiements",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void AfficherSelection()
        {
            PaiementListItemDto item = ObtenirSelection();

            if (item == null)
            {
                AfficherMessage("Veuillez sélectionner un paiement.");
                return;
            }

            MessageBox.Show(
                this,
                string.Format(
                    "Paiement {0} - {1} - {2:N2}",
                    item.Id,
                    item.PatientNom,
                    item.Montant),
                "Détail paiement",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private PaiementListItemDto ObtenirSelection()
        {
            return dgvPaiements.CurrentRow != null
                ? dgvPaiements.CurrentRow.DataBoundItem as PaiementListItemDto
                : null;
        }
    }
}