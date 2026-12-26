using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    /// <summary>
    /// Liste principale des modèles d’ordonnance.
    /// Structure standard MedDeskPRO : en-tête, filtres, indicateurs, grille et pied de page.
    /// </summary>
    public partial class ModeleOrdonnanceListForm : Form
    {
        private const int SearchDebounceMilliseconds = 350;
        private const int PageSize = 10;

        private readonly IModeleOrdonnanceAppService modeleAppService;
        private readonly BindingList<ModeleOrdonnanceDto> modelesBinding;
        private readonly Timer searchDebounceTimer;

        private int pageIndex;
        private int totalCount;
        private bool suspendAutoRefresh;
        private bool isLoading;

        public ModeleOrdonnanceDto Selection
        {
            get
            {
                return dgvModeles.CurrentRow != null
                    ? dgvModeles.CurrentRow.DataBoundItem as ModeleOrdonnanceDto
                    : null;
            }
        }

        public ModeleOrdonnanceListForm(IModeleOrdonnanceAppService modeleAppService)
        {
            if (modeleAppService == null)
                throw new ArgumentNullException(nameof(modeleAppService));

            this.modeleAppService = modeleAppService;
            modelesBinding = new BindingList<ModeleOrdonnanceDto>();

            InitializeComponent();

            dgvModeles.AutoGenerateColumns = false;
            dgvModeles.DataSource = modelesBinding;

            searchDebounceTimer = new Timer();
            searchDebounceTimer.Interval = SearchDebounceMilliseconds;
            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            ConfigurerTheme();
            InitialiserGrille();
            InitialiserValeursParDefaut();
        }

        private void ModeleOrdonnanceListForm_Load(object sender, EventArgs e)
        {
            ChargerListe();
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
                    pnlTotalModeles,
                    pnlModelesActifs,
                    pnlModelesInactifs,
                    pnlModelesAvecLogo
                },
                new Label[]
                {
                    lblRecherche,
                    lblEtat
                },
                new Label[]
                {
                    lblTotalModeles,
                    lblModelesActifs,
                    lblModelesInactifs,
                    lblModelesAvecLogo
                },
                new Label[]
                {
                    lblTotalModelesValeur,
                    lblModelesActifsValeur,
                    lblModelesInactifsValeur,
                    lblModelesAvecLogoValeur
                },
                new TextBoxBase[]
                {
                    txtRecherche
                },
                new DateTimePicker[0],
                new DataGridView[]
                {
                    dgvModeles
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
                    btnToggleActif
                },
                lblPageInfo);

            lblTitre.Text = "Modèles d’ordonnance";
            lblSousTitre.Text = "Consultez, recherchez et gérez les modèles utilisés pour les prescriptions du cabinet.";

            lblRecherche.Text = "Recherche";
            lblEtat.Text = "Filtres rapides";
            chkActifsSeuls.Text = "Actifs seulement";

            btnNouveau.Text = "Nouveau modèle";
            btnModifier.Text = "Modifier";
            btnToggleActif.Text = "Activer / Désactiver";
            btnPrev.Text = "Précédent";
            btnNext.Text = "Suivant";

            lblTotalModeles.Text = "Modèles";
            lblModelesActifs.Text = "Modèles actifs";
            lblModelesInactifs.Text = "Modèles inactifs";
            lblModelesAvecLogo.Text = "Avec logo";

            chkActifsSeuls.BackColor = System.Drawing.Color.Transparent;
            chkActifsSeuls.ForeColor = UiThemeColors.TextPrimary;
            chkActifsSeuls.Font = UiFonts.Body;

            tlpFiltres.BackColor = System.Drawing.Color.Transparent;
            tlpFiltres.ForeColor = UiThemeColors.TextPrimary;
            tlpFiltres.Margin = Padding.Empty;
            tlpFiltres.Padding = Padding.Empty;
        }

        private void InitialiserValeursParDefaut()
        {
            suspendAutoRefresh = true;

            try
            {
                searchDebounceTimer.Stop();

                txtRecherche.Clear();
                chkActifsSeuls.Checked = true;

                totalCount = 0;

                lblTotalModelesValeur.Text = "0";
                lblModelesActifsValeur.Text = "0";
                lblModelesInactifsValeur.Text = "0";
                lblModelesAvecLogoValeur.Text = "0";
                lblPageInfo.Text = "0 modèle affiché";

                btnPrev.Enabled = false;
                btnNext.Enabled = false;
            }
            finally
            {
                suspendAutoRefresh = false;
            }

            MettreAJourActions();
        }

        private void InitialiserGrille()
        {
            ThemeManager.Instance.ApplyToDataGridView(dgvModeles);

            dgvModeles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvModeles.MultiSelect = false;
            dgvModeles.ReadOnly = true;
            dgvModeles.AllowUserToAddRows = false;
            dgvModeles.AllowUserToDeleteRows = false;
            dgvModeles.AllowUserToResizeRows = false;
            dgvModeles.RowHeadersVisible = false;
            dgvModeles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvModeles.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            dgvModeles.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            dgvModeles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvModeles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvModeles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvModeles.BorderStyle = BorderStyle.None;
            dgvModeles.EnableHeadersVisualStyles = false;

            dgvModeles.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            dgvModeles.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            dgvModeles.DefaultCellStyle.Font = UiFonts.GridCell;

            dgvModeles.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            dgvModeles.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colId.Visible = false;
            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colActif.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colLogopath.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colLogopath.MinimumWidth = 180;

            colTexteEntete.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTexteEntete.MinimumWidth = 260;

            colTextePied.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTextePied.MinimumWidth = 260;
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            DemarrerRechercheDifferee();
        }

        private void chkActifsSeuls_CheckedChanged(object sender, EventArgs e)
        {
            if (suspendAutoRefresh)
                return;

            searchDebounceTimer.Stop();
            ChargerListe();
        }

        private void DemarrerRechercheDifferee()
        {
            if (suspendAutoRefresh || isLoading)
                return;

            searchDebounceTimer.Stop();
            searchDebounceTimer.Start();
        }

        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
        {
            searchDebounceTimer.Stop();

            if (suspendAutoRefresh)
                return;

            ChargerListe();
        }

        private void BtnActualiser_Click(object sender, EventArgs e)
        {
            searchDebounceTimer.Stop();
            ChargerListe();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (isLoading || pageIndex <= 0)
                return;

            searchDebounceTimer.Stop();
            pageIndex--;
            ChargerListe();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int lastPageIndex = (int)Math.Ceiling((double)totalCount / PageSize) - 1;

            if (isLoading || pageIndex >= lastPageIndex)
                return;

            searchDebounceTimer.Stop();
            pageIndex++;
            ChargerListe();
        }

        private void BtnRechercher_Click(object sender, EventArgs e)
        {
            BtnActualiser_Click(sender, e);
        }

        private void DgvModeles_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourActions();
        }

        private void DgvModeles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OuvrirEditionSelection();
        }

        private void BtnNouveau_Click(object sender, EventArgs e)
        {
            try
            {
                using (ModeleOrdonnanceEditForm form = Program.ServiceProvider
                    .GetRequiredService<ModeleOrdonnanceEditForm>())
                {
                    form.ChargerPourCreation();

                    if (form.ShowDialog(this) == DialogResult.OK)
                        ChargerListe();
                }
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible d’ouvrir le formulaire de création.", ex);
            }
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            OuvrirEditionSelection();
        }

        private void OuvrirEditionSelection()
        {
            ModeleOrdonnanceDto selection = Selection;

            if (selection == null || selection.Id <= 0)
            {
                AfficherInformation("Veuillez sélectionner un modèle d’ordonnance valide.");
                return;
            }

            try
            {
                using (ModeleOrdonnanceEditForm form = Program.ServiceProvider
                    .GetRequiredService<ModeleOrdonnanceEditForm>())
                {
                    form.ChargerPourEdition(selection.Id);

                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        ChargerListe();
                        SelectionnerModele(selection.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible d’ouvrir le formulaire de modification.", ex);
            }
        }

        private void BtnToggleActif_Click(object sender, EventArgs e)
        {
            ModeleOrdonnanceDto selection = Selection;

            if (selection == null || selection.Id <= 0)
            {
                AfficherInformation("Veuillez sélectionner un modèle d’ordonnance valide.");
                return;
            }

            bool activer = !selection.Actif;
            string action = activer ? "activer" : "désactiver";

            DialogResult confirmation = MessageBox.Show(
                this,
                string.Format(
                    "Voulez-vous vraiment {0} ce modèle d’ordonnance ?",
                    action),
                "Modèles d’ordonnance",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnToggleActif.Enabled = false;

                if (activer)
                    modeleAppService.Activer(selection.Id);
                else
                    modeleAppService.Desactiver(selection.Id);

                ChargerListe();

                if (activer && !chkActifsSeuls.Checked)
                    SelectionnerModele(selection.Id);
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible de modifier l’état du modèle d’ordonnance.", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                MettreAJourActions();
            }
        }

        private void ChargerListe()
        {
            if (isLoading)
                return;

            isLoading = true;
            UseWaitCursor = true;
            Cursor = Cursors.WaitCursor;
            MettreAJourActions();

            try
            {
                IEnumerable<ModeleOrdonnanceDto> result =
                    modeleAppService.RechercherTous(!chkActifsSeuls.Checked);

                List<ModeleOrdonnanceDto> items = result != null
                    ? result
                        .Where(x => x != null)
                        .OrderByDescending(x => x.Actif)
                        .ThenBy(x => x.Id)
                        .ToList()
                    : new List<ModeleOrdonnanceDto>();

                string texte = string.IsNullOrWhiteSpace(txtRecherche.Text)
                    ? null
                    : txtRecherche.Text.Trim();

                if (!string.IsNullOrWhiteSpace(texte))
                {
                    items = items
                        .Where(x =>
                            ContientTexte(x.Logopath, texte) ||
                            ContientTexte(x.TexteEntete, texte) ||
                            ContientTexte(x.TextePied, texte))
                        .ToList();
                }

                totalCount = items.Count;

                RafraichirBinding(items);
                SelectionnerPremiereLigneSiNecessaire();
                MettreAJourIndicateurs(items);
                MettreAJourPagination();
            }
            catch (Exception ex)
            {
                ReinitialiserAffichage();
                AfficherErreur(
                    "Une erreur est survenue lors du chargement des modèles d’ordonnance.",
                    ex);
            }
            finally
            {
                isLoading = false;
                UseWaitCursor = false;
                Cursor = Cursors.Default;
                MettreAJourActions();
            }
        }

        private bool ContientTexte(string valeur, string recherche)
        {
            return !string.IsNullOrWhiteSpace(valeur) &&
                valeur.IndexOf(recherche, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void RafraichirBinding(IList<ModeleOrdonnanceDto> items)
        {
            modelesBinding.RaiseListChangedEvents = false;

            try
            {
                modelesBinding.Clear();

                if (items == null)
                    return;

                foreach (ModeleOrdonnanceDto item in items)
                    modelesBinding.Add(item);
            }
            finally
            {
                modelesBinding.RaiseListChangedEvents = true;
                modelesBinding.ResetBindings();
            }
        }

        private void ReinitialiserAffichage()
        {
            modelesBinding.Clear();

            totalCount = 0;
            dgvModeles.ClearSelection();
            dgvModeles.CurrentCell = null;

            lblTotalModelesValeur.Text = "0";
            lblModelesActifsValeur.Text = "0";
            lblModelesInactifsValeur.Text = "0";
            lblModelesAvecLogoValeur.Text = "0";
            lblPageInfo.Text = "0 modèle affiché";

            btnPrev.Enabled = false;
            btnNext.Enabled = false;
        }

        private void MettreAJourIndicateurs(IList<ModeleOrdonnanceDto> items)
        {
            if (items == null)
                items = new List<ModeleOrdonnanceDto>();

            int actifs = items.Count(x => x.Actif);
            int inactifs = items.Count - actifs;
            int avecLogo = items.Count(x => !string.IsNullOrWhiteSpace(x.Logopath));

            lblTotalModelesValeur.Text = totalCount.ToString("N0");
            lblModelesActifsValeur.Text = actifs.ToString("N0");
            lblModelesInactifsValeur.Text = inactifs.ToString("N0");
            lblModelesAvecLogoValeur.Text = avecLogo.ToString("N0");
        }

        private void MettreAJourPagination()
        {
            lblPageInfo.Text = totalCount == 0
                ? "Aucun modèle trouvé"
                : string.Format(
                    "{0} modèle{1} affiché{1}",
                    totalCount,
                    totalCount > 1 ? "s" : string.Empty);

            btnPrev.Enabled = !isLoading && pageIndex > 0;
            btnNext.Enabled = !isLoading && (pageIndex + 1) * PageSize < totalCount;
        }

        private void SelectionnerPremiereLigneSiNecessaire()
        {
            if (dgvModeles.Rows.Count == 0)
            {
                dgvModeles.ClearSelection();
                dgvModeles.CurrentCell = null;

                return;
            }

            dgvModeles.ClearSelection();

            DataGridViewRow firstRow = dgvModeles.Rows[0];
            DataGridViewCell firstVisibleCell = ObtenirPremiereCelluleVisible(firstRow);

            firstRow.Selected = true;
            dgvModeles.CurrentCell = firstVisibleCell;
        }

        private void SelectionnerModele(int modeleId)
        {
            if (modeleId <= 0)
            {
                SelectionnerPremiereLigneSiNecessaire();
                return;
            }

            dgvModeles.ClearSelection();

            foreach (DataGridViewRow row in dgvModeles.Rows)
            {
                ModeleOrdonnanceDto item = row.DataBoundItem as ModeleOrdonnanceDto;

                if (item == null || item.Id != modeleId)
                    continue;

                row.Selected = true;
                dgvModeles.CurrentCell = ObtenirPremiereCelluleVisible(row);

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

        private void MettreAJourActions()
        {
            ModeleOrdonnanceDto selection = Selection;
            bool hasValidSelection = selection != null && selection.Id > 0;

            btnNouveau.Enabled = !isLoading;
            btnModifier.Enabled = !isLoading && hasValidSelection;
            btnToggleActif.Enabled = !isLoading && hasValidSelection;

            btnToggleActif.Text = selection == null
                ? "Activer / Désactiver"
                : selection.Actif
                    ? "Désactiver"
                    : "Activer";
        }

        private void AfficherInformation(string message)
        {
            MessageBox.Show(
                this,
                message,
                "Modèles d’ordonnance",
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
                "Modèles d’ordonnance",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}