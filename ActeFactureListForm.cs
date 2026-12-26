using MedDeskPRO.Domain.Common;
using MedDeskPRO.Domain.Enums;
using MedDeskPRO.Models;
using MedDeskPRO.Services;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.Services.Applica.Search;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    // CORRECTIF (même famille de correctifs que MainForm / ActeFactureEditForm) : la classe
    // héritait de BufferedForm (double buffering uniquement, aucune réaction au thème).
    // ThemedForm offre, gratuitement, tout ce qu'une Form thématisée doit faire : abonnement/
    // désabonnement sûrs à UiThemeColors.ThemeChanged selon le cycle de vie du handle,
    // réapplication automatique à chaque changement de DPI (OnDpiChanged), barre de titre
    // sombre native (DwmTheme.Apply), et surtout le point d'extension OnThemeApplied() qui
    // garantit que les styles métier de l'écran sont réappliqués à chaque fois, pas seulement
    // à la construction.
    public sealed partial class ActeFactureListForm : ThemedForm
    {
        private sealed class ComboItemInt
        {
            public int? Value { get; set; }

            public string Text { get; set; }

            public override string ToString()
            {
                return Text ?? string.Empty;
            }
        }

        private const int PageSize = 50;

        private readonly IFactureActeAppService factureActeAppService;
        private readonly IPatientAppService patientAppService;
        private readonly IUtilisateurAppService utilisateurAppService;
        private readonly IUserContext userContext;
        private readonly BindingList<FactureActeListItemDto> bindingList;

        private int pageIndex;
        private int currentPatientId;
        private int totalCount;

        private bool isLoadingPraticiens;
        private bool isLoadingActes;
        private bool isFormInitialized;

        private ResponsiveFormScaler responsiveScaler;

        public ActeFactureListForm(
            IFactureActeAppService factureActeAppService,
            IPatientAppService patientAppService,
            IUtilisateurAppService utilisateurAppService,
            IUserContext userContext)
        {
            this.factureActeAppService = factureActeAppService
                ?? throw new ArgumentNullException(nameof(factureActeAppService));

            this.patientAppService = patientAppService
                ?? throw new ArgumentNullException(nameof(patientAppService));

            this.utilisateurAppService = utilisateurAppService
                ?? throw new ArgumentNullException(nameof(utilisateurAppService));

            this.userContext = userContext
                ?? throw new ArgumentNullException(nameof(userContext));

            bindingList = new BindingList<FactureActeListItemDto>();

            InitializeComponent();
            InitialiserEcran();
        }

        public void ChargerPourPatient(int patientId)
        {
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId));

            currentPatientId = patientId;
            pageIndex = 0;

            PatientDetailDto patient = patientAppService.ObtenirParId(patientId);

            if (patient != null)
            {
                lblPatientValeur.Text = patient.NomComplet;
                Text = "Actes et facturation - " + patient.NomComplet;
            }
            else
            {
                lblPatientValeur.Text = "Patient " + patientId;
                Text = "Actes et facturation - Patient " + patientId;
            }

            btnNouveauActe.Enabled = true;

            if (isFormInitialized)
                ChargerActes();
        }

        private void InitialiserEcran()
        {
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Margin = Padding.Empty;
            Padding = Padding.Empty;
            Dock = DockStyle.Fill;

            // CORRECTIF : DoubleBuffered = true et SetStyle(ResizeRedraw)/UpdateStyles() sont
            // désormais redondants avec ce que ThemedForm active déjà dans son propre
            // constructeur. Conservés uniquement si la Form a besoin de redessiner sur
            // redimensionnement, ce qui reste utile indépendamment du double buffering :
            SetStyle(ControlStyles.ResizeRedraw, true);
            UpdateStyles();

            ConfigurerLayoutResponsive();

            dgvActes.AutoGenerateColumns = false;
            dgvActes.DataSource = bindingList;

            btnNouveauActe.Enabled = false;
            btnPrecedent.Enabled = false;
            btnSuivant.Enabled = false;

            // CORRECTIF : configuration structurelle de la grille (colonnes, lecture seule,
            // câblage des événements) séparée de sa mise en style par thème — voir
            // ConfigurerGrilleStructure / AppliquerStylesGrille plus bas.
            ConfigurerGrilleStructure(dgvActes);

            AppliquerStylesTheme();

            ConfigurerResponsiveScaling();
            ChargerPraticiens();
            MettreAJourTotaux();
            MettreAJourEtatActions();

            isFormInitialized = true;
        }

        private void ConfigurerFooterResponsive()
        {
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Margin = Padding.Empty;
            pnlFooter.Padding = Padding.Empty;

            tlpFooter.Dock = DockStyle.Fill;
            tlpFooter.Margin = Padding.Empty;
            tlpFooter.Padding = Padding.Empty;

            panelPagination.Dock = DockStyle.Fill;
            panelPagination.Margin = Padding.Empty;

            // CORRECTIF (cohérence DPI, même famille que le correctif MainForm) : ces valeurs de
            // Padding/Margin/Size sont assignées par du code applicatif exécuté APRÈS la mise à
            // l'échelle automatique unique de WinForms (laquelle ne porte que sur les valeurs
            // posées par InitializeComponent au moment de la construction). Sans UiDpi.Scale,
            // elles restent des pixels bruts quel que soit le DPI réel de l'écran — d'où un
            // espacement et des boutons visuellement trop petits sur un poste à 125 %/150 %.
            panelPagination.Padding = UiDpi.Scale(
                this,
                new Padding(UiMetrics.ControlSpacing, 0, UiMetrics.ControlSpacing, 0));

            flpActions.Dock = DockStyle.Fill;
            flpActions.Margin = Padding.Empty;
            flpActions.Padding = UiDpi.Scale(this, new Padding(0, 3, 0, 0));
            flpActions.FlowDirection = FlowDirection.RightToLeft;
            flpActions.WrapContents = false;
            flpActions.AutoSize = false;

            btnNouveauActe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNouveauActe.AutoSize = false;
            btnNouveauActe.Margin = UiDpi.Scale(this, new Padding(0, 3, 0, 3));
            btnNouveauActe.Size = UiDpi.Scale(
                this,
                new Size(184, UiMetrics.ControlHeight.ButtonSecondary));
        }

        private void ConfigurerLayoutResponsive()
        {
            MinimumSize = new Size(0, 0);
            MaximumSize = Size.Empty;
            Padding = Padding.Empty;
            Dock = DockStyle.Fill;

            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = Padding.Empty;

            // CORRECTIF (DPI) : voir note dans ConfigurerFooterResponsive — mêmes littéraux
            // issus de UiMetrics, désormais passés par UiDpi.Scale.
            tlpRoot.Padding = UiDpi.Scale(
                this,
                new Padding(
                    UiMetrics.PagePadding,
                    UiMetrics.ContentPadding,
                    UiMetrics.PagePadding,
                    UiMetrics.ContentPadding));

            tlpRoot.RowStyles.Clear();
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            tlpRoot.BackColor = UiThemeColors.AppBackground;
            tlpRoot.ForeColor = UiThemeColors.TextPrimary;

            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Margin = Padding.Empty;
            pnlHeader.Padding = Padding.Empty;

            pnlFiltres.Dock = DockStyle.Fill;
            pnlFiltres.Margin = UiDpi.Scale(
                this,
                new Padding(0, UiMetrics.ControlSpacing, 0, UiMetrics.ControlSpacing));
            pnlFiltres.Padding = Padding.Empty;

            tlpFiltres.Dock = DockStyle.Fill;
            tlpFiltres.Margin = Padding.Empty;
            tlpFiltres.Padding = Padding.Empty;

            cboPraticien.Dock = DockStyle.Fill;

            pnlStats.Dock = DockStyle.Fill;
            pnlStats.Margin = UiDpi.Scale(this, new Padding(0, 0, 0, UiMetrics.ControlSpacing));
            pnlStats.Padding = Padding.Empty;

            tlpStats.Dock = DockStyle.Fill;
            tlpStats.Margin = Padding.Empty;
            tlpStats.Padding = Padding.Empty;

            pnlGridHost.Dock = DockStyle.Fill;
            pnlGridHost.Margin = Padding.Empty;
            pnlGridHost.Padding = UiDpi.Scale(this, new Padding(1));

            dgvActes.Dock = DockStyle.Fill;

            ConfigurerFooterResponsive();
        }

        private void ConfigurerResponsiveScaling()
        {
            responsiveScaler = this.EnableResponsiveScaling(s =>
            {
                s.MinScaleFactor = 0.96f;
                s.MaxScaleFactor = 1.03f;
                s.ResizeLooseControls = false;
                s.ResizePaddingAndMargins = false;
                s.ResizeDataGridViewRows = false;
                s.MinFontSize = 8.25f;
                s.MinHeadlineFontSize = 11.0f;
            });
        }

        #region Theme

        // CORRECTIF : remplace l'ancien AppliquerTheme(), appelé une seule fois depuis
        // InitialiserEcran(). ThemedForm.ApplyTheme() applique déjà
        // ThemeManager.Instance.ApplyToFormTree(this) (équivalent au couple ApplyToForm +
        // ApplyToControlTree de l'original) avant d'invoquer OnThemeApplied() — à chaque
        // affichage, à chaque changement de thème applicatif ET à chaque changement de DPI.
        protected override void OnThemeApplied()
        {
            base.OnThemeApplied();

            AppliquerStylesTheme();
        }

        private void AppliquerStylesTheme()
        {
            SuspendLayout();

            try
            {
                BackColor = UiThemeColors.AppBackground;
                ForeColor = UiThemeColors.TextPrimary;
                Font = UiFonts.Body;

                AppliquerSurfaces();
                AppliquerTextes();
                AppliquerCartesStatistiques();
                AppliquerChamps();
                AppliquerBoutons();

                // CORRECTIF (bug confirmé, sévérité élevée) : la mise en couleur de la grille
                // (ThemeManager.Instance.ApplyToDataGridView, couleurs de sélection, colonne
                // d'action colPayer, pastilles de statut pré-rendues) n'était auparavant
                // appliquée qu'une seule fois, dans ConfigurerGrille, lui-même appelé une seule
                // fois depuis InitialiserEcran — jamais revisitée lors d'un changement de thème.
                // La grille est pourtant l'élément visuel dominant de cet écran : sans ce
                // correctif, elle serait restée visuellement figée dans l'ancien thème alors
                // même que le reste de la Form (après le correctif n°1) se serait correctement
                // mis à jour. Voir AppliquerStylesGrille ci-dessous.
                AppliquerStylesGrille(dgvActes);
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        #endregion

        private void AppliquerSurfaces()
        {
            UiSurfaceStyles.ApplyHeaderPanel(pnlHeader);
            UiSurfaceStyles.ApplyFilterPanel(pnlFiltres);
            UiSurfaceStyles.ApplyStatsHostPanel(pnlStats);
            UiSurfaceStyles.ApplyGridHostPanel(pnlGridHost);
            UiSurfaceStyles.ApplyFooterPanel(pnlFooter);

            pnlHeader.BackColor = Color.Transparent;

            tlpFiltres.BackColor = Color.Transparent;
            tlpStats.BackColor = Color.Transparent;
            tlpFooter.BackColor = Color.Transparent;
            panelPagination.BackColor = Color.Transparent;
            flpActions.BackColor = Color.Transparent;
        }

        private void AppliquerTextes()
        {
            UiSurfaceStyles.ApplyTitleLabel(lblTitre);
            UiSurfaceStyles.ApplyCaptionLabel(lblSousTitre);

            lblTitre.Font = UiFonts.PageTitle;
            lblTitre.ForeColor = UiThemeColors.TextPrimary;
            lblTitre.TextAlign = ContentAlignment.MiddleLeft;

            lblSousTitre.Font = UiFonts.Body;
            lblSousTitre.ForeColor = UiThemeColors.TextSecondary;
            lblSousTitre.TextAlign = ContentAlignment.MiddleLeft;

            lblPatient.Font = UiFonts.BodyBold;
            lblPatient.ForeColor = UiThemeColors.TextPrimary;
            lblPatient.BackColor = Color.Transparent;
            lblPatient.TextAlign = ContentAlignment.MiddleLeft;

            lblPatientValeur.Font = UiFonts.BodyBold;
            lblPatientValeur.ForeColor = UiThemeColors.TextPrimary;
            lblPatientValeur.BackColor = Color.Transparent;
            lblPatientValeur.TextAlign = ContentAlignment.MiddleLeft;

            lblPraticien.Font = UiFonts.BodyBold;
            lblPraticien.ForeColor = UiThemeColors.TextPrimary;
            lblPraticien.BackColor = Color.Transparent;
            lblPraticien.TextAlign = ContentAlignment.MiddleLeft;

            lblPageInfo.Font = UiFonts.Body;
            lblPageInfo.ForeColor = UiThemeColors.TextSecondary;
            lblPageInfo.BackColor = Color.Transparent;
            lblPageInfo.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void AppliquerCartesStatistiques()
        {
            UiStatCardBuilder.ApplyStatCard(pnlTotalActes, lblTotalActes, lblTotalActesValeur);
            UiStatCardBuilder.ApplyStatCard(pnlTotalCout, lblTotalCout, lblTotalCoutValeur);
            UiStatCardBuilder.ApplyStatCard(pnlTotalPaye, lblTotalPaye, lblTotalPayeValeur);
            UiStatCardBuilder.ApplyStatCard(pnlTotalReste, lblTotalReste, lblTotalResteValeur);

            lblTotalPaye.ForeColor = UiThemeColors.Success;
            lblTotalReste.ForeColor = UiThemeColors.Danger;
        }

        private void AppliquerChamps()
        {
            cboPraticien.Font = UiFonts.Input;
            cboPraticien.BackColor = UiThemeColors.InputBackground;
            cboPraticien.ForeColor = UiThemeColors.TextPrimary;
            cboPraticien.FlatStyle = FlatStyle.Flat;
            cboPraticien.IntegralHeight = false;

            // CORRECTIF (DPI, même défaut que StyliserCombo dans ActeFactureEditForm) :
            // DropDownHeight/DropDownWidth étaient posés en pixels bruts, non mis à l'échelle.
            cboPraticien.DropDownHeight = UiDpi.Scale(cboPraticien, 220);
            cboPraticien.DropDownWidth = Math.Max(cboPraticien.Width, UiDpi.Scale(cboPraticien, 280));
        }

        private void AppliquerBoutons()
        {
            UiButtonStyles.ApplySecondary(btnChangerPatient);
            UiButtonStyles.ApplySecondary(btnPrecedent);
            UiButtonStyles.ApplySecondary(btnSuivant);
            UiButtonStyles.ApplyPrimary(btnNouveauActe);
        }

        // CORRECTIF : partie strictement structurelle de l'ancienne ConfigurerGrille — tout ce
        // qui ne dépend pas du thème (comportement de sélection, colonnes en lecture seule,
        // câblage des événements). N'est appelée qu'une seule fois, à la construction : rien ici
        // n'a besoin d'être refait à chaque changement de thème.
        private void ConfigurerGrilleStructure(DataGridView grid)
        {
            if (grid == null)
                return;

            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            // CORRECTIF (DPI) : hauteurs posées en pixels bruts issus de UiMetrics, non mises à
            // l'échelle — même défaut que les Padding/Margin/Size relevés ailleurs dans cet écran.
            grid.RowTemplate.Height = UiDpi.Scale(this, UiMetrics.Grid.RowHeight);
            grid.ColumnHeadersHeight = UiDpi.Scale(this, UiMetrics.Grid.ColumnHeadersHeight);

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ScrollBars = ScrollBars.Both;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            colActeId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDateActe.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatutPaiement.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCoutActe.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotalPaye.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colReste.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colMedecinNom.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colPayer.FlatStyle = FlatStyle.Flat;
            colPayer.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvActes.CellFormatting -= DgvActes_CellFormatting;
            dgvActes.CellFormatting += DgvActes_CellFormatting;

            dgvActes.Resize -= DgvActes_Resize;
            dgvActes.Resize += DgvActes_Resize;
        }

        // CORRECTIF : partie thème de l'ancienne ConfigurerGrille, désormais appelée à la
        // construction ET à chaque réapplication de thème (voir AppliquerStylesTheme), afin que
        // la grille — élément visuel dominant de l'écran — ne reste jamais figée dans un thème
        // périmé.
        private void AppliquerStylesGrille(DataGridView grid)
        {
            if (grid == null)
                return;

            ThemeManager.Instance.ApplyToDataGridView(grid);

            grid.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            grid.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            grid.DefaultCellStyle.Font = UiFonts.GridCell;

            grid.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colPayer.DefaultCellStyle.BackColor = UiThemeColors.PrimarySoft;
            colPayer.DefaultCellStyle.ForeColor = UiThemeColors.Primary;
            colPayer.DefaultCellStyle.SelectionBackColor = UiThemeColors.PrimarySoft;
            colPayer.DefaultCellStyle.SelectionForeColor = UiThemeColors.Primary;

            // CORRECTIF (bug confirmé) : les pastilles de statut de paiement sont des Bitmap
            // pré-rendues avec les couleurs du thème AU MOMENT de leur génération
            // (CreerPastilleStatut). Sans cet appel, elles restaient visuellement périmées après
            // un changement de thème jusqu'au prochain chargement de données (ChargerActes).
            // Protégé par bindingList.Count > 0 : au tout premier appel (avant tout chargement
            // d'actes), les lignes de la grille n'existent pas encore.
            if (bindingList.Count > 0)
                MettreAJourIconesStatutPaiement();
        }

        private void ActeFactureListForm_Load(object sender, EventArgs e)
        {
            if (currentPatientId <= 0)
            {
                lblPatientValeur.Text = "Aucun patient sélectionné";
                lblPageInfo.Text = "Page 0";
                btnNouveauActe.Enabled = false;
            }

            AppliquerLargeursColonnesSelonResolution();
            MettreAJourTotaux();
            MettreAJourEtatActions();
        }

        private void ChargerPraticiens()
        {
            try
            {
                isLoadingPraticiens = true;

                List<UtilisateurListItemDto> medecins = utilisateurAppService
                    .RechercherTous()
                    .Where(x => x.RoleMedical == RoleMedical.Medecin)
                    .OrderBy(x => x.Username)
                    .ToList();

                List<ComboItemInt> source = medecins
                    .Select(x => new ComboItemInt
                    {
                        Value = x.Id,
                        Text = x.Username
                    })
                    .ToList();

                source.Insert(0, new ComboItemInt
                {
                    Value = null,
                    Text = "Tous les médecins"
                });

                cboPraticien.DisplayMember = "Text";
                cboPraticien.ValueMember = "Value";
                cboPraticien.DataSource = source;

                PreselectionnerPraticienCourant(medecins);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Erreur lors du chargement des médecins : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingPraticiens = false;
            }
        }

        private void PreselectionnerPraticienCourant(IList<UtilisateurListItemDto> medecins)
        {
            if (medecins == null || medecins.Count == 0)
            {
                cboPraticien.SelectedIndex = 0;
                return;
            }

            UtilisateurListItemDto medecinSession = null;

            if (userContext.CurrentMedecinId.HasValue)
            {
                medecinSession = medecins.FirstOrDefault(
                    m => m.Id == userContext.CurrentMedecinId.Value);
            }

            if (medecinSession != null)
            {
                cboPraticien.SelectedValue = medecinSession.Id;
                return;
            }

            if (userContext.CurrentRoleMedical == RoleMedical.Medecin &&
                userContext.CurrentUserId.HasValue)
            {
                medecinSession = medecins.FirstOrDefault(
                    m => m.Id == userContext.CurrentUserId.Value);
            }

            if (medecinSession != null)
            {
                cboPraticien.SelectedValue = medecinSession.Id;
                return;
            }

            cboPraticien.SelectedIndex = 0;
        }

        private int? ObtenirPraticienSelectionne()
        {
            ComboItemInt item = cboPraticien.SelectedItem as ComboItemInt;
            return item == null ? null : item.Value;
        }

        private void ChargerActes()
        {
            if (isLoadingActes)
                return;

            try
            {
                isLoadingActes = true;

                if (currentPatientId <= 0)
                {
                    bindingList.RaiseListChangedEvents = false;
                    bindingList.Clear();
                    bindingList.RaiseListChangedEvents = true;
                    bindingList.ResetBindings();

                    totalCount = 0;
                    lblPageInfo.Text = "Page 0";

                    btnNouveauActe.Enabled = false;
                    btnPrecedent.Enabled = false;
                    btnSuivant.Enabled = false;

                    MettreAJourTotaux();
                    return;
                }

                ActeFactureSearchCriteria criteria = new ActeFactureSearchCriteria
                {
                    PatientId = currentPatientId,
                    Du = null,
                    Au = null,
                    MedecinId = ObtenirPraticienSelectionne()
                };

                var result = factureActeAppService.Rechercher(criteria, pageIndex, PageSize);

                bindingList.RaiseListChangedEvents = false;
                bindingList.Clear();

                foreach (FactureActeListItemDto item in result.Items)
                {
                    bindingList.Add(item);
                }

                bindingList.RaiseListChangedEvents = true;
                bindingList.ResetBindings();

                totalCount = result.TotalCount;
                pageIndex = result.PageIndex;

                lblPageInfo.Text = "Page " + (result.PageIndex + 1);

                btnNouveauActe.Enabled = true;
                btnPrecedent.Enabled = result.HasPreviousPage;
                btnSuivant.Enabled = result.HasNextPage;

                MettreAJourTotaux();
                MettreAJourIconesStatutPaiement();
                MettreAJourEtatActions();
                AppliquerLargeursColonnesSelonResolution();

                dgvActes.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Erreur lors du chargement des actes : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingActes = false;
            }
        }

        private void MettreAJourTotaux()
        {
            decimal totalCout = bindingList.Sum(x => x == null ? 0m : x.CoutActe);
            decimal totalPaye = bindingList.Sum(x => x == null ? 0m : x.TotalPaye);
            decimal totalReste = bindingList.Sum(x => x == null ? 0m : x.Reste);

            lblTotalActesValeur.Text = bindingList.Count.ToString("N0");
            lblTotalCoutValeur.Text = totalCout.ToString("N2");
            lblTotalPayeValeur.Text = totalPaye.ToString("N2");
            lblTotalResteValeur.Text = totalReste.ToString("N2");
        }

        private FactureActeListItemDto ObtenirSelection()
        {
            return dgvActes.CurrentRow == null
                ? null
                : dgvActes.CurrentRow.DataBoundItem as FactureActeListItemDto;
        }

        private void MettreAJourEtatActions()
        {
            FactureActeListItemDto selected = ObtenirSelection();
            bool hasSelection = selected != null;

            btnNouveauActe.Enabled = currentPatientId > 0;
        }

        private void MettreAJourIconesStatutPaiement()
        {
            foreach (DataGridViewRow row in dgvActes.Rows)
            {
                FactureActeListItemDto dto = row.DataBoundItem as FactureActeListItemDto;

                if (dto == null)
                    continue;

                Color color;
                string tooltip;

                if (dto.Reste <= 0m && dto.CoutActe > 0m)
                {
                    color = UiThemeColors.Success;
                    tooltip = "Acte totalement réglé";
                }
                else if (dto.TotalPaye > 0m && dto.Reste > 0m)
                {
                    color = UiThemeColors.Warning;
                    tooltip = "Acte partiellement réglé";
                }
                else
                {
                    color = UiThemeColors.TextMuted;
                    tooltip = "Aucun paiement enregistré";
                }

                row.Cells[colStatutPaiement.Name].Value = CreerPastilleStatut(color);
                row.Cells[colStatutPaiement.Name].ToolTipText = tooltip;
            }
        }

        private void DgvActes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvActes.Columns[e.ColumnIndex] != colReste)
                return;

            FactureActeListItemDto item = dgvActes
                .Rows[e.RowIndex]
                .DataBoundItem as FactureActeListItemDto;

            if (item == null)
                return;

            e.CellStyle.Font = UiFonts.BodyBold;
            e.CellStyle.SelectionForeColor = UiThemeColors.TextPrimary;

            if (item.Reste <= 0m)
                e.CellStyle.ForeColor = UiThemeColors.Success;
            else if (item.TotalPaye > 0m)
                e.CellStyle.ForeColor = UiThemeColors.Warning;
            else
                e.CellStyle.ForeColor = UiThemeColors.Danger;
        }

        private void DgvActes_Resize(object sender, EventArgs e)
        {
            AppliquerLargeursColonnesSelonResolution();
        }

        private void AppliquerLargeursColonnesSelonResolution()
        {
            if (dgvActes == null || dgvActes.IsDisposed)
                return;

            colActeId.Visible = false;

            // CORRECTIF (DPI) : largeurs de colonnes posées en pixels bruts, non mises à
            // l'échelle — même défaut que les autres dimensions relevées dans cet écran.
            colDateActe.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDateActe.Width = UiDpi.Scale(this, 95);

            colStatutPaiement.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colStatutPaiement.Width = UiDpi.Scale(this, 65);

            colCoutActe.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colCoutActe.Width = UiDpi.Scale(this, 90);

            colTotalPaye.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colTotalPaye.Width = UiDpi.Scale(this, 95);

            colReste.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colReste.Width = UiDpi.Scale(this, 90);

            colPayer.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colPayer.Width = UiDpi.Scale(this, 85);

            colTypeSoins.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTypeSoins.MinimumWidth = UiDpi.Scale(this, 180);
            colTypeSoins.FillWeight = 60F;

            colMedecinNom.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMedecinNom.MinimumWidth = UiDpi.Scale(this, 130);
            colMedecinNom.FillWeight = 40F;
        }

        private static Bitmap CreerPastilleStatut(Color color)
        {
            Bitmap bitmap = new Bitmap(14, 14);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                using (SolidBrush brush = new SolidBrush(color))
                {
                    using (Pen pen = new Pen(UiThemeColors.WithAlpha(UiThemeColors.TextPrimary, 120)))
                    {
                        g.Clear(Color.Transparent);
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.FillEllipse(brush, 2, 2, 10, 10);
                        g.DrawEllipse(pen, 2, 2, 10, 10);
                    }
                }
            }

            return bitmap;
        }

        private void BtnChangerPatient_Click(object sender, EventArgs e)
        {
            using (PatientPickerForm picker = Program.ServiceProvider
                .GetRequiredService<PatientPickerForm>())
            {
                if (picker.ShowDialog(this) != DialogResult.OK)
                    return;

                if (picker.PatientSelectionne == null)
                    return;

                ChargerPourPatient(picker.PatientSelectionne.Id);
            }
        }

        private void CboPraticien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormInitialized || isLoadingPraticiens)
                return;

            ComboItemInt item = cboPraticien.SelectedItem as ComboItemInt;

            if (item != null && item.Value.HasValue)
                userContext.SetCurrentMedecin(item.Value.Value, item.Text);
            else
                userContext.SetCurrentMedecin(null, null);

            pageIndex = 0;

            if (currentPatientId > 0)
                ChargerActes();
        }

        private void BtnPrecedent_Click(object sender, EventArgs e)
        {
            if (pageIndex <= 0)
                return;

            pageIndex--;
            ChargerActes();
        }

        private void BtnSuivant_Click(object sender, EventArgs e)
        {
            int lastPageIndex = (int)Math.Ceiling((double)totalCount / PageSize) - 1;

            if (pageIndex >= lastPageIndex)
                return;

            pageIndex++;
            ChargerActes();
        }

        private void OuvrirPaiementSelection()
        {
            FactureActeListItemDto selected = ObtenirSelection();

            if (selected == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un acte.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (selected.Reste <= 0m)
            {
                MessageBox.Show(
                    this,
                    "Cet acte est déjà soldé.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (PaiementEditForm frm = Program.ServiceProvider
                .GetRequiredService<PaiementEditForm>())
            {
                frm.ChargerActe(selected.ActeId);

                if (frm.ShowDialog(this) == DialogResult.OK)
                    ChargerActes();
            }
        }

        private void OuvrirHistoriquePaiements()
        {
            FactureActeListItemDto selected = ObtenirSelection();

            if (selected == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un acte.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (PaiementHistoryForm frm = Program.ServiceProvider
                .GetRequiredService<PaiementHistoryForm>())
            {
                frm.ChargerActe(selected.ActeId);
                frm.ShowDialog(this);
            }

            ChargerActes();
        }

        private void BtnNouveauActe_Click(object sender, EventArgs e)
        {
            if (currentPatientId <= 0)
            {
                MessageBox.Show(
                    this,
                    "Veuillez d’abord sélectionner un patient.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (ActeFactureEditForm frm = Program.ServiceProvider
                .GetRequiredService<ActeFactureEditForm>())
            {
                frm.ChargerPourCreation(currentPatientId);

                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    pageIndex = 0;
                    ChargerActes();
                }
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            FactureActeListItemDto selected = ObtenirSelection();

            if (selected == null)
                return;

            string dateTexte = string.IsNullOrWhiteSpace(selected.DateAffichage)
                ? "date inconnue"
                : selected.DateAffichage;

            DialogResult confirm = MessageBox.Show(
                this,
                "Supprimer l’acte " + selected.ActeId + " du " + dateTexte + " ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                factureActeAppService.Supprimer(selected.ActeId);

                if (bindingList.Count == 1)
                    pageIndex = 0;
                else if (pageIndex > 0)
                    pageIndex--;

                ChargerActes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Erreur lors de la suppression : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnFermer_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void DgvActes_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourEtatActions();
        }

        private void DgvActes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OuvrirHistoriquePaiements();
        }

        private void DgvActes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvActes.Columns[e.ColumnIndex] == colPayer)
                OuvrirPaiementSelection();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (responsiveScaler != null)
                {
                    responsiveScaler.Dispose();
                    responsiveScaler = null;
                }

                if (components != null)
                    components.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
