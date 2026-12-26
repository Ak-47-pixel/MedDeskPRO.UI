using MedDeskPRO.Models;
using MedDeskPRO.Services;
using MedDeskPRO.Services.Applica.Interfaces;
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
    /// Liste standardisée des utilisateurs MedDeskPRO.
    /// </summary>
    public partial class UtilisateurListForm : Form
    {
        private const int SearchDebounceMilliseconds = 350;

        private readonly IUtilisateurAppService utilisateurAppService;
        private readonly BindingList<UtilisateurListItemDto> utilisateursBinding;
        private readonly Timer searchDebounceTimer;

        private int totalCount;
        private bool suspendAutoRefresh;
        private bool isLoading;

        public UtilisateurListForm(IUtilisateurAppService utilisateurAppService)
        {
            if (utilisateurAppService == null)
                throw new ArgumentNullException(nameof(utilisateurAppService));

            this.utilisateurAppService = utilisateurAppService;
            utilisateursBinding = new BindingList<UtilisateurListItemDto>();

            InitializeComponent();

            dgvUtilisateurs.AutoGenerateColumns = false;
            dgvUtilisateurs.DataSource = utilisateursBinding;

            searchDebounceTimer = new Timer();
            searchDebounceTimer.Interval = SearchDebounceMilliseconds;
            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            ConfigurerTheme();
            InitialiserGrille();
            InitialiserValeursParDefaut();
        }

        private void UtilisateurListForm_Load(object sender, EventArgs e)
        {
            ChargerUtilisateurs();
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
                    pnlTotalUtilisateurs,
                    pnlAdministrateurs,
                    pnlRolesDistincts,
                    pnlAccesRenseignes
                },
                new Label[]
                {
                    lblRecherche
                },
                new Label[]
                {
                    lblTotalUtilisateurs,
                    lblAdministrateurs,
                    lblRolesDistincts,
                    lblAccesRenseignes
                },
                new Label[]
                {
                    lblTotalUtilisateursValeur,
                    lblAdministrateursValeur,
                    lblRolesDistinctsValeur,
                    lblAccesRenseignesValeur
                },
                new TextBoxBase[]
                {
                    txtRecherche
                },
                new DateTimePicker[0],
                new DataGridView[]
                {
                    dgvUtilisateurs
                },
                new Button[]
                {
                    btnAjouter
                },
                new Button[]
                {
                    btnPrev,
                    btnNext,
                    btnModifier,
                    btnSupprimer
                },
                lblPageInfo);

            lblTitre.Text = "Gestion des utilisateurs";
            lblSousTitre.Text = "Consultez et gérez les comptes, rôles et accès des utilisateurs du cabinet.";

            lblRecherche.Text = "Recherche";

            btnAjouter.Text = "Nouvel utilisateur";
            btnModifier.Text = "Modifier";
            btnSupprimer.Text = "Supprimer";
            btnPrev.Text = "Précédent";
            btnNext.Text = "Suivant";

            lblTotalUtilisateurs.Text = "Utilisateurs";
            lblAdministrateurs.Text = "Administrateurs";
            lblRolesDistincts.Text = "Rôles distincts";
            lblAccesRenseignes.Text = "Accès renseignés";

            tlpFiltres.BackColor = Color.Transparent;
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

                totalCount = 0;

                lblTotalUtilisateursValeur.Text = "0";
                lblAdministrateursValeur.Text = "0";
                lblRolesDistinctsValeur.Text = "0";
                lblAccesRenseignesValeur.Text = "0";
                lblPageInfo.Text = "Aucun utilisateur trouvé";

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
            ThemeManager.Instance.ApplyToDataGridView(dgvUtilisateurs);

            dgvUtilisateurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUtilisateurs.MultiSelect = false;
            dgvUtilisateurs.ReadOnly = true;
            dgvUtilisateurs.AllowUserToAddRows = false;
            dgvUtilisateurs.AllowUserToDeleteRows = false;
            dgvUtilisateurs.AllowUserToResizeRows = false;
            dgvUtilisateurs.RowHeadersVisible = false;
            dgvUtilisateurs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvUtilisateurs.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            dgvUtilisateurs.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            dgvUtilisateurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvUtilisateurs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvUtilisateurs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUtilisateurs.BorderStyle = BorderStyle.None;
            dgvUtilisateurs.EnableHeadersVisualStyles = false;

            dgvUtilisateurs.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            dgvUtilisateurs.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            dgvUtilisateurs.DefaultCellStyle.Font = UiFonts.GridCell;

            dgvUtilisateurs.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            dgvUtilisateurs.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colId.Visible = false;
            colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colUsername.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colRole.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colLastAccess.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colUsername.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colUsername.MinimumWidth = 220;

            colRole.MinimumWidth = 150;
            colLastAccess.MinimumWidth = 170;
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            DemarrerRechercheDifferee();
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

            ChargerUtilisateurs();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            // Le service utilisateur retourne la collection complète :
            // la pagination reste alignée sur le template mais est désactivée.
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // Le service utilisateur retourne la collection complète :
            // la pagination reste alignée sur le template mais est désactivée.
        }

        private void DgvUtilisateurs_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourActions();
        }

        private void DgvUtilisateurs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OuvrirEditionSelection();
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                using (UtilisateurEditForm form = Program.ServiceProvider
                    .GetRequiredService<UtilisateurEditForm>())
                {
                    form.ChargerUtilisateur(null);

                    if (form.ShowDialog(this) == DialogResult.OK)
                        ChargerUtilisateurs();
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
            UtilisateurListItemDto selection = ObtenirSelection();

            if (selection == null || selection.Id <= 0)
            {
                AfficherInformation("Veuillez sélectionner un utilisateur valide.");
                return;
            }

            try
            {
                using (UtilisateurEditForm form = Program.ServiceProvider
                    .GetRequiredService<UtilisateurEditForm>())
                {
                    form.ChargerUtilisateur(selection.Id);

                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        ChargerUtilisateurs();
                        SelectionnerUtilisateur(selection.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible d’ouvrir le formulaire de modification.", ex);
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            UtilisateurListItemDto selection = ObtenirSelection();

            if (selection == null || selection.Id <= 0)
            {
                AfficherInformation("Veuillez sélectionner un utilisateur valide.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                this,
                string.Format(
                    "Voulez-vous vraiment supprimer l’utilisateur {0} ?",
                    selection.Username),
                "Suppression d’un utilisateur",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnSupprimer.Enabled = false;

                utilisateurAppService.Supprimer(selection.Id);
                ChargerUtilisateurs();
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible de supprimer l’utilisateur sélectionné.", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                MettreAJourActions();
            }
        }

        private void ChargerUtilisateurs()
        {
            if (isLoading)
                return;

            isLoading = true;
            UseWaitCursor = true;
            Cursor = Cursors.WaitCursor;
            MettreAJourActions();

            try
            {
                IEnumerable<UtilisateurListItemDto> result =
                    utilisateurAppService.RechercherTous();

                List<UtilisateurListItemDto> items = result != null
                    ? result
                        .Where(x => x != null)
                        .OrderBy(x => x.Username)
                        .ThenBy(x => x.Id)
                        .ToList()
                    : new List<UtilisateurListItemDto>();

                string texte = string.IsNullOrWhiteSpace(txtRecherche.Text)
                    ? null
                    : txtRecherche.Text.Trim();

                if (!string.IsNullOrWhiteSpace(texte))
                {
                    items = items
                        .Where(x =>
                            ContientTexte(x.Username, texte) ||
                            ContientTexte(x.Role, texte) ||
                            ContientTexte(x.LastAccessAffichage, texte))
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
                    "Une erreur est survenue lors du chargement des utilisateurs.",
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

        private void RafraichirBinding(IList<UtilisateurListItemDto> items)
        {
            utilisateursBinding.RaiseListChangedEvents = false;

            try
            {
                utilisateursBinding.Clear();

                if (items == null)
                    return;

                foreach (UtilisateurListItemDto item in items)
                    utilisateursBinding.Add(item);
            }
            finally
            {
                utilisateursBinding.RaiseListChangedEvents = true;
                utilisateursBinding.ResetBindings();
            }
        }

        private void ReinitialiserAffichage()
        {
            utilisateursBinding.Clear();

            totalCount = 0;

            dgvUtilisateurs.ClearSelection();
            dgvUtilisateurs.CurrentCell = null;

            lblTotalUtilisateursValeur.Text = "0";
            lblAdministrateursValeur.Text = "0";
            lblRolesDistinctsValeur.Text = "0";
            lblAccesRenseignesValeur.Text = "0";
            lblPageInfo.Text = "Aucun utilisateur trouvé";

            btnPrev.Enabled = false;
            btnNext.Enabled = false;
        }

        private void MettreAJourIndicateurs(IList<UtilisateurListItemDto> items)
        {
            if (items == null)
                items = new List<UtilisateurListItemDto>();

            int administrateurs = items.Count(x =>
                !string.IsNullOrWhiteSpace(x.Role) &&
                string.Equals(
                    x.Role.Trim(),
                    "Admin",
                    StringComparison.CurrentCultureIgnoreCase));

            int rolesDistincts = items
                .Where(x => !string.IsNullOrWhiteSpace(x.Role))
                .Select(x => x.Role.Trim())
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .Count();

            int accesRenseignes = items.Count(x =>
                !string.IsNullOrWhiteSpace(x.LastAccessAffichage));

            lblTotalUtilisateursValeur.Text = totalCount.ToString("N0");
            lblAdministrateursValeur.Text = administrateurs.ToString("N0");
            lblRolesDistinctsValeur.Text = rolesDistincts.ToString("N0");
            lblAccesRenseignesValeur.Text = accesRenseignes.ToString("N0");
        }

        private void MettreAJourPagination()
        {
            lblPageInfo.Text = totalCount == 0
                ? "Aucun utilisateur trouvé"
                : string.Format(
                    "{0} utilisateur{1} affiché{1}",
                    totalCount,
                    totalCount > 1 ? "s" : string.Empty);

            btnPrev.Enabled = false;
            btnNext.Enabled = false;
        }

        private void SelectionnerPremiereLigneSiNecessaire()
        {
            if (dgvUtilisateurs.Rows.Count == 0)
            {
                dgvUtilisateurs.ClearSelection();
                dgvUtilisateurs.CurrentCell = null;

                return;
            }

            dgvUtilisateurs.ClearSelection();

            DataGridViewRow firstRow = dgvUtilisateurs.Rows[0];
            DataGridViewCell firstVisibleCell = ObtenirPremiereCelluleVisible(firstRow);

            firstRow.Selected = true;
            dgvUtilisateurs.CurrentCell = firstVisibleCell;
        }

        private void SelectionnerUtilisateur(int utilisateurId)
        {
            if (utilisateurId <= 0)
            {
                SelectionnerPremiereLigneSiNecessaire();
                return;
            }

            dgvUtilisateurs.ClearSelection();

            foreach (DataGridViewRow row in dgvUtilisateurs.Rows)
            {
                UtilisateurListItemDto item = row.DataBoundItem as UtilisateurListItemDto;

                if (item == null || item.Id != utilisateurId)
                    continue;

                row.Selected = true;
                dgvUtilisateurs.CurrentCell = ObtenirPremiereCelluleVisible(row);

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

        private UtilisateurListItemDto ObtenirSelection()
        {
            return dgvUtilisateurs.CurrentRow != null
                ? dgvUtilisateurs.CurrentRow.DataBoundItem as UtilisateurListItemDto
                : null;
        }

        private void MettreAJourActions()
        {
            UtilisateurListItemDto selection = ObtenirSelection();
            bool hasValidSelection = selection != null && selection.Id > 0;

            btnAjouter.Enabled = !isLoading;
            btnModifier.Enabled = !isLoading && hasValidSelection;
            btnSupprimer.Enabled = !isLoading && hasValidSelection;

            if (selection == null)
            {
                btnModifier.Text = "Modifier";
                btnSupprimer.Text = "Supprimer";
            }
        }

        private void AfficherInformation(string message)
        {
            MessageBox.Show(
                this,
                message,
                "Utilisateurs",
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
                "Utilisateurs",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}