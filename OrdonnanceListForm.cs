using MedDeskPRO.Domain.Common;
using MedDeskPRO.Domain.Enums;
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
    public partial class OrdonnanceListForm : Form
    {
        private const int PageSize = 18;
        private const int SearchDebounceMilliseconds = 350;

        private readonly IOrdonnanceAppService ordonnanceAppService;
        private readonly IServiceProvider serviceProvider;
        private readonly BindingList<OrdonnanceListItemDto> ordonnancesBinding;
        private readonly Timer searchDebounceTimer;

        private int pageIndex;
        private int totalCount;
        private int? patientIdFiltre;
        private bool suspendAutoRefresh;
        private bool isLoading;

        public OrdonnanceListForm(
            IOrdonnanceAppService ordonnanceAppService,
            IServiceProvider serviceProvider)
        {
            this.ordonnanceAppService = ordonnanceAppService
                ?? throw new ArgumentNullException(nameof(ordonnanceAppService));

            this.serviceProvider = serviceProvider
                ?? throw new ArgumentNullException(nameof(serviceProvider));

            ordonnancesBinding = new BindingList<OrdonnanceListItemDto>();
            searchDebounceTimer = new Timer();

            InitializeComponent();

            dgvOrdonnances.AutoGenerateColumns = false;
            dgvOrdonnances.DataSource = ordonnancesBinding;

            searchDebounceTimer.Interval = SearchDebounceMilliseconds;
            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            ConfigurerTheme();
            InitialiserGrille();
            InitialiserValeursParDefaut();
        }

        private void OrdonnanceListForm_Load(object sender, EventArgs e)
        {
            pageIndex = 0;
            ChargerOrdonnances();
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
                    pnlTotalOrdonnances,
                    pnlBrouillon,
                    pnlFinalisees,
                    pnlAnnulees
                },
                new Label[]
                {
                    lblRecherche,
                    lblStatut,
                    lblAu
                },
                new Label[]
                {
                    lblTotalOrdonnances,
                    lblBrouillons,
                    lblFinalisees,
                    lblAnnulees
                },
                new Label[]
                {
                    lblTotalOrdonnancesValeur,
                    lblBrouillonsValeur,
                    lblFinaliseesValeur,
                    lblAnnuleesValeur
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
                    dgvOrdonnances
                },
                new Button[]
                {
                    btnNouveau
                },
                new Button[]
                {
                    btnPrev,
                    btnNext,
                    btnModifier,
                    btnAnnuler
                },
                lblPageInfo);

            lblTitre.Text = "Gestion des ordonnances";
            lblSousTitre.Text =
                "Recherchez, consultez et gérez les ordonnances du cabinet.";

            lblRecherche.Text = "Recherche";
            lblStatut.Text = "Statut";
            lblAu.Text = "Au";

            btnPrev.Text = "Précédent";
            btnNext.Text = "Suivant";
            btnNouveau.Text = "Nouvelle ordonnance";
            btnModifier.Text = "Modifier";
            btnAnnuler.Text = "Annuler";

            lblTotalOrdonnances.Text = "Total ordonnances";
            lblBrouillons.Text = "Brouillons";
            lblFinalisees.Text = "Finalisées";
            lblAnnulees.Text = "Annulées";

            chkFiltreDate.BackColor = Color.Transparent;
            chkFiltreDate.ForeColor = UiThemeColors.TextPrimary;
            chkFiltreDate.Font = UiFonts.Body;

            tlpFiltres.BackColor = Color.Transparent;
            tlpFiltres.ForeColor = UiThemeColors.TextPrimary;
            tlpFiltres.Margin = Padding.Empty;
            tlpFiltres.Padding = Padding.Empty;
        }

        private void InitialiserValeursParDefaut()
        {
            InitialiserComboStatut();
            ReinitialiserFiltres(false);
            ReinitialiserAffichage();
        }

        private void InitialiserComboStatut()
        {
            if (cmbStatut == null)
                return;

            suspendAutoRefresh = true;

            try
            {
                cmbStatut.BeginUpdate();
                cmbStatut.DataSource = null;
                cmbStatut.Items.Clear();

                List<StatutFilterItem> items =
                    new List<StatutFilterItem>
                    {
                        new StatutFilterItem(null, "Tous")
                    };

                foreach (StatutOrdonnance statut in
                    Enum.GetValues(typeof(StatutOrdonnance)))
                {
                    items.Add(new StatutFilterItem(
                        statut,
                        ObtenirLibelleStatut(statut)));
                }

                cmbStatut.DisplayMember =
                    nameof(StatutFilterItem.Text);

                cmbStatut.ValueMember =
                    nameof(StatutFilterItem.Value);

                cmbStatut.DataSource = items;
                cmbStatut.SelectedIndex = 0;
            }
            finally
            {
                cmbStatut.EndUpdate();
                suspendAutoRefresh = false;
            }
        }

        private static string ObtenirLibelleStatut(
            StatutOrdonnance statut)
        {
            switch (statut)
            {
                case StatutOrdonnance.Brouillon:
                    return "Brouillon";

                case StatutOrdonnance.Finalisee:
                    return "Finalisée";

                case StatutOrdonnance.Annulee:
                    return "Annulée";

                case StatutOrdonnance.Imprimee:
                    return "Imprimée";

                default:
                    return statut.ToString();
            }
        }

        private void ReinitialiserFiltres(bool recharger)
        {
            suspendAutoRefresh = true;

            try
            {
                searchDebounceTimer.Stop();

                txtRecherche.Clear();

                if (cmbStatut.Items.Count > 0)
                    cmbStatut.SelectedIndex = 0;

                chkFiltreDate.Checked = true;

                dtpDu.Value = DateTime.Today.AddMonths(-3);
                dtpAu.Value = DateTime.Today;

                SynchroniserEtatFiltreDate();
            }
            finally
            {
                suspendAutoRefresh = false;
            }

            pageIndex = 0;

            if (recharger)
                ChargerOrdonnances();
        }

        private void InitialiserGrille()
        {
            ThemeManager.Instance.ApplyToDataGridView(dgvOrdonnances);

            dgvOrdonnances.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrdonnances.MultiSelect = false;
            dgvOrdonnances.ReadOnly = true;

            dgvOrdonnances.AllowUserToAddRows = false;
            dgvOrdonnances.AllowUserToDeleteRows = false;
            dgvOrdonnances.AllowUserToResizeRows = false;

            dgvOrdonnances.RowHeadersVisible = false;
            dgvOrdonnances.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvOrdonnances.RowTemplate.Height =
                UiMetrics.Grid.RowHeight;

            dgvOrdonnances.ColumnHeadersHeight =
                UiMetrics.Grid.ColumnHeadersHeight;

            dgvOrdonnances.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvOrdonnances.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            dgvOrdonnances.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvOrdonnances.BorderStyle = BorderStyle.None;
            dgvOrdonnances.EnableHeadersVisualStyles = false;
            dgvOrdonnances.ScrollBars = ScrollBars.Both;

            dgvOrdonnances.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvOrdonnances.DefaultCellStyle.SelectionBackColor =
                UiThemeColors.ListSelectionBackground;

            dgvOrdonnances.DefaultCellStyle.SelectionForeColor =
                UiThemeColors.ListSelectionForeground;

            dgvOrdonnances.DefaultCellStyle.Font =
                UiFonts.GridCell;

            dgvOrdonnances.ColumnHeadersDefaultCellStyle.Font =
                UiFonts.GridHeader;

            dgvOrdonnances.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            colDate.DefaultCellStyle.Format = "dd/MM/yyyy";
            colDate.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            colModeleId.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            colStatut.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            colPatient.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            colPatient.MinimumWidth = 240;

            colDate.Width = 110;
            colModeleId.Width = 100;
            colStatut.Width = 130;

            colResume.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            colResume.MinimumWidth = 260;
        }

        private void ReinitialiserAffichage()
        {
            ordonnancesBinding.Clear();

            totalCount = 0;

            lblTotalOrdonnancesValeur.Text = "0";
            lblBrouillonsValeur.Text = "0";
            lblFinaliseesValeur.Text = "0";
            lblAnnuleesValeur.Text = "0";

            lblPageInfo.Text = "Aucun résultat";

            btnPrev.Enabled = false;
            btnNext.Enabled = false;

            MettreAJourEtatActions();
        }

        private void SynchroniserEtatFiltreDate()
        {
            bool actif = chkFiltreDate.Checked;

            dtpDu.Enabled = actif;
            dtpAu.Enabled = actif;
        }

        private void TxtRecherche_TextChanged(
            object sender,
            EventArgs e)
        {
            DemarrerRechercheDifferee();
        }

        private void cmbStatut_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (suspendAutoRefresh)
                return;

            searchDebounceTimer.Stop();

            pageIndex = 0;
            ChargerOrdonnances();
        }

        private void ChkFiltreDate_CheckedChanged(
            object sender,
            EventArgs e)
        {
            SynchroniserEtatFiltreDate();

            if (suspendAutoRefresh)
                return;

            searchDebounceTimer.Stop();

            pageIndex = 0;
            ChargerOrdonnances();
        }

        private void DtpDu_ValueChanged(
            object sender,
            EventArgs e)
        {
            if (suspendAutoRefresh || !chkFiltreDate.Checked)
                return;

            DemarrerRechercheDifferee();
        }

        private void DtpAu_ValueChanged(
            object sender,
            EventArgs e)
        {
            if (suspendAutoRefresh || !chkFiltreDate.Checked)
                return;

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

        private void SearchDebounceTimer_Tick(
            object sender,
            EventArgs e)
        {
            searchDebounceTimer.Stop();

            if (suspendAutoRefresh)
                return;

            pageIndex = 0;
            ChargerOrdonnances();
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (isLoading || pageIndex <= 0)
                return;

            searchDebounceTimer.Stop();

            pageIndex--;
            ChargerOrdonnances();
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (isLoading || totalCount <= 0)
                return;

            int lastPageIndex = (totalCount - 1) / PageSize;

            if (pageIndex >= lastPageIndex)
                return;

            searchDebounceTimer.Stop();

            pageIndex++;
            ChargerOrdonnances();
        }

        private OrdonnanceSearchCriteria ConstruireCriteria()
        {
            DateTime? du = null;
            DateTime? au = null;

            if (chkFiltreDate != null && chkFiltreDate.Checked)
            {
                du = dtpDu.Value.Date;

                au = dtpAu.Value.Date;

                if (du.Value > au.Value)
                {
                    DateTime temp = du.Value;
                    du = au;
                    au = temp;
                }
            }

            StatutOrdonnance? statut = null;

            if (cmbStatut != null &&
                cmbStatut.SelectedItem is StatutFilterItem)
            {
                StatutFilterItem selectedItem =
                    (StatutFilterItem)cmbStatut.SelectedItem;

                statut = selectedItem.Value;
            }

            string texte = txtRecherche != null &&
                !string.IsNullOrWhiteSpace(txtRecherche.Text)
                ? txtRecherche.Text.Trim()
                : null;

            return new OrdonnanceSearchCriteria
            {
                PatientId = patientIdFiltre,
                Texte = texte,
                Du = du,
                Au = au,
                Statut = statut
            };
        }

        private void ChargerOrdonnances()
        {
            if (isLoading)
                return;

            isLoading = true;
            UseWaitCursor = true;

            btnPrev.Enabled = false;
            btnNext.Enabled = false;

            try
            {
                OrdonnanceSearchCriteria criteria =
                    ConstruireCriteria();

                PagedResult<OrdonnanceListItemDto> result =
                    ordonnanceAppService.Rechercher(
                        criteria,
                        pageIndex,
                        PageSize);

                totalCount = result != null
                    ? Math.Max(0, result.TotalCount)
                    : 0;

                if (totalCount > 0)
                {
                    int lastPageIndex =
                        (totalCount - 1) / PageSize;

                    if (pageIndex > lastPageIndex)
                    {
                        pageIndex = lastPageIndex;

                        result = ordonnanceAppService.Rechercher(
                            criteria,
                            pageIndex,
                            PageSize);

                        totalCount = result != null
                            ? Math.Max(0, result.TotalCount)
                            : 0;
                    }
                }

                if (totalCount == 0)
                    pageIndex = 0;

                List<OrdonnanceListItemDto> items =
                    result != null && result.Items != null
                        ? result.Items
                            .Where(x => x != null)
                            .ToList()
                        : new List<OrdonnanceListItemDto>();

                RafraichirBinding(items);
                AfficherIndicateurs(criteria);
                MettreAJourEtatActions();
            }
            catch (Exception ex)
            {
                pageIndex = 0;
                ReinitialiserAffichage();

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Erreur de recherche",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
                UseWaitCursor = false;

                MettreAJourPagination(ordonnancesBinding.Count);
            }
        }

        private sealed class StatutFilterItem
        {
            public StatutOrdonnance? Value { get; }

            public string Text { get; }

            public StatutFilterItem(
                StatutOrdonnance? value,
                string text)
            {
                Value = value;
                Text = text;
            }

            public override string ToString()
            {
                return Text ?? string.Empty;
            }
        }

        private void RafraichirBinding(
            IList<OrdonnanceListItemDto> items)
        {
            ordonnancesBinding.RaiseListChangedEvents = false;

            try
            {
                ordonnancesBinding.Clear();

                if (items != null)
                {
                    foreach (OrdonnanceListItemDto item in items)
                        ordonnancesBinding.Add(item);
                }
            }
            finally
            {
                ordonnancesBinding.RaiseListChangedEvents = true;
                ordonnancesBinding.ResetBindings();
            }

            dgvOrdonnances.ClearSelection();

            if (dgvOrdonnances.Rows.Count > 0)
            {
                dgvOrdonnances.Rows[0].Selected = true;

                DataGridViewCell cell = dgvOrdonnances.Rows[0]
                    .Cells
                    .Cast<DataGridViewCell>()
                    .FirstOrDefault(x => x.Visible);

                if (cell != null)
                    dgvOrdonnances.CurrentCell = cell;
            }
        }

        private void AfficherIndicateurs(
            OrdonnanceSearchCriteria criteria)
        {
            if (criteria == null)
                criteria = new OrdonnanceSearchCriteria();

            OrdonnanceStatisticsDto statistiques =
                ordonnanceAppService.ObtenirStatistiques(criteria);

            if (statistiques == null)
            {
                lblTotalOrdonnancesValeur.Text = "0";
                lblBrouillonsValeur.Text = "0";
                lblFinaliseesValeur.Text = "0";
                lblAnnuleesValeur.Text = "0";

                return;
            }

            lblTotalOrdonnancesValeur.Text =
                statistiques.TotalOrdonnances.ToString("N0");

            lblBrouillonsValeur.Text =
                statistiques.Brouillons.ToString("N0");

            lblFinaliseesValeur.Text =
                statistiques.Finalisees.ToString("N0");

            lblAnnuleesValeur.Text =
                statistiques.Annulees.ToString("N0");
        }

        private void MettreAJourPagination(int pageItemCount)
        {
            if (totalCount <= 0)
            {
                lblPageInfo.Text = "Aucun résultat";

                btnPrev.Enabled = false;
                btnNext.Enabled = false;

                return;
            }

            int lastPageIndex = (totalCount - 1) / PageSize;
            int totalPages = lastPageIndex + 1;

            if (pageItemCount <= 0)
            {
                lblPageInfo.Text = string.Format(
                    "Page {0} sur {1} - aucun élément sur cette page ({2} résultats)",
                    pageIndex + 1,
                    totalPages,
                    totalCount);
            }
            else
            {
                int start = (pageIndex * PageSize) + 1;

                int end = Math.Min(
                    totalCount,
                    start + pageItemCount - 1);

                lblPageInfo.Text = string.Format(
                    "Page {0} sur {1} - {2} à {3} sur {4}",
                    pageIndex + 1,
                    totalPages,
                    start,
                    end,
                    totalCount);
            }

            btnPrev.Enabled =
                !isLoading && pageIndex > 0;

            btnNext.Enabled =
                !isLoading && pageIndex < lastPageIndex;
        }

        private OrdonnanceListItemDto ObtenirSelection()
        {
            return dgvOrdonnances.CurrentRow != null
                ? dgvOrdonnances.CurrentRow.DataBoundItem
                    as OrdonnanceListItemDto
                : null;
        }

        private void MettreAJourEtatActions()
        {
            OrdonnanceListItemDto selection = ObtenirSelection();
            bool hasSelection = selection != null;

            btnNouveau.Enabled = true;
            btnModifier.Enabled = hasSelection;

            btnAnnuler.Enabled = hasSelection &&
                selection.Statut != StatutOrdonnance.Annulee &&
                selection.Statut != StatutOrdonnance.Imprimee;
        }

        private void dgvOrdonnances_SelectionChanged(
            object sender,
            EventArgs e)
        {
            MettreAJourEtatActions();
        }

        private void dgvOrdonnances_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            btnModifier_Click(sender, EventArgs.Empty);
        }

        private OrdonnanceEditForm CreerFormulaireEdition()
        {
            return serviceProvider.GetRequiredService<OrdonnanceEditForm>();
        }

        private void btnNouveau_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using (OrdonnanceEditForm form =
                    CreerFormulaireEdition())
                {
                    form.ChargerPourCreation();

                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        pageIndex = 0;
                        ChargerOrdonnances();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Ordonnances",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(
            object sender,
            EventArgs e)
        {
            OrdonnanceListItemDto selection = ObtenirSelection();

            if (selection == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner une ordonnance.",
                    "Ordonnances",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                using (OrdonnanceEditForm form =
                    CreerFormulaireEdition())
                {
                    form.ChargerPourEdition(selection.Id);

                    if (form.ShowDialog(this) == DialogResult.OK)
                        ChargerOrdonnances();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Ordonnances",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(
            object sender,
            EventArgs e)
        {
            OrdonnanceListItemDto selection = ObtenirSelection();

            if (selection == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner une ordonnance.",
                    "Ordonnances",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (MessageBox.Show(
                this,
                "Annuler définitivement cette ordonnance ?",
                "Confirmation annulation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                ordonnanceAppService.Annuler(selection.Id);

                ChargerOrdonnances();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Ordonnances",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void ChargerPourPatient(int patientId)
        {
            patientIdFiltre = patientId > 0
                ? (int?)patientId
                : null;

            pageIndex = 0;

            suspendAutoRefresh = true;

            try
            {
                chkFiltreDate.Checked = false;
                SynchroniserEtatFiltreDate();
            }
            finally
            {
                suspendAutoRefresh = false;
            }

            ChargerOrdonnances();
        }
    }
}