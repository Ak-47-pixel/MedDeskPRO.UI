using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class ModeleOrdonnanceEditForm : Form
    {
        private static readonly Color EditZoneBackColor = UiThemeColors.Primary;
        private static readonly Color EditZoneForeColor = Color.White;

        private readonly IModeleOrdonnanceAppService _appService;

        private int? _currentId;
        private bool _isSaving;

        private ResponsiveFormScaler _responsiveScaler;

        public ModeleOrdonnanceEditForm(IModeleOrdonnanceAppService appService)
        {
            _appService = appService ?? throw new ArgumentNullException(nameof(appService));

            InitializeComponent();

            ConfigureFormBehavior();
            ApplyMedDeskProTheme();
            ConfigureResponsiveForm();
        }

        private bool EstModeEdition
        {
            get { return _currentId.HasValue && _currentId.Value > 0; }
        }

        public void ChargerPourEdition(int id)
        {
            if (id <= 0)
                throw new InvalidOperationException("Impossible d'ouvrir l'édition : identifiant du modèle invalide.");

            var dto = _appService.ObtenirParId(id);
            if (dto == null)
                throw new InvalidOperationException("Modèle d'ordonnance introuvable.");

            _currentId = dto.Id;
            RemplirChamps(dto);
            MettreAJourTitre();
        }

        public void ChargerPourCreation()
        {
            _currentId = null;

            RemplirChamps(new ModeleOrdonnanceDto
            {
                Id = 0,
                Actif = true,
                Logopath = null,
                TexteEntete = null,
                TextePied = null
            });

            MettreAJourTitre();
        }

        private void ConfigureFormBehavior()
        {
            KeyPreview = true;
            KeyDown += ModeleOrdonnanceEditForm_KeyDown;

            txtLogoPath.MaxLength = 500;

            txtHeader.ScrollBars = ScrollBars.Vertical;
            txtFooter.ScrollBars = ScrollBars.Vertical;

            AcceptButton = btnSauvegarder;
            CancelButton = btnAnnuler;
        }

        private void ConfigureResponsiveForm()
        {
            MinimumSize = new Size(840, 520);
            MaximumSize = Size.Empty;

            _responsiveScaler = this.EnableResponsiveScaling(scaler =>
            {
                scaler.MinScaleFactor = 0.96f;
                scaler.MaxScaleFactor = 1.08f;
                scaler.MinFontSize = 9.0f;
                scaler.MinHeadlineFontSize = 12.5f;
                scaler.ResizeFonts = true;
                scaler.ResizeControlBounds = true;
                scaler.ResizeLooseControls = false;
                scaler.ResizePaddingAndMargins = false;
                scaler.ResizeDataGridViewRows = true;
                scaler.RespectFixedDialogForms = false;
            });
        }

        private void ApplyMedDeskProTheme()
        {
            ThemeManager.Instance.ApplyToForm(this);

            ApplyEditZoneStyles();
            ApplyEditZoneLabels();
            ApplyInputStyles();
            ApplyButtonStyles();

            lblTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblTitre.Font = UiFonts.PageTitle;
            lblTitre.ForeColor = UiThemeColors.TextOnDark;

            lblSousTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblSousTitre.Font = UiFonts.Body;
            lblSousTitre.ForeColor = UiThemeColors.TextOnDark;
        }

        private void ApplyEditZoneStyles()
        {
            ApplyEditZone(this);
            ApplyEditZone(tlpRoot);
            ApplyEditZone(pnlHeader);
            ApplyEditZone(tlpHeader);
            ApplyEditZone(pnlBody);
            ApplyEditZone(tlpBody);
            ApplyEditZone(pnlContent);
            ApplyEditZone(tlpContent);
            ApplyEditZone(pnlSection1);
            ApplyEditZone(tlpSection1);
            ApplyEditZone(pnlSection2);
            ApplyEditZone(tlpSection2);
            ApplyEditZone(pnlFooter);
            ApplyEditZone(tlpFooter);
            ApplyEditZone(flpActions);
        }

        private static void ApplyEditZone(Control control)
        {
            if (control == null)
                return;

            control.BackColor = EditZoneBackColor;
            control.ForeColor = EditZoneForeColor;
        }

        private void ApplyEditZoneLabels()
        {
            UiSurfaceStyles.ApplyEditZoneLabel(lblTitre);
            UiSurfaceStyles.ApplyEditZoneLabel(lblSousTitre);
            UiSurfaceStyles.ApplyEditZoneLabel(lblSectionIdentite);
            UiSurfaceStyles.ApplyEditZoneLabel(lblSectionTextes);

            ApplyFieldLabel(lblLogoPath);
            ApplyFieldLabel(lblHeader);
            ApplyFieldLabel(lblFooter);
        }

        private static void ApplyFieldLabel(Label label)
        {
            if (label == null)
                return;

            label.BackColor = Color.Transparent;
            label.ForeColor = Color.White;
            label.Font = UiFonts.BodyBold;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void ApplyInputStyles()
        {
            ApplyEditTextBox(txtLogoPath);
            ApplyEditTextBox(txtHeader);
            ApplyEditTextBox(txtFooter);
        }

        private static void ApplyEditTextBox(TextBox textBox)
        {
            if (textBox == null)
                return;

            ThemeManager.Instance.ApplyToTextBoxBase(textBox);

            textBox.BackColor = UiThemeColors.Surface;
            textBox.ForeColor = UiThemeColors.TextPrimary;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = UiFonts.Input;
        }

        private void ApplyButtonStyles()
        {
            UiButtonStyles.ApplyTertiary(btnSauvegarder);
            UiButtonStyles.ApplyTertiary(btnAnnuler);
            UiButtonStyles.ApplyTertiary(btnBrowseLogo);
            UiButtonStyles.ApplyTertiary(btnClearLogo);
        }

        private void MettreAJourTitre()
        {
            if (EstModeEdition)
            {
                Text = "Modifier le modèle d'ordonnance";
                lblTitre.Text = "Modifier le modèle d'ordonnance";
                lblSousTitre.Text = "Consultez et mettez à jour les informations du modèle.";
            }
            else
            {
                Text = "Nouveau modèle d'ordonnance";
                lblTitre.Text = "Nouveau modèle d'ordonnance";
                lblSousTitre.Text = "Définissez les informations du modèle d'ordonnance.";
            }
        }

        private void RemplirChamps(ModeleOrdonnanceDto dto)
        {
            txtLogoPath.Text = dto?.Logopath ?? string.Empty;
            txtHeader.Text = dto?.TexteEntete ?? string.Empty;
            txtFooter.Text = dto?.TextePied ?? string.Empty;
            chkActif.Checked = dto != null && dto.Actif;
        }

        private ModeleOrdonnanceDto ConstruireDtoDepuisEcran()
        {
            return new ModeleOrdonnanceDto
            {
                Id = EstModeEdition ? _currentId.Value : 0,
                Logopath = string.IsNullOrWhiteSpace(txtLogoPath.Text) ? null : txtLogoPath.Text.Trim(),
                TexteEntete = string.IsNullOrWhiteSpace(txtHeader.Text) ? null : txtHeader.Text.Trim(),
                TextePied = string.IsNullOrWhiteSpace(txtFooter.Text) ? null : txtFooter.Text.Trim(),
                Actif = chkActif.Checked
            };
        }

        private void BtnBrowseLogo_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Sélectionner un logo";
                ofd.Filter = "Fichiers image|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Tous les fichiers|*.*";
                ofd.CheckFileExists = true;
                ofd.Multiselect = false;

                if (!string.IsNullOrWhiteSpace(txtLogoPath.Text))
                {
                    try
                    {
                        var directory = Path.GetDirectoryName(txtLogoPath.Text);
                        if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
                            ofd.InitialDirectory = directory;
                    }
                    catch
                    {
                    }
                }

                if (ofd.ShowDialog(this) == DialogResult.OK)
                    txtLogoPath.Text = ofd.FileName;
            }
        }

        private void BtnClearLogo_Click(object sender, EventArgs e)
        {
            txtLogoPath.Text = string.Empty;
        }

        private void BtnSauvegarder_Click(object sender, EventArgs e)
        {
            if (_isSaving)
                return;

            try
            {
                ValiderSaisieUi();

                SetSavingState(true);

                var dto = ConstruireDtoDepuisEcran();

                if (EstModeEdition)
                {
                    _appService.MettreAJour(dto);

                    var dtoRecharge = _appService.ObtenirParId(_currentId.Value);
                    if (dtoRecharge == null)
                        throw new InvalidOperationException("Le modèle a été mis à jour mais n'a pas pu être rechargé.");

                    _currentId = dtoRecharge.Id;
                }
                else
                {
                    var newId = _appService.Creer(dto);

                    if (newId <= 0)
                        throw new InvalidOperationException("Création du modèle échouée : identifiant retourné invalide.");

                    var dtoRecharge = _appService.ObtenirParId(newId);
                    if (dtoRecharge == null)
                        throw new InvalidOperationException("Le modèle a été créé mais n'a pas pu être rechargé.");

                    _currentId = dtoRecharge.Id;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur de validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Une erreur inattendue est survenue : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetSavingState(false);
            }
        }

        private void ValiderSaisieUi()
        {
            var logoPath = txtLogoPath.Text == null ? null : txtLogoPath.Text.Trim();
            var texteEntete = txtHeader.Text == null ? null : txtHeader.Text.Trim();
            var textePied = txtFooter.Text == null ? null : txtFooter.Text.Trim();

            if (!string.IsNullOrWhiteSpace(logoPath) && logoPath.Length > 500)
                throw new InvalidOperationException("Le chemin du logo ne doit pas dépasser 500 caractères.");

            if (!string.IsNullOrWhiteSpace(texteEntete) && texteEntete.Length > 4000)
                throw new InvalidOperationException("Le texte d'entête ne doit pas dépasser 4000 caractères.");

            if (!string.IsNullOrWhiteSpace(textePied) && textePied.Length > 4000)
                throw new InvalidOperationException("Le texte de pied ne doit pas dépasser 4000 caractères.");

            if (!string.IsNullOrWhiteSpace(logoPath) && !File.Exists(logoPath))
            {
                var result = MessageBox.Show(
                    this,
                    "Le fichier du logo n'existe pas sur ce poste. Voulez-vous continuer malgré tout ?",
                    "Chemin de logo introuvable",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    throw new InvalidOperationException("Veuillez sélectionner un fichier logo valide ou vider le champ.");
            }
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            if (_isSaving)
                return;

            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ModeleOrdonnanceEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Escape)
                return;

            BtnAnnuler_Click(this, EventArgs.Empty);

            e.SuppressKeyPress = true;
            e.Handled = true;
        }

        private void SetSavingState(bool saving)
        {
            _isSaving = saving;

            btnSauvegarder.Enabled = !saving;
            btnAnnuler.Enabled = !saving;
            btnBrowseLogo.Enabled = !saving;
            btnClearLogo.Enabled = !saving;

            UseWaitCursor = saving;
            Cursor = saving ? Cursors.WaitCursor : Cursors.Default;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_responsiveScaler != null)
            {
                _responsiveScaler.Dispose();
                _responsiveScaler = null;
            }

            base.OnFormClosed(e);
        }
    }
}