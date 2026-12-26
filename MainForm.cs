using MedDeskPRO.Domain.Enums;
using MedDeskPRO.Models;
using MedDeskPRO.Models.Security;
using MedDeskPRO.Services;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class MainForm : ThemedForm
    {
        private readonly IUtilisateurAppService utilisateurAppService;
        private readonly IUserContext userContext;
        private readonly NavigationThemeManager navigationThemeManager;

        private Form activeChildForm;
        private ResponsiveFormScaler responsiveScaler;

        public MainForm(
            IUserContext userContext,
            IUtilisateurAppService utilisateurAppService)
        {
            this.userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
            this.utilisateurAppService = utilisateurAppService ?? throw new ArgumentNullException(nameof(utilisateurAppService));

            this.navigationThemeManager = new NavigationThemeManager();

            InitializeComponent();

            ActiverDoubleBuffering();
            ConfigurerStandardsVisuels();
            ConfigurerResponsiveScaling();
        }

        private void MainFormLoad(object sender, EventArgs e)
        {
            // Rejoue explicitement les styles métier au chargement : ThemedForm.OnLoad
            // appliquera de toute façon le thème générique juste après (OnThemeApplied),
            // mais on garde cet appel direct pour que la sidebar/le header soient corrects
            // dès cette méthode, avant même l'affichage du tableau de bord.
            AppliquerStylesTheme();

            UserSessionDto session = userContext.GetCurrentUser();

            if (session == null)
            {
                Hide();

                LoginForm loginForm = Program.ServiceProvider.GetRequiredService<LoginForm>();
                loginForm.Show();

                return;
            }

            lblUser.Text = ConstruireTexteUtilisateur(session);

            ChargerMedecins();
            AppliquerAutorisationsInterface();
            AfficherDashboardAccueil();
        }

        #region Theme

        // CORRECTIF : remplace l'ancien AppliquerThemeCourant(), qui s'abonnait manuellement à
        // ThemeManager.Instance.ThemeChanged (AttacherEvenementsTheme/DetacherEvenementsTheme,
        // supprimés). ThemedForm.ApplyTheme() applique déjà le thème générique (couleurs/police
        // de la Form, barre de titre DWM) puis appelle OnThemeApplied() sur le thread UI, à
        // chaque chargement, changement de thème ET changement de DPI : c'est exactement le
        // point d'extension documenté par ThemedForm pour les styles propres à l'écran.
        protected override void OnThemeApplied()
        {
            base.OnThemeApplied();

            AppliquerStylesTheme();
        }

        private void AppliquerStylesTheme()
        {
            SuspendLayout();

            ConfigurerStandardsVisuels();

            navigationThemeManager.RefreshTheme(
                pnlMenu.Controls,
                pnlHeader,
                lblTitre);

            lblSousTitre.ForeColor = UiThemeColors.TextSecondary;
            lblAppName.ForeColor = UiThemeColors.TextOnDark;
            lblUser.ForeColor = UiThemeColors.TextMuted;
            LblMedecin.ForeColor = UiThemeColors.TextOnDark;

            RafraichirContenuActif();

            ResumeLayout(true);
            Invalidate(true);
        }

        #endregion

        #region Responsive

        private void ConfigurerResponsiveScaling()
        {
            responsiveScaler = this.EnableResponsiveScaling(s =>
            {
                s.MinScaleFactor = 0.96f;
                s.MaxScaleFactor = 1.10f;
                s.MinFontSize = 9.0f;
                s.MinHeadlineFontSize = 12.0f;

                s.ResizeFonts = true;
                s.ResizeLooseControls = false;
                s.ResizeDataGridViewRows = true;
                s.ResizePaddingAndMargins = false;
                s.RespectFixedDialogForms = true;

                s.Exclude(pnlLeft);
                s.Exclude(pnlBrand);
                s.Exclude(pnlContext);
                s.Exclude(pnlMenuHost);
                s.Exclude(pnlMenu);
                s.Exclude(pnlFooter);
                s.Exclude(pnlHeader);
                s.Exclude(pnlMain);

                s.RegisterHeadline(lblTitre);
                s.RegisterHeadline(lblAppName);
            });
        }

        #endregion

        #region UI setup

        private void ConfigurerStandardsVisuels()
        {
            SuspendLayout();

            pnlLeft.SuspendLayout();
            pnlBrand.SuspendLayout();
            pnlContext.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlHeader.SuspendLayout();

            Font = UiFonts.Body;
            MinimumSize = new Size(1180, 620);
            BackColor = UiThemeColors.AppBackground;
            ForeColor = UiThemeColors.TextPrimary;

            ConfigurerPanelShell(pnlLeft, UiThemeColors.NavBackground, UiThemeColors.TextOnDark);
            ConfigurerPanelShell(pnlBrand, UiThemeColors.NavBackground, UiThemeColors.TextOnDark);
            ConfigurerPanelShell(pnlContext, UiThemeColors.NavBackground, UiThemeColors.TextOnDark);
            ConfigurerPanelShell(pnlMenuHost, UiThemeColors.NavBackground, UiThemeColors.TextOnDark);
            ConfigurerPanelShell(pnlMenu, UiThemeColors.NavBackground, UiThemeColors.TextOnDark);
            ConfigurerPanelShell(pnlFooter, UiThemeColors.NavBackground, UiThemeColors.TextOnDark);

            ConfigurerPanelShell(pnlHeader, UiThemeColors.ContentBackground, UiThemeColors.TextPrimary);
            ConfigurerPanelShell(pnlMain, UiThemeColors.AppBackground, UiThemeColors.TextPrimary);

            ConfigurerSidebar();
            ConfigurerMenu();
            ConfigurerFooter();
            ConfigurerHeader();
            ConfigurerMain();

            pnlHeader.ResumeLayout(true);
            pnlFooter.ResumeLayout(true);
            pnlMenu.ResumeLayout(true);
            pnlContext.ResumeLayout(true);
            pnlBrand.ResumeLayout(true);
            pnlLeft.ResumeLayout(true);

            ResumeLayout(true);
        }

        private void ConfigurerSidebar()
        {
            // CORRECTIF (DPI) : UiMetrics expose des constantes en pixels « 96 DPI ». Partout
            // ailleurs dans la bibliothèque de thème (UiButtonStyles, NavigationThemeManager,
            // ThemeManager.ApplyToDataGridView...), ces constantes passent systématiquement par
            // UiDpi.Scale(control, valeur) avant d'être affectées à un contrôle. Les tailles et
            // positions codées en dur ci-dessous ne l'étaient pas : sur un écran > 100 %, la
            // sidebar et son contenu restaient à leur taille 96 DPI pendant que le reste de
            // l'application (polices, boutons de navigation, grilles...) était mis à l'échelle,
            // produisant une sidebar visuellement trop étroite et un contenu qui déborde.
            pnlLeft.Width = UiDpi.Scale(this, UiMetrics.Shell.SidebarWidth);
            pnlLeft.Padding = Padding.Empty;
            pnlLeft.Paint -= SidebarPaint;
            pnlLeft.Paint += SidebarPaint;

            pnlBrand.Height = UiDpi.Scale(this, UiMetrics.Shell.BrandHeaderHeight);
            pnlBrand.Padding = UiDpi.Scale(this, new Padding(
                UiMetrics.Shell.SidebarInnerHorizontal,
                UiMetrics.Spacing.Small,
                UiMetrics.Shell.SidebarInnerHorizontal,
                UiMetrics.Spacing.Small));

            lblAppName.Font = UiFonts.AppBrand;
            lblAppName.ForeColor = UiThemeColors.TextOnDark;
            lblAppName.TextAlign = ContentAlignment.MiddleLeft;
            lblAppName.AutoEllipsis = true;
            lblAppName.Location = new Point(
                UiDpi.Scale(this, UiMetrics.Shell.SidebarInnerHorizontal),
                UiDpi.Scale(this, 4));
            lblAppName.Size = new Size(
                UiDpi.Scale(this, UiMetrics.Shell.NavButtonWidth),
                UiDpi.Scale(this, 20));

            lblUser.Font = UiFonts.Caption;
            lblUser.ForeColor = UiThemeColors.TextMuted;
            lblUser.AutoEllipsis = true;
            lblUser.Location = new Point(
                UiDpi.Scale(this, UiMetrics.Shell.SidebarInnerHorizontal),
                UiDpi.Scale(this, 25));
            lblUser.Size = new Size(
                UiDpi.Scale(this, UiMetrics.Shell.NavButtonWidth),
                UiDpi.Scale(this, 18));

            pnlContext.Height = UiDpi.Scale(this, UiMetrics.Shell.ContextHeight);
            pnlContext.Padding = UiDpi.Scale(this, new Padding(
                UiMetrics.Shell.SidebarInnerHorizontal,
                UiMetrics.Spacing.Small,
                UiMetrics.Shell.SidebarInnerHorizontal,
                UiMetrics.Spacing.Medium));

            pnlContext.Paint -= SidebarContextPaint;
            pnlContext.Paint += SidebarContextPaint;

            LblMedecin.Font = UiFonts.CaptionBold;
            LblMedecin.ForeColor = UiThemeColors.TextOnDark;
            LblMedecin.Location = new Point(
                UiDpi.Scale(this, UiMetrics.Shell.SidebarInnerHorizontal),
                UiDpi.Scale(this, 6));
            LblMedecin.AutoSize = true;

            CboMedecin.Font = UiFonts.Input;
            CboMedecin.Height = UiDpi.Scale(this, UiMetrics.ControlHeight.Combo);
            CboMedecin.Width = UiDpi.Scale(this, UiMetrics.Shell.NavButtonWidth);
            CboMedecin.Location = new Point(
                UiDpi.Scale(this, UiMetrics.Shell.SidebarInnerHorizontal),
                UiDpi.Scale(this, 28));
            CboMedecin.BackColor = UiThemeColors.InputBackground;
            CboMedecin.ForeColor = UiThemeColors.TextPrimary;
            CboMedecin.FlatStyle = FlatStyle.Flat;
            CboMedecin.IntegralHeight = false;
            CboMedecin.DropDownHeight = UiDpi.Scale(this, 220);
        }

        private void ConfigurerMenu()
        {
            pnlMenuHost.Padding = Padding.Empty;
            pnlMenu.BackColor = UiThemeColors.NavBackground;
            pnlMenu.AutoScroll = false;

            ConfigurerBoutonNavigation(BtnAccueil);
            ConfigurerBoutonNavigation(BtnPatients);
            ConfigurerBoutonNavigation(BtnRendezVous);
            ConfigurerBoutonNavigation(BtnOrdonnances);
            ConfigurerBoutonNavigation(BtnPaiements);
            ConfigurerBoutonNavigation(BtnStock);
            ConfigurerBoutonNavigation(BtnConsommations);
            ConfigurerBoutonNavigation(BtnModelesOrdonnances);
            ConfigurerBoutonNavigation(BtnUtilisateurs);
            ConfigurerBoutonNavigation(BtnLogs);
        }

        private void ConfigurerFooter()
        {
            pnlFooter.Height = UiDpi.Scale(this, UiMetrics.Shell.FooterHeight);
            pnlFooter.Paint -= FooterPaint;
            pnlFooter.Paint += FooterPaint;

            ConfigurerBoutonFooter(BtnFermerEcran);
            ConfigurerBoutonFooterDanger(BtnQuitter);
        }

        private void ConfigurerHeader()
        {
            pnlHeader.Height = UiDpi.Scale(this, UiMetrics.Shell.HeaderHeight);
            pnlHeader.Padding = UiDpi.Scale(this, new Padding(
                UiMetrics.Shell.HeaderHorizontalPadding,
                UiMetrics.Shell.HeaderTopPadding,
                UiMetrics.Shell.HeaderHorizontalPadding,
                UiMetrics.Spacing.XSmall));

            pnlHeader.Paint -= HeaderPaint;
            pnlHeader.Paint += HeaderPaint;

            lblTitre.Font = UiFonts.PageTitle;
            lblTitre.ForeColor = UiThemeColors.TextPrimary;
            lblTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblTitre.Location = new Point(
                UiDpi.Scale(this, UiMetrics.Shell.HeaderHorizontalPadding),
                UiDpi.Scale(this, 4));
            lblTitre.Size = new Size(
                UiDpi.Scale(this, 420),
                UiDpi.Scale(this, 22));

            lblSousTitre.Font = UiFonts.Caption;
            lblSousTitre.ForeColor = UiThemeColors.TextSecondary;
            lblSousTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblSousTitre.Location = new Point(
                UiDpi.Scale(this, UiMetrics.Shell.HeaderHorizontalPadding),
                UiDpi.Scale(this, 26));
            lblSousTitre.Size = new Size(
                UiDpi.Scale(this, 760),
                UiDpi.Scale(this, 16));
            lblSousTitre.AutoEllipsis = true;

            BtnToggleTheme.Visible = true;
            BtnToggleTheme.Enabled = true;

            UiButtonStyles.ApplySecondary(BtnToggleTheme);
            BtnToggleTheme.Width = UiDpi.Scale(this, 96);
            BtnToggleTheme.Height = UiDpi.Scale(this, UiMetrics.ControlHeight.ButtonSecondary);
            BtnToggleTheme.Text = "Thème";
        }

        private void ConfigurerMain()
        {
            pnlMain.BackColor = UiThemeColors.AppBackground;
            pnlMain.Padding = Padding.Empty;
        }

        private static void ConfigurerPanelShell(Control panel, Color backColor, Color foreColor)
        {
            if (panel == null)
            {
                return;
            }

            panel.BackColor = backColor;
            panel.ForeColor = foreColor;
            panel.Invalidate();
        }

        // CORRECTIF (bug confirmé) : la version précédente appelait d'abord
        // UiButtonStyles.ApplyNav(Button), qui calcule déjà Width/Height/Padding corrects via
        // UiDpi.Scale(...), puis écrasait immédiatement ces trois valeurs avec les constantes
        // UiMetrics brutes (non mises à l'échelle) : "Button.Width = UiMetrics.Shell.NavButtonWidth;"
        // etc. Au premier affichage, navigationThemeManager.ApplyDefaultStyle(Button) rappelait
        // UiButtonStyles.ApplyNav une seconde fois via EnsureNavStyle (garde à usage unique par
        // bouton, mémorisée dans une ConditionalWeakTable) et corrigeait donc la largeur par
        // hasard. Mais à CHAQUE rafraîchissement suivant (changement de thème, changement de
        // DPI en déplaçant la fenêtre vers un autre écran) — c'est-à-dire précisément les cas que
        // OnThemeApplied gère maintenant — EnsureNavStyle ne réexécute plus ApplyNav (son garde
        // a déjà été consommé), si bien que la largeur des boutons de navigation retombait
        // silencieusement à sa valeur 96 DPI non mise à l'échelle, désynchronisée de leur hauteur
        // (qui, elle, reste recalculée par NavigationThemeManager.ApplyButtonState à chaque
        // appel). Le correctif consiste à ne plus ré-écraser ce que UiButtonStyles.ApplyNav a
        // déjà calculé correctement : seuls le câblage des événements de survol et l'application
        // de l'état de navigation restent nécessaires ici.
        private void ConfigurerBoutonNavigation(Button Button)
        {
            if (Button == null)
            {
                return;
            }

            Button.MouseEnter -= NavButtonMouseEnter;
            Button.MouseLeave -= NavButtonMouseLeave;

            Button.MouseEnter += NavButtonMouseEnter;
            Button.MouseLeave += NavButtonMouseLeave;

            navigationThemeManager.ApplyDefaultStyle(Button);
        }

        // CORRECTIF (même bug que ci-dessus) : UiButtonStyles.ApplySidebarUtilityButton appelle
        // en interne ApplyBase(Button, height), qui pose déjà "Button.Height = UiDpi.Scale(...)",
        // et pose elle-même "b.Width = UiDpi.Scale(b, UiMetrics.Shell.FooterButtonWidth)". Les
        // deux lignes "Button.Width = UiMetrics.Shell.FooterButtonWidth;" et
        // "Button.Height = UiMetrics.ControlHeight.ButtonSecondary;" qui suivaient écrasaient ce
        // calcul avec des valeurs non mises à l'échelle : supprimées.
        private void ConfigurerBoutonFooter(Button Button)
        {
            if (Button == null)
            {
                return;
            }

            UiButtonStyles.ApplySidebarUtilityButton(Button);
        }

        private void ConfigurerBoutonFooterDanger(Button Button)
        {
            if (Button == null)
            {
                return;
            }

            UiButtonStyles.ApplySidebarDangerButton(Button);
        }

        #endregion

        #region Shell painting

        private void NavButtonMouseEnter(object sender, EventArgs e)
        {
            navigationThemeManager.ApplyHover(sender as Button);
        }

        private void NavButtonMouseLeave(object sender, EventArgs e)
        {
            navigationThemeManager.RemoveHover(sender as Button);
        }

        private void SidebarPaint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(UiThemeColors.NavDivider))
            {
                e.Graphics.DrawLine(
                    pen,
                    pnlLeft.Width - 1,
                    0,
                    pnlLeft.Width - 1,
                    pnlLeft.Height);
            }
        }

        private void SidebarContextPaint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(UiThemeColors.NavDivider))
            {
                e.Graphics.DrawLine(
                    pen,
                    UiDpi.Scale(this, UiMetrics.Shell.SidebarInnerHorizontal),
                    pnlContext.Height - 1,
                    pnlContext.Width - UiDpi.Scale(this, UiMetrics.Shell.SidebarInnerHorizontal),
                    pnlContext.Height - 1);
            }
        }

        private void FooterPaint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(UiThemeColors.NavDivider))
            {
                e.Graphics.DrawLine(
                    pen,
                    UiDpi.Scale(this, UiMetrics.Shell.SidebarInnerHorizontal),
                    0,
                    pnlFooter.Width - UiDpi.Scale(this, UiMetrics.Shell.SidebarInnerHorizontal),
                    0);
            }
        }

        private void HeaderPaint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(UiThemeColors.Border))
            {
                e.Graphics.DrawLine(
                    pen,
                    0,
                    pnlHeader.Height - 1,
                    pnlHeader.Width,
                    pnlHeader.Height - 1);
            }
        }

        private void ActiverDoubleBuffering()
        {
            // ThemedForm pose déjà DoubleBuffered = true sur la Form elle-même dans son
            // constructeur ; seuls les panneaux enfants (propriété DoubleBuffered protégée,
            // accessible uniquement par réflexion) ont encore besoin d'être traités ici.
            EnableDoubleBuffer(pnlLeft);
            EnableDoubleBuffer(pnlBrand);
            EnableDoubleBuffer(pnlContext);
            EnableDoubleBuffer(pnlHeader);
            EnableDoubleBuffer(pnlMenuHost);
            EnableDoubleBuffer(pnlMenu);
            EnableDoubleBuffer(pnlFooter);
            EnableDoubleBuffer(pnlMain);
        }

        private static void EnableDoubleBuffer(Control control)
        {
            if (control == null)
            {
                return;
            }

            PropertyInfo property = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (property != null)
            {
                property.SetValue(control, true, null);
            }
        }

        #endregion

        #region User context

        private string ConstruireTexteUtilisateur(UserSessionDto session)
        {
            if (session == null)
            {
                return "Non connecté";
            }

            return string.Format("{0} - {1}", session.Username, session.RoleMedical);
        }

        private void ChargerMedecins()
        {
            List<UtilisateurListItemDto> utilisateurs =
                utilisateurAppService.RechercherTous().ToList();

            List<UtilisateurListItemDto> medecins = utilisateurs
                .Where(u => u.RoleMedical == RoleMedical.Medecin)
                .ToList();

            CboMedecin.DisplayMember = nameof(UtilisateurListItemDto.Username);
            CboMedecin.ValueMember = nameof(UtilisateurListItemDto.Id);
            CboMedecin.DataSource = medecins;

            RoleMedical role = userContext.CurrentRoleMedical;
            int? currentUserId = userContext.CurrentUserId;

            if (role == RoleMedical.Medecin && currentUserId.HasValue)
            {
                UtilisateurListItemDto currentMed = medecins.FirstOrDefault(
                    m => m.Id == currentUserId.Value);

                if (currentMed != null)
                {
                    CboMedecin.SelectedValue = currentUserId.Value;
                    userContext.SetCurrentMedecin(currentMed.Id, currentMed.Username);

                    lblUser.Text = ConstruireTexteUtilisateur(userContext.GetCurrentUser());
                    return;
                }
            }

            if (userContext.CurrentMedecinId.HasValue &&
                medecins.Any(m => m.Id == userContext.CurrentMedecinId.Value))
            {
                CboMedecin.SelectedValue = userContext.CurrentMedecinId.Value;
                lblUser.Text = ConstruireTexteUtilisateur(userContext.GetCurrentUser());
                return;
            }

            if (medecins.Count > 0)
            {
                CboMedecin.SelectedIndex = 0;

                UtilisateurListItemDto selected =
                    CboMedecin.SelectedItem as UtilisateurListItemDto;

                if (selected != null)
                {
                    userContext.SetCurrentMedecin(selected.Id, selected.Username);
                    lblUser.Text = ConstruireTexteUtilisateur(userContext.GetCurrentUser());
                }
            }
        }

        private void CboMedecinSelectedIndexChanged(object sender, EventArgs e)
        {
            UtilisateurListItemDto medecin = CboMedecin.SelectedItem as UtilisateurListItemDto;

            if (medecin == null)
            {
                return;
            }

            RoleMedical role = userContext.CurrentRoleMedical;
            int? currentUserId = userContext.CurrentUserId;

            if (role == RoleMedical.Medecin)
            {
                if (!currentUserId.HasValue)
                {
                    return;
                }

                if (medecin.Id != currentUserId.Value)
                {
                    CboMedecin.SelectedValue = currentUserId.Value;
                    return;
                }
            }

            userContext.SetCurrentMedecin(medecin.Id, medecin.Username);

            if (role == RoleMedical.Medecin)
            {
                lblUser.Text = medecin.Username + " - Médecin";
            }
            else
            {
                lblUser.Text = ConstruireTexteUtilisateur(userContext.GetCurrentUser());
            }
        }

        #endregion

        #region Authorization

        private void AppliquerAutorisationsInterface()
        {
            bool administrationEtModelesAccess =
                PeutAccederAuxFonctionsAdministrationEtModeles();

            BtnUtilisateurs.Visible = administrationEtModelesAccess;
            BtnLogs.Visible = administrationEtModelesAccess;
            BtnModelesOrdonnances.Visible = PeutAccederAuxModelesOrdonnances();
        }

        private bool PeutAccederAuxFonctionsAdministrationEtModeles()
        {
            RoleMedical role = userContext.CurrentRoleMedical;

            return role == RoleMedical.Admin ||
                   role == RoleMedical.SuperAdmin ||
                   role == RoleMedical.Medecin;
        }

        private bool PeutAccederAuDashboardAdministration()
        {
            RoleMedical role = userContext.CurrentRoleMedical;

            return role == RoleMedical.Admin ||
                   role == RoleMedical.SuperAdmin;
        }

        private bool PeutAccederAuxUtilisateurs()
        {
            return PeutAccederAuxFonctionsAdministrationEtModeles();
        }

        private bool PeutAccederAuxLogs()
        {
            return PeutAccederAuxFonctionsAdministrationEtModeles();
        }

        private bool PeutAccederAuxModelesOrdonnances()
        {
            return PeutAccederAuxFonctionsAdministrationEtModeles();
        }

        #endregion

        #region Navigation

        private void ActiverBouton(Button navButton, string titre)
        {
            navigationThemeManager.ActivateButton(navButton, pnlHeader, lblTitre);

            if (navButton != null && !string.IsNullOrWhiteSpace(titre))
            {
                lblTitre.Text = titre;
            }

            lblSousTitre.Text = ConstruireSousTitreEcran(titre);
        }

        private string ConstruireSousTitreEcran(string titre)
        {
            if (string.IsNullOrWhiteSpace(titre))
            {
                return string.Empty;
            }

            if (string.Equals(titre, "Tableau de bord", StringComparison.OrdinalIgnoreCase))
            {
                return "Vue d’ensemble, accès rapide aux modules et contexte actif.";
            }

            return "Module actif : " + titre;
        }

        private void ReinitialiserNavigation()
        {
            navigationThemeManager.Reset(pnlMenu.Controls);

            lblTitre.Text = "Tableau de bord";
            lblSousTitre.Text = "Vue d’ensemble, accès rapide aux modules et contexte actif.";
            pnlHeader.BackColor = UiThemeColors.ContentBackground;
        }

        #endregion

        #region Main content

        private void NettoyerZonePrincipale()
        {
            pnlMain.SuspendLayout();

            if (activeChildForm != null)
            {
                activeChildForm.Close();
                activeChildForm.Dispose();
                activeChildForm = null;
            }

            foreach (Control control in pnlMain.Controls.Cast<Control>().ToList())
            {
                control.Dispose();
            }

            pnlMain.Controls.Clear();
            pnlMain.Tag = null;

            pnlMain.Resize -= PnlMainResizeForDashboard;
            pnlMain.ResumeLayout();
        }

        private void OuvrirForm<TForm>(Button navButton)
            where TForm : Form
        {
            OuvrirFormIntegre<TForm>(navButton, null, null);
        }

        public void OuvrirActeFactureListForm()
        {
            OuvrirFormIntegre<ActeFactureListForm>(
                null,
                "Actes et facturation",
                "Consultez les actes, les paiements et l’état de facturation.");
        }

        private void OuvrirFormIntegre<TForm>(
            Button navButton,
            string titre,
            string sousTitre)
            where TForm : Form
        {
            NettoyerZonePrincipale();
            pnlMain.SuspendLayout();

            try
            {
                TForm form = Program.ServiceProvider.GetRequiredService<TForm>();

                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                form.BackColor = UiThemeColors.AppBackground;

                ThemeManager.Instance.ApplyToControlTree(form);

                pnlMain.Controls.Add(form);
                pnlMain.Tag = form;
                activeChildForm = form;

                if (navButton != null)
                {
                    ActiverBouton(navButton, form.Text);
                }
                else
                {
                    navigationThemeManager.Reset(pnlMenu.Controls);

                    lblTitre.Text = string.IsNullOrWhiteSpace(titre)
                        ? form.Text
                        : titre;

                    lblSousTitre.Text = string.IsNullOrWhiteSpace(sousTitre)
                        ? ConstruireSousTitreEcran(lblTitre.Text)
                        : sousTitre;
                }

                pnlHeader.BackColor = UiThemeColors.ContentBackground;

                form.Show();
                form.BringToFront();
            }
            finally
            {
                pnlMain.ResumeLayout(true);
            }
        }

        private void RafraichirContenuActif()
        {
            if (activeChildForm != null && !activeChildForm.IsDisposed)
            {
                activeChildForm.BackColor = UiThemeColors.AppBackground;
                ThemeManager.Instance.ApplyToControlTree(activeChildForm);
                activeChildForm.Invalidate(true);

                return;
            }

            foreach (Control control in pnlMain.Controls)
            {
                ThemeManager.Instance.ApplyToControlTree(control);
                control.Invalidate(true);
            }

            MettreAJourLargeurDashboardSiNecessaire();
        }

        private void AfficherDashboardAccueil()
        {
            NettoyerZonePrincipale();
            ReinitialiserNavigation();

            UserSessionDto session = userContext.GetCurrentUser();
            Control dashboard = CreerDashboardPanel(session);

            pnlMain.Controls.Add(dashboard);
            pnlMain.Tag = dashboard;

            pnlMain.Resize -= PnlMainResizeForDashboard;
            pnlMain.Resize += PnlMainResizeForDashboard;

            MettreAJourLargeurDashboardSiNecessaire();
        }

        private void PnlMainResizeForDashboard(object sender, EventArgs e)
        {
            MettreAJourLargeurDashboardSiNecessaire();
        }

        private void MettreAJourLargeurDashboardSiNecessaire()
        {
            Control dashboard = pnlMain.Tag as Control;

            if (dashboard == null || dashboard.IsDisposed)
            {
                return;
            }

            FlowLayoutPanel stack = TrouverDashboardStack(dashboard);

            if (stack == null)
            {
                return;
            }

            int availableWidth = Math.Max(
                760,
                pnlMain.ClientSize.Width - (UiMetrics.Spacing.ContentPadding * 2));

            stack.SuspendLayout();

            foreach (Control section in stack.Controls)
            {
                section.Width = availableWidth;

                FlowLayoutPanel cardsHost = section.Tag as FlowLayoutPanel;

                if (cardsHost != null)
                {
                    AjusterLargeurCartes(cardsHost, availableWidth);
                }
            }

            stack.ResumeLayout(true);
            dashboard.Invalidate(true);
        }

        private static FlowLayoutPanel TrouverDashboardStack(Control dashboard)
        {
            foreach (Control control in dashboard.Controls)
            {
                FlowLayoutPanel stack = control as FlowLayoutPanel;

                if (stack != null &&
                    string.Equals(
                        stack.Name,
                        "flpDashboardStack",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return stack;
                }
            }

            return null;
        }

        private Control CreerDashboardPanel(UserSessionDto session)
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiThemeColors.AppBackground,
                Padding = new Padding(UiMetrics.Spacing.ContentPadding)
            };

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 34,
                Text = "Tableau de bord",
                Font = UiFonts.PageTitle,
                ForeColor = UiThemeColors.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblSubtitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Text = session == null
                    ? "Bienvenue dans MedDeskPRO."
                    : string.Format(
                        "Bienvenue {0}. Sélectionnez un module pour accéder rapidement aux opérations essentielles.",
                        session.Username),
                Font = UiFonts.Body,
                ForeColor = UiThemeColors.TextSecondary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                Name = "flpDashboardStack",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, UiMetrics.Spacing.Small, 0, 0),
                Margin = Padding.Empty
            };

            stack.Controls.Add(CreerDashboardSectionResponsive(
                "Modules principaux",
                new Control[]
                {
                    CreerDashboardCard("Patients", "Liste et gestion des patients.", BtnPatientsClick),
                    CreerDashboardCard("Rendez-vous", "Agenda, planification et suivi.", BtnRendezVousClick),
                    CreerDashboardCard("Ordonnances", "Création et consultation.", BtnOrdonnancesClick),
                    CreerDashboardCard("Paiements", "Suivi des actes et règlements.", BtnPaiementsClick)
                },
                2));

            List<Control> secondaryCards = new List<Control>
            {
                CreerDashboardCard("Stock", "Inventaire et seuils minimums.", BtnStockClick),
                CreerDashboardCard("Consommations", "Suivi des consommations.", BtnConsommationsClick)
            };

            if (PeutAccederAuxModelesOrdonnances())
            {
                secondaryCards.Add(CreerDashboardCard(
                    "Modèles ordonnances",
                    "Bibliothèque de modèles.",
                    BtnModelesOrdonnancesClick));
            }

            stack.Controls.Add(CreerDashboardSectionResponsive(
                "Autres modules",
                secondaryCards.ToArray(),
                3));

            if (PeutAccederAuDashboardAdministration())
            {
                List<Control> adminCards = new List<Control>();

                if (PeutAccederAuxUtilisateurs())
                {
                    adminCards.Add(CreerDashboardCard(
                        "Utilisateurs",
                        "Gestion des comptes et accès.",
                        BtnUtilisateursClick));
                }

                if (PeutAccederAuxLogs())
                {
                    adminCards.Add(CreerDashboardCard(
                        "Logs",
                        "Traçabilité, événements et audit.",
                        BtnLogsClick));
                }

                if (adminCards.Count > 0)
                {
                    stack.Controls.Add(CreerDashboardSectionResponsive(
                        "Administration",
                        adminCards.ToArray(),
                        2));
                }
            }

            root.Controls.Add(stack);
            root.Controls.Add(lblSubtitle);
            root.Controls.Add(lblTitle);

            return root;
        }

        private Control CreerDashboardSectionResponsive(
            string title,
            Control[] cards,
            int preferredColumns)
        {
            if (cards == null)
            {
                cards = new Control[0];
            }

            Panel section = new Panel
            {
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, UiMetrics.Spacing.SectionSpacing),
                Padding = Padding.Empty,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            Label lblSection = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                Text = title,
                Font = UiFonts.SectionTitle,
                ForeColor = UiThemeColors.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty
            };

            FlowLayoutPanel cardsHost = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                Margin = new Padding(0, UiMetrics.Spacing.Medium, 0, 0),
                Padding = Padding.Empty,
                Tag = preferredColumns
            };

            foreach (Control card in cards)
            {
                cardsHost.Controls.Add(card);
            }

            section.Controls.Add(cardsHost);
            section.Controls.Add(lblSection);
            section.Tag = cardsHost;

            int initialWidth = Math.Max(
                760,
                pnlMain.ClientSize.Width - (UiMetrics.Spacing.ContentPadding * 2));

            section.Width = initialWidth;
            AjusterLargeurCartes(cardsHost, initialWidth);

            return section;
        }

        private void AjusterLargeurCartes(FlowLayoutPanel cardsHost, int availableWidth)
        {
            if (cardsHost == null)
            {
                return;
            }

            int preferredColumns = 1;

            if (cardsHost.Tag is int)
            {
                preferredColumns = (int)cardsHost.Tag;
            }

            int gap = UiMetrics.Spacing.Medium;
            int effectiveWidth = Math.Max(560, availableWidth);

            int columns;

            if (effectiveWidth >= 1180)
            {
                columns = preferredColumns;
            }
            else if (effectiveWidth >= 920)
            {
                columns = Math.Min(preferredColumns, 2);
            }
            else
            {
                columns = 1;
            }

            columns = Math.Max(1, columns);

            int totalGap = (columns - 1) * gap;
            int cardWidth = (effectiveWidth - totalGap) / columns;
            cardWidth = Math.Max(260, cardWidth);

            cardsHost.SuspendLayout();

            for (int index = 0; index < cardsHost.Controls.Count; index++)
            {
                Control card = cardsHost.Controls[index];

                card.Width = cardWidth;
                card.Height = 112;

                bool isLast = index == cardsHost.Controls.Count - 1;

                card.Margin = isLast
                    ? new Padding(0, 0, 0, gap)
                    : new Padding(0, 0, gap, gap);
            }

            cardsHost.ResumeLayout(true);
        }

        private Control CreerDashboardCard(
            string title,
            string description,
            EventHandler clickHandler)
        {
            Panel card = new Panel
            {
                BackColor = UiThemeColors.Surface,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(
                    UiMetrics.Card.PaddingHorizontal,
                    UiMetrics.Card.PaddingVertical,
                    UiMetrics.Card.PaddingHorizontal,
                    UiMetrics.Card.PaddingVertical),
                Cursor = Cursors.Hand,
                Margin = new Padding(
                    0,
                    0,
                    UiMetrics.Spacing.Medium,
                    UiMetrics.Spacing.Medium)
            };

            Label lblHint = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 18,
                Text = "Ouvrir",
                Font = UiFonts.CaptionBold,
                ForeColor = UiThemeColors.Primary,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            Label lblDescription = new Label
            {
                Dock = DockStyle.Fill,
                Text = description,
                Font = UiFonts.Body,
                ForeColor = UiThemeColors.TextSecondary,
                TextAlign = ContentAlignment.TopLeft,
                BackColor = Color.Transparent
            };

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Text = title,
                Font = UiFonts.SectionTitle,
                ForeColor = UiThemeColors.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            card.Controls.Add(lblDescription);
            card.Controls.Add(lblHint);
            card.Controls.Add(lblTitle);

            if (clickHandler != null)
            {
                card.Click += clickHandler;
                lblTitle.Click += clickHandler;
                lblDescription.Click += clickHandler;
                lblHint.Click += clickHandler;
            }

            card.MouseEnter += DashboardCardMouseEnter;
            card.MouseLeave += DashboardCardMouseLeave;

            lblTitle.MouseEnter += DashboardCardMouseEnter;
            lblTitle.MouseLeave += DashboardCardMouseLeave;

            lblDescription.MouseEnter += DashboardCardMouseEnter;
            lblDescription.MouseLeave += DashboardCardMouseLeave;

            lblHint.MouseEnter += DashboardCardMouseEnter;
            lblHint.MouseLeave += DashboardCardMouseLeave;

            return card;
        }

        private void DashboardCardMouseEnter(object sender, EventArgs e)
        {
            Panel card = TrouverCardDepuisSender(sender);

            if (card == null)
            {
                return;
            }

            card.BackColor = UiThemeColors.PrimarySofter;
            card.Invalidate();
        }

        private void DashboardCardMouseLeave(object sender, EventArgs e)
        {
            Panel card = TrouverCardDepuisSender(sender);

            if (card == null)
            {
                return;
            }

            card.BackColor = UiThemeColors.Surface;
            card.Invalidate();
        }

        private Panel TrouverCardDepuisSender(object sender)
        {
            if (sender is Panel)
            {
                return (Panel)sender;
            }

            Control control = sender as Control;

            return control != null
                ? control.Parent as Panel
                : null;
        }

        #endregion

        #region Navigation actions

        private void BtnAccueilClick(object sender, EventArgs e)
        {
            AfficherDashboardAccueil();
        }

        private void BtnPatientsClick(object sender, EventArgs e)
        {
            OuvrirForm<PatientListForm>(BtnPatients);
        }

        private void BtnRendezVousClick(object sender, EventArgs e)
        {
            OuvrirForm<RendezVousListForm>(BtnRendezVous);
        }

        private void BtnOrdonnancesClick(object sender, EventArgs e)
        {
            OuvrirForm<OrdonnanceListForm>(BtnOrdonnances);
        }

        private void BtnPaiementsClick(object sender, EventArgs e)
        {
            OuvrirForm<PaiementListForm>(BtnPaiements);
        }

        private void BtnStockClick(object sender, EventArgs e)
        {
            OuvrirForm<StockListForm>(BtnStock);
        }

        private void BtnConsommationsClick(object sender, EventArgs e)
        {
            OuvrirForm<ConsommationListForm>(BtnConsommations);
        }

        private void BtnUtilisateursClick(object sender, EventArgs e)
        {
            if (!PeutAccederAuxUtilisateurs())
            {
                MessageBox.Show(
                    this,
                    "Accès réservé aux profils Admin, SuperAdmin et Médecin.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            OuvrirForm<UtilisateurListForm>(BtnUtilisateurs);
        }

        private void BtnLogsClick(object sender, EventArgs e)
        {
            if (!PeutAccederAuxLogs())
            {
                MessageBox.Show(
                    this,
                    "Accès réservé aux profils Admin, SuperAdmin et Médecin.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            OuvrirForm<LogsForm>(BtnLogs);
        }

        private void BtnModelesOrdonnancesClick(object sender, EventArgs e)
        {
            if (!PeutAccederAuxModelesOrdonnances())
            {
                MessageBox.Show(
                    this,
                    "Accès réservé aux profils Admin, SuperAdmin et Médecin.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            OuvrirForm<ModeleOrdonnanceListForm>(BtnModelesOrdonnances);
        }

        private void BtnFermerEcranClick(object sender, EventArgs e)
        {
            AfficherDashboardAccueil();
        }

        private void BtnQuitterClick(object sender, EventArgs e)
        {
            userContext.Clear();

            LoginForm loginForm =
                Program.ServiceProvider.GetRequiredService<LoginForm>();

            loginForm.Show();
            Close();
        }

        #endregion

        private void BtnToggleThemeClick(object sender, EventArgs e)
        {
            UiThemeColors.ToggleDarkMode();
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

                if (navigationThemeManager != null)
                {
                    navigationThemeManager.Dispose();
                }

                if (activeChildForm != null)
                {
                    activeChildForm.Dispose();
                    activeChildForm = null;
                }

                if (components != null)
                {
                    components.Dispose();
                }
            }

            base.Dispose(disposing);
        }
    }
}
