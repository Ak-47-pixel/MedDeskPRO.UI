using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    // CORRECTIF (même famille de correctifs que les écrans précédents) : la classe héritait de
    // BufferedForm (double buffering uniquement, aucune réaction au thème). ThemedForm offre
    // gratuitement l'abonnement/désabonnement sûr à UiThemeColors.ThemeChanged selon le cycle de
    // vie du handle, la réapplication automatique à chaque changement de DPI, la barre de titre
    // sombre native (DwmTheme.Apply), et le point d'extension OnThemeApplied() qui garantit que
    // les styles métier de l'écran sont réappliqués à chaque fois, pas seulement à la
    // construction.
    public sealed partial class ActesPaiementPatientHistoryForm : ThemedForm
    {
        private readonly IPaiementAppService paiementAppService;
        private readonly IPatientAppService patientAppService;
        private readonly BindingList<ActeImpayesItemDto> bindingList;

        private int currentPatientId;
        private ResponsiveFormScaler responsiveScaler;

        public ActesPaiementPatientHistoryForm(
            IPaiementAppService paiementAppService,
            IPatientAppService patientAppService)
        {
            this.paiementAppService = paiementAppService
                ?? throw new ArgumentNullException(nameof(paiementAppService));

            this.patientAppService = patientAppService
                ?? throw new ArgumentNullException(nameof(patientAppService));

            bindingList = new BindingList<ActeImpayesItemDto>();

            InitializeComponent();
            InitialiserEcran();
        }

        public void ChargerPourPatient(int patientId)
        {
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId));

            currentPatientId = patientId;

            PatientDetailDto patient = patientAppService.ObtenirParId(patientId);

            if (patient != null)
            {
                lblPatientValeur.Text = patient.NomComplet;
                Text = "Paiements patient - " + patient.NomComplet;
            }
            else
            {
                lblPatientValeur.Text = "Patient " + patientId;
                Text = "Paiements patient - Patient " + patientId;
            }

            btnRechercher.Enabled = true;
            ChargerActes();
        }

        private void InitialiserEcran()
        {
            dgvActes.AutoGenerateColumns = false;
            dgvActes.DataSource = bindingList;

            dtpDu.Value = DateTime.Today.AddMonths(-6);
            dtpAu.Value = DateTime.Today;
            dtpDu.Enabled = false;
            dtpAu.Enabled = false;

            btnRechercher.Enabled = false;
            btnNouveauPaiement.Enabled = false;

            // CORRECTIF : partie structurelle de la grille (comportement, câblage des
            // événements) désormais séparée de sa mise en style par thème — voir
            // ConfigurerGrilleStructure / AppliquerStylesGrille plus bas. N'a besoin d'être
            // faite qu'une seule fois, à la construction.
            ConfigurerGrilleStructure(dgvActes);

            AppliquerStylesTheme();

            responsiveScaler = this.EnableResponsiveScaling(scaler =>
            {
                scaler.MinScaleFactor = 0.96f;
                scaler.MaxScaleFactor = 1.06f;
                scaler.ResizeLooseControls = false;
                scaler.ResizePaddingAndMargins = false;
                scaler.ResizeDataGridViewRows = true;
                scaler.MinFontSize = 9.0f;
                scaler.MinHeadlineFontSize = 12.5f;
            });

            MettreAJourResume();
        }

        #region Theme

        // CORRECTIF : remplace l'ancien AppliquerTheme(), appelé une seule fois depuis
        // InitialiserEcran(). ThemedForm.ApplyTheme() applique déjà l'équivalent de
        // ThemeManager.Instance.ApplyToFormTree(this) — c'est-à-dire ApplyToForm ET
        // ApplyToControlTree — avant d'invoquer OnThemeApplied(). L'original n'appelait que
        // ApplyToForm(this) (uniquement BackColor/ForeColor/Font de la Form elle-même) et
        // comptait entièrement sur les méthodes AppliquerXxx manuelles ci-dessous pour tout le
        // reste : ce correctif ajoute donc, en prime, le filet de sécurité générique
        // qu'offre ApplyToControlTree pour tout contrôle qu'une future évolution de cet écran
        // oublierait de prendre en charge manuellement.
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
                AppliquerRacine();
                AppliquerHeader();
                AppliquerCartePatient();
                AppliquerFiltres();
                AppliquerGrilleHost();
                AppliquerFooter();
                AppliquerBoutons();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        #endregion

        private void AppliquerRacine()
        {
            AppliquerSurfaceNeutre(this);
            AppliquerSurfaceNeutre(tlpRoot);
            AppliquerSurfaceNeutre(pnlBody);
            AppliquerSurfaceNeutre(tlpBody);
            AppliquerSurfaceNeutre(pnlContent);
            AppliquerSurfaceNeutre(tlpContent);

            // CORRECTIF (bug confirmé) : l'original réinitialisait tlpRoot.Padding avec
            // new Padding(UiMetrics.PagePadding) — une valeur UNIFORME sur les 4 côtés — alors
            // que le Designer configure volontairement un padding ASYMÉTRIQUE
            // (PagePadding en horizontal, ContentPadding en vertical, voir InitializeComponent).
            // Comme AppliquerTheme()/AppliquerStylesTheme() s'exécute dès la construction (avant
            // le premier affichage) et à chaque changement de thème ensuite, l'espacement
            // vertical voulu par le Designer était en réalité remplacé par l'espacement
            // horizontal dès le premier rendu — un décalage de mise en page systématique. Ce
            // correctif restitue le padding asymétrique voulu, et l'enveloppe avec UiDpi.Scale
            // (absent de l'original : une valeur assignée par du code applicatif, exécuté après
            // la mise à l'échelle automatique unique de WinForms, doit être mise à l'échelle
            // manuellement pour rester correcte sur un poste à DPI non standard).
            tlpRoot.Padding = UiDpi.Scale(
                this,
                new Padding(
                    UiMetrics.PagePadding,
                    UiMetrics.ContentPadding,
                    UiMetrics.PagePadding,
                    UiMetrics.ContentPadding));
        }

        private static void AppliquerSurfaceNeutre(Control control)
        {
            if (control == null)
                return;

            control.BackColor = UiThemeColors.AppBackground;
            control.ForeColor = UiThemeColors.TextPrimary;
        }

        private void AppliquerHeader()
        {
            UiSurfaceStyles.ApplyHeaderPanel(pnlHeader);
            UiSurfaceStyles.ApplyHeaderPanel(pnlHeaderTop);

            pnlHeader.BorderStyle = BorderStyle.None;
            pnlHeaderTop.BorderStyle = BorderStyle.None;

            UiSurfaceStyles.ApplyTitleLabel(lblTitre);
            UiSurfaceStyles.ApplyCaptionLabel(lblSousTitre);

            lblTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblSousTitre.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void AppliquerCartePatient()
        {
            UiSurfaceStyles.ApplyHeaderPanel(pnlSection1);
            UiSurfaceStyles.ApplyHeaderPanel(pnlPatientCard);

            tlpSection1.BackColor = Color.Transparent;
            tlpSection1.ForeColor = UiThemeColors.TextPrimary;
            tlpSection1.Margin = Padding.Empty;
            tlpSection1.Padding = Padding.Empty;

            lblPatient.BackColor = Color.Transparent;
            lblPatient.ForeColor = UiThemeColors.TextSecondary;
            lblPatient.Font = UiFonts.StatLabel;
            lblPatient.TextAlign = ContentAlignment.MiddleLeft;

            lblPatientValeur.BackColor = Color.Transparent;
            lblPatientValeur.ForeColor = UiThemeColors.TextPrimary;
            lblPatientValeur.Font = UiFonts.BodyBold;
            lblPatientValeur.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void AppliquerFiltres()
        {
            UiSurfaceStyles.ApplyFilterPanel(pnlSection2);
            UiSurfaceStyles.ApplyFilterPanel(pnlFiltres);

            tlpSection2.BackColor = Color.Transparent;
            tlpSection2.ForeColor = UiThemeColors.TextPrimary;
            tlpSection2.Margin = Padding.Empty;
            tlpSection2.Padding = Padding.Empty;

            tlpFiltres.BackColor = Color.Transparent;
            tlpFiltres.ForeColor = UiThemeColors.TextPrimary;
            tlpFiltres.Margin = Padding.Empty;
            tlpFiltres.Padding = Padding.Empty;

            chkFiltreDate.BackColor = Color.Transparent;
            chkFiltreDate.ForeColor = UiThemeColors.TextPrimary;
            chkFiltreDate.Font = UiFonts.Body;

            lblDu.BackColor = Color.Transparent;
            lblDu.ForeColor = UiThemeColors.TextSecondary;
            lblDu.Font = UiFonts.Body;
            lblDu.TextAlign = ContentAlignment.MiddleLeft;

            lblAu.BackColor = Color.Transparent;
            lblAu.ForeColor = UiThemeColors.TextSecondary;
            lblAu.Font = UiFonts.Body;
            lblAu.TextAlign = ContentAlignment.MiddleLeft;

            ThemeManager.Instance.ApplyToDateTimePicker(dtpDu);
            ThemeManager.Instance.ApplyToDateTimePicker(dtpAu);
        }

        private void AppliquerGrilleHost()
        {
            UiSurfaceStyles.ApplyGridHostPanel(pnlSection3);
            UiSurfaceStyles.ApplyGridHostPanel(pnlGridHost);

            tlpSection3.BackColor = Color.Transparent;
            tlpSection3.ForeColor = UiThemeColors.TextPrimary;
            tlpSection3.Margin = Padding.Empty;
            tlpSection3.Padding = Padding.Empty;

            // CORRECTIF : la mise en couleur de la grille est désormais centralisée dans
            // AppliquerStylesGrille (voir plus bas), appelée ici à chaque réapplication de
            // thème — et non plus une seule fois dans ConfigurerGrille comme dans l'original.
            AppliquerStylesGrille(dgvActes);
        }

        private void AppliquerFooter()
        {
            UiSurfaceStyles.ApplyFooterPanel(pnlFooter);

            tlpFooter.BackColor = Color.Transparent;
            tlpFooter.ForeColor = UiThemeColors.TextPrimary;
            tlpFooter.Margin = Padding.Empty;
            tlpFooter.Padding = Padding.Empty;

            flpFooterLeft.BackColor = Color.Transparent;
            flpFooterLeft.ForeColor = UiThemeColors.TextPrimary;

            flpActions.BackColor = Color.Transparent;
            flpActions.ForeColor = UiThemeColors.TextPrimary;

            lblCount.BackColor = Color.Transparent;
            lblCount.ForeColor = UiThemeColors.TextSecondary;
            lblCount.Font = UiFonts.Body;

            lblTotalCout.BackColor = Color.Transparent;
            lblTotalCout.ForeColor = UiThemeColors.TextPrimary;
            lblTotalCout.Font = UiFonts.BodyBold;

            lblTotalPaye.BackColor = Color.Transparent;
            lblTotalPaye.ForeColor = UiThemeColors.Success;
            lblTotalPaye.Font = UiFonts.BodyBold;

            lblTotalReste.BackColor = Color.Transparent;
            lblTotalReste.ForeColor = UiThemeColors.Danger;
            lblTotalReste.Font = UiFonts.BodyBold;
        }

        private void AppliquerBoutons()
        {
            UiButtonStyles.ApplyPrimary(btnRechercher);
            UiButtonStyles.ApplyPrimary(btnNouveauPaiement);
            UiButtonStyles.ApplySecondary(btnFermer);
        }

        // CORRECTIF : partie strictement structurelle de l'ancienne ConfigurerGrille — tout ce
        // qui ne dépend pas du thème (comportement de sélection, colonnes en lecture seule,
        // alignement des colonnes, câblage des événements). N'est appelée qu'une seule fois, à
        // la construction.
        private void ConfigurerGrilleStructure(DataGridView grid)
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
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.EnableHeadersVisualStyles = false;

            colActeId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDateActe.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCoutActe.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotalPaye.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colReste.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colPayer.FlatStyle = FlatStyle.Flat;
            colPayer.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvActes.CellFormatting -= DgvActesCellFormatting;
            dgvActes.CellFormatting += DgvActesCellFormatting;
        }

        // CORRECTIF (bug confirmé, sévérité élevée) : partie thème de l'ancienne
        // ConfigurerGrille — ThemeManager.Instance.ApplyToDataGridView ainsi que les couleurs de
        // la colonne d'action colPayer n'étaient auparavant appliquées qu'une seule fois, à la
        // construction, jamais revisitées lors d'un changement de thème. La grille étant
        // l'élément visuel dominant de cet écran, elle serait restée figée dans l'ancien thème
        // même une fois la Form elle-même rendue réactive. Appelée depuis AppliquerGrilleHost,
        // donc à la construction ET à chaque réapplication de thème/DPI.
        private void AppliquerStylesGrille(DataGridView grid)
        {
            if (grid == null)
                return;

            ThemeManager.Instance.ApplyToDataGridView(grid);

            // CORRECTIF (DPI) : hauteurs posées en pixels bruts issus de UiMetrics, non mises à
            // l'échelle dans l'original — placées ici (plutôt que dans la méthode structurelle)
            // car elles doivent être recalculées à chaque changement de DPI, pas seulement à la
            // construction.
            grid.RowTemplate.Height = UiDpi.Scale(this, UiMetrics.Grid.RowHeight);
            grid.ColumnHeadersHeight = UiDpi.Scale(this, UiMetrics.Grid.ColumnHeadersHeight);

            colPayer.DefaultCellStyle.BackColor = UiThemeColors.PrimarySoft;
            colPayer.DefaultCellStyle.ForeColor = UiThemeColors.Primary;
            colPayer.DefaultCellStyle.SelectionBackColor = UiThemeColors.PrimarySoft;
            colPayer.DefaultCellStyle.SelectionForeColor = UiThemeColors.Primary;
        }

        private void ChargerActes()
        {
            try
            {
                if (currentPatientId <= 0)
                {
                    bindingList.Clear();
                    MettreAJourResume();
                    btnNouveauPaiement.Enabled = false;
                    return;
                }

                DateTime? du = chkFiltreDate.Checked
                    ? (DateTime?)dtpDu.Value.Date
                    : null;

                DateTime? au = chkFiltreDate.Checked
                    ? (DateTime?)dtpAu.Value.Date
                    : null;

                var items = paiementAppService
                    .RechercherImpayesParPatientEtPeriode(currentPatientId, du, au)
                    .OrderByDescending(a => a.DateActe)
                    .ThenByDescending(a => a.ActeId)
                    .ToList();

                bindingList.Clear();

                foreach (ActeImpayesItemDto item in items)
                {
                    bindingList.Add(item);
                }

                btnNouveauPaiement.Enabled = bindingList.Any(
                    x => x != null && x.Reste > 0m);

                MettreAJourResume();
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
        }

        private void MettreAJourResume()
        {
            decimal totalCout = bindingList.Sum(x => x == null ? 0m : x.CoutActe);
            decimal totalPaye = bindingList.Sum(x => x == null ? 0m : x.TotalPaye);
            decimal totalReste = bindingList.Sum(x => x == null ? 0m : x.Reste);

            lblCount.Text = bindingList.Count > 1
                ? bindingList.Count + " actes impayés"
                : bindingList.Count + " acte impayé";

            lblTotalCout.Text = string.Format("Coûts {0:N2}", totalCout);
            lblTotalPaye.Text = string.Format("Déjà payé {0:N2}", totalPaye);
            lblTotalReste.Text = string.Format("Reste {0:N2}", totalReste);
        }

        private ActeImpayesItemDto ObtenirActeSelectionne()
        {
            return dgvActes.CurrentRow != null
                ? dgvActes.CurrentRow.DataBoundItem as ActeImpayesItemDto
                : null;
        }

        private void OuvrirPaiementSelection()
        {
            ActeImpayesItemDto acte = ObtenirActeSelectionne();

            if (acte == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un acte.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (acte.Reste <= 0m)
            {
                MessageBox.Show(
                    this,
                    "Cet acte est déjà soldé.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            PaiementEditForm frm = Program.ServiceProvider
                .GetRequiredService<PaiementEditForm>();

            try
            {
                frm.ChargerActe(acte.ActeId);

                if (frm.ShowDialog(this) == DialogResult.OK)
                    ChargerActes();
            }
            finally
            {
                frm.Dispose();
            }
        }

        private void BtnRechercherClick(object sender, EventArgs e)
        {
            ChargerActes();
        }

        private void ChkFiltreDateCheckedChanged(object sender, EventArgs e)
        {
            dtpDu.Enabled = chkFiltreDate.Checked;
            dtpAu.Enabled = chkFiltreDate.Checked;
        }

        private void BtnNouveauPaiementClick(object sender, EventArgs e)
        {
            OuvrirPaiementSelection();
        }

        private void BtnFermerClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void DgvActesCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OuvrirPaiementSelection();
        }

        private void DgvActesCellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvActes.Columns[e.ColumnIndex] == colPayer)
                OuvrirPaiementSelection();
        }

        private void DgvActesCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvActes.Columns[e.ColumnIndex] != colReste)
                return;

            ActeImpayesItemDto item = dgvActes
                .Rows[e.RowIndex]
                .DataBoundItem as ActeImpayesItemDto;

            if (item == null)
                return;

            if (item.Reste <= 0m)
                e.CellStyle.ForeColor = UiThemeColors.Success;
            else if (item.TotalPaye > 0m)
                e.CellStyle.ForeColor = UiThemeColors.Warning;
            else
                e.CellStyle.ForeColor = UiThemeColors.Danger;

            e.CellStyle.SelectionForeColor = UiThemeColors.TextPrimary;
            e.CellStyle.Font = UiFonts.BodyBold;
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
