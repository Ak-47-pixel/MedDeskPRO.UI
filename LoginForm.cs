using MedDeskPRO.Models.Security;
using MedDeskPRO.Services;
using MedDeskPRO.Services.Applica;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class LoginForm : ThemedForm
    {
        private readonly IAuthAppService authAppService;
        private readonly IUserContext userContext;
        private bool busy;

        public LoginForm(IAuthAppService authAppService, IUserContext userContext)
        {
            this.authAppService = authAppService ?? throw new ArgumentNullException(nameof(authAppService));
            this.userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));

            InitializeComponent();

            KeyPreview = true;
            KeyDown += LoginFormKeyDown;

            UiButtonStyles.ApplyPrimary(BtnLogin);
            UiButtonStyles.ApplySecondary(BtnAnnuler);
        }

        protected override void OnThemeApplied()
        {
            base.OnThemeApplied();

            ApplyBrandHeader();
            UiSurfaceStyles.ApplyFieldLabel(lblUsername);
            UiSurfaceStyles.ApplyFieldLabel(lblPassword);
            ApplyErrorStyle();

            // NXRUI : palette globale + contrôles NXRUI éventuels (Button, ...)
            NxRuiThemeAdapter.TryApplyPalette(UiThemeColors.Palette);
            NxRuiThemeAdapter.ApplyControlTreeTheme(this);
        }

        private void ApplyBrandHeader()
        {
            if (pnlHeader == null || pnlHeader.IsDisposed) return;

            pnlHeader.BackColor = UiThemeColors.Primary;

            if (lblBrand != null && !lblBrand.IsDisposed)
            {
                lblBrand.ForeColor = UiThemeColors.TextOnPrimary;
                lblBrand.Font = UiFonts.AppBrand;
                lblBrand.BackColor = Color.Transparent;
            }
        }

        // Appelé UNIQUEMENT au changement de thème (bordure, rayon, padding).
        private void ApplyErrorStyle()
        {
            if (pnlError == null || pnlError.IsDisposed) return;

            pnlError.BackColor = UiThemeColors.EditInvalidBackground;

            if (pnlError.Padding != new Padding(10, 6, 10, 6))
            {
                pnlError.Padding = new Padding(10, 6, 10, 6);
            }

            UiSurfaceStyles.ApplyBorder(pnlError, () => UiThemeColors.EditInvalidBorder, 1);
            NxRuiVisuals.ApplyCornerRadius(pnlError, UiMetrics.CornerRadius.Small);

            if (lblError != null && !lblError.IsDisposed)
            {
                lblError.ForeColor = UiThemeColors.EditInvalidText;
                lblError.Font = UiFonts.FormLabelBold;
                lblError.BackColor = Color.Transparent;
            }
        }

        // Ne touche plus au style : texte + visibilité seulement.
        private void SetError(string message)
        {
            string text = message ?? string.Empty;

            if (lblError.Text != text) lblError.Text = text;

            bool visible = text.Length > 0;
            if (pnlError.Visible != visible) pnlError.Visible = visible;
        }

        private void LoginFormLoad(object sender, EventArgs e)
        {
            SetError(null);
            TxtUsername.Focus();
        }

        private async void BtnLoginClick(object sender, EventArgs e)
        {
            if (busy) return;

            SetError(null);

            string username = TxtUsername.Text.Trim();
            string password = TxtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                SetError("Veuillez saisir le nom d'utilisateur et le mot de passe.");
                return;
            }

            busy = true;
            UseWaitCursor = true;
            BtnLogin.Text = "Connexion...";
            BtnLogin.Update(); // repeint immédiatement avant le travail

            try
            {
                // Accès base + hash du mot de passe hors du thread UI
                UserSessionDto session = await Task.Run(() => authAppService.TryLogin(username, password));

                if (IsDisposed) return;

                if (session == null)
                {
                    SetError("Login ou mot de passe incorrect.");
                    TxtPassword.SelectAll();
                    TxtPassword.Focus();
                    return;
                }

                var mainForm = Program.ServiceProvider.GetRequiredService<MainForm>();

                mainForm.Show();
                Hide();
            }
            catch (Exception ex)
            {
                SetError(ex.Message);
                TxtPassword.SelectAll();
                TxtPassword.Focus();
            }
            finally
            {
                busy = false;
                UseWaitCursor = false;
                BtnLogin.Text = "Connexion";
            }
        }

        private void BtnAnnulerClick(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginFormKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.Alt && e.KeyCode == Keys.D)
            {
                RunLoginDiagnostics();
                e.Handled = true;
            }
        }

        private void RunLoginDiagnostics()
        {
            try
            {
                string username = TxtUsername.Text.Trim();
                string password = TxtPassword.Text;

                if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show(
                        "Diag username vide.",
                        "Diag",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                using (var scope = Program.ServiceProvider.CreateScope())
                {
                    var provider = scope.ServiceProvider;
                    var utilisateurService = provider.GetRequiredService<IUtilisateurService>();
                    var passwordHasher = provider.GetRequiredService<IPasswordHasher>();

                    var user = utilisateurService.ObtenirParUsername(username);
                    if (user == null)
                    {
                        MessageBox.Show(
                            "Diag : aucun utilisateur trouvé pour ce username.",
                            "Diag Login",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    bool pwdOk = passwordHasher.VerifyPassword(password, user.PasswordHash);

                    string hashPreview = user.PasswordHash == null
                        ? null
                        : user.PasswordHash.Length > 40
                            ? user.PasswordHash.Substring(0, 40) + "..."
                            : user.PasswordHash;

                    MessageBox.Show(
                        "Diag Login"
                        + Environment.NewLine + "Id = " + user.Id
                        + Environment.NewLine + "Username = " + user.Username
                        + Environment.NewLine + "Role = " + user.Role
                        + Environment.NewLine + "RoleMedical = " + user.RoleMedical
                        + Environment.NewLine + "Hash présent = " + hashPreview
                        + Environment.NewLine + "Password OK = " + pwdOk,
                        "Diag Login",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Diag erreur : " + ex.Message,
                    "Diag Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}