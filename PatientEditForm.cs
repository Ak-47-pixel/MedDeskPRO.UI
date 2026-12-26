using MedDeskPRO.Domain.ValueObjects;
using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class PatientEditForm : Form
    {
        private readonly IPatientAppService patientAppService;

        private PatientDetailDto dto;
        private string currentPhotoPath;
        private ResponsiveFormScaler responsiveScaler;

        public PatientEditForm(IPatientAppService patientAppService)
        {
            if (patientAppService == null)
                throw new ArgumentNullException(nameof(patientAppService));

            this.patientAppService = patientAppService;

            InitializeComponent();
            ConfigureFormBehavior();
            ConfigureResponsiveForm();
            ApplyMedDeskProTheme();
        }

        private void ConfigureFormBehavior()
        {
            KeyPreview = true;
            KeyDown -= PatientEditForm_KeyDown;
            KeyDown += PatientEditForm_KeyDown;

            txtNom.MaxLength = 100;
            txtPrenom.MaxLength = 100;
            txtTelephone.MaxLength = 30;
            txtCin.MaxLength = 25;
            txtAdresse.MaxLength = 300;
            txtAntecedents.MaxLength = 4000;

            txtNom.CharacterCasing = CharacterCasing.Upper;
            txtPrenom.CharacterCasing = CharacterCasing.Upper;
            txtCin.CharacterCasing = CharacterCasing.Upper;

            AcceptButton = btnOk;
            CancelButton = btnAnnuler;
        }

        private void ConfigureResponsiveForm()
        {
            MinimumSize = new Size(840, 520);
            MaximumSize = Size.Empty;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            AutoScroll = true;

            pnlPhotoInner.Anchor = AnchorStyles.None;
            pnlPhotoOuter.Resize -= PnlPhotoOuter_Resize;
            pnlPhotoOuter.Resize += PnlPhotoOuter_Resize;

            responsiveScaler = this.EnableResponsiveScaling(s =>
            {
                s.MinScaleFactor = 0.85f;
                s.MaxScaleFactor = 1.15f;
                s.ResizeLooseControls = false;
                s.ResizePaddingAndMargins = false;
                s.ResizeDataGridViewRows = false;
                s.MinFontSize = 8.25f;
                s.MinHeadlineFontSize = 10f;
            });
        }

        private void ApplyMedDeskProTheme()
        {
            ThemeManager.Instance.ApplyToForm(this);

            ApplyShellSurfaces();
            ApplyHeader();
            ApplySectionCards();
            ApplySectionLabels();
            ApplyFieldLabels();
            ApplyInputStyles();
            ApplyPhotoStyles();
            ApplyButtonStyles();
        }

        private void ApplyShellSurfaces()
        {
            BackColor = UiThemeColors.AppBackground;
            ForeColor = UiThemeColors.TextPrimary;
            Font = UiFonts.Body;

            ApplySurfacePanel(pnlBody);
            ApplySurfacePanel(pnlFooter);

            pnlBody.Padding = new Padding(
                UiMetrics.PagePadding,
                UiMetrics.Spacing.Medium,
                UiMetrics.PagePadding,
                UiMetrics.Spacing.Medium);

            pnlFooter.Padding = new Padding(
                UiMetrics.PagePadding,
                UiMetrics.Spacing.Medium,
                UiMetrics.PagePadding,
                UiMetrics.Spacing.Medium);
        }

        private void ApplyHeader()
        {
            UiSurfaceStyles.ApplyHeaderPanel(pnlHeader);

            UiSurfaceStyles.ApplyTitleLabel(lblTitre);
            UiSurfaceStyles.ApplyCaptionLabel(lblSousTitre);

            lblTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblSousTitre.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void ApplySectionCards()
        {
            ApplyCardPanel(pnlIdentite);
            ApplyCardPanel(pnlContact);
            ApplyCardPanel(pnlPhoto);
            ApplyCardPanel(pnlDossierMedical);

            ApplyInnerTableLayout(tlpIdentite);
            ApplyInnerTableLayout(tlpContact);
            ApplyInnerTableLayout(tlpPhoto);
            ApplyInnerTableLayout(tlpDossierMedical);

            ApplyInnerTableLayout(tlpLeftColumn);
            ApplyInnerTableLayout(tlpRightColumn);
            ApplyInnerTableLayout(tlpBody);
            ApplyInnerTableLayout(tlpFooter);
        }

        private static void ApplySurfacePanel(Panel panel)
        {
            if (panel == null)
                return;

            panel.BackColor = UiThemeColors.AppBackground;
            panel.ForeColor = UiThemeColors.TextPrimary;
            panel.BorderStyle = BorderStyle.None;
            panel.Margin = Padding.Empty;
        }

        private static void ApplyCardPanel(Panel panel)
        {
            if (panel == null)
                return;

            panel.BackColor = UiThemeColors.Surface;
            panel.ForeColor = UiThemeColors.TextPrimary;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Padding = new Padding(UiMetrics.Panel.PaddingLarge);
            panel.Margin = new Padding(0, 0, 0, UiMetrics.Spacing.Medium);
        }

        private static void ApplyInnerTableLayout(TableLayoutPanel table)
        {
            if (table == null)
                return;

            table.BackColor = Color.Transparent;
            table.ForeColor = UiThemeColors.TextPrimary;
            table.Margin = Padding.Empty;
            table.Padding = Padding.Empty;
        }

        private void ApplySectionLabels()
        {
            ApplySectionLabel(lblSectionIdentite);
            ApplySectionLabel(lblSectionContact);
            ApplySectionLabel(lblSectionPhoto);
            ApplySectionLabel(lblSectionDossierMedical);
        }

        private static void ApplySectionLabel(Label label)
        {
            if (label == null)
                return;

            label.BackColor = Color.Transparent;
            label.ForeColor = UiThemeColors.TextPrimary;
            label.Font = UiFonts.SectionTitle;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void ApplyFieldLabels()
        {
            ApplyFieldLabel(lblNom);
            ApplyFieldLabel(lblPrenom);
            ApplyFieldLabel(lblDateNaissance);
            ApplyFieldLabel(lblTelephone);
            ApplyFieldLabel(lblCin);
            ApplyFieldLabel(lblAdresse);
            ApplyFieldLabel(lblAntecedents);
        }

        private static void ApplyFieldLabel(Label label)
        {
            if (label == null)
                return;

            label.BackColor = Color.Transparent;
            label.ForeColor = UiThemeColors.TextSecondary;
            label.Font = UiFonts.BodyBold;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void ApplyInputStyles()
        {
            ApplyInputTextBox(txtNom);
            ApplyInputTextBox(txtPrenom);
            ApplyInputTextBox(txtTelephone);
            ApplyInputTextBox(txtCin);
            ApplyInputTextBox(txtAdresse);
            ApplyInputTextBox(txtAntecedents);

            ThemeManager.Instance.ApplyToDateTimePicker(dtpDateNaissance);
        }

        private static void ApplyInputTextBox(TextBox textBox)
        {
            if (textBox == null)
                return;

            textBox.BackColor = UiThemeColors.InputBackground;
            textBox.ForeColor = UiThemeColors.TextPrimary;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = UiFonts.Input;
        }

        private void ApplyPhotoStyles()
        {
            pnlPhotoOuter.BackColor = UiThemeColors.SurfaceAlt;
            pnlPhotoOuter.BorderStyle = BorderStyle.FixedSingle;
            pnlPhotoOuter.ForeColor = UiThemeColors.TextPrimary;

            pnlPhotoInner.BackColor = UiThemeColors.Surface;
            pnlPhotoInner.BorderStyle = BorderStyle.FixedSingle;

            picPhoto.BackColor = UiThemeColors.SurfaceDisabled;
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;

            flpPhotoActions.BackColor = Color.Transparent;
        }

        private void ApplyButtonStyles()
        {
            UiButtonStyles.ApplyPrimary(btnOk);
            UiButtonStyles.ApplySecondary(btnAnnuler);
            UiButtonStyles.ApplySecondary(btnBrowsePhoto);
            UiButtonStyles.ApplyDanger(btnClearPhoto);
        }

        public void ChargerPatient(int? idPatient)
        {
            if (!idPatient.HasValue)
            {
                dto = new PatientDetailDto
                {
                    DateNaissance = DateTime.Today
                };

                currentPhotoPath = null;

                lblTitre.Text = "Nouveau patient";
                lblSousTitre.Text = "Remplissez les informations pour créer un nouveau dossier.";
            }
            else
            {
                dto = patientAppService.ObtenirParId(idPatient.Value);

                if (dto == null)
                {
                    ShowMessage("Patient introuvable.", "Information", MessageBoxIcon.Information);
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                lblTitre.Text = "Modifier le patient";
                lblSousTitre.Text = "Consultez et mettez à jour les informations du patient.";

                txtNom.Text = dto.Nom ?? string.Empty;
                txtPrenom.Text = dto.Prenom ?? string.Empty;
                txtAdresse.Text = dto.Adresse ?? string.Empty;
                txtTelephone.Text = dto.Telephone ?? string.Empty;
                txtCin.Text = dto.Cin ?? string.Empty;
                txtAntecedents.Text = dto.Antecedents ?? string.Empty;

                SetDateNaissance(dto.DateNaissance == default(DateTime)
                    ? DateTime.Today
                    : dto.DateNaissance);

                currentPhotoPath = dto.PhotoPath;
                ChargerPhotoDansPictureBox(currentPhotoPath);
            }

            CenterPhotoPanel();
        }

        private void SetDateNaissance(DateTime value)
        {
            DateTime date = value.Date;

            if (date < dtpDateNaissance.MinDate.Date)
                date = dtpDateNaissance.MinDate.Date;

            if (date > dtpDateNaissance.MaxDate.Date)
                date = dtpDateNaissance.MaxDate.Date;

            dtpDateNaissance.Value = date;
        }

        private void PatientEditForm_Load(object sender, EventArgs e)
        {
            CenterPhotoPanel();

            if (txtNom != null && txtNom.CanFocus)
                txtNom.Focus();
        }

        private void PatientEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Escape)
                return;

            BtnAnnuler_Click(this, EventArgs.Empty);

            e.SuppressKeyPress = true;
            e.Handled = true;
        }

        private void PnlPhotoOuter_Resize(object sender, EventArgs e)
        {
            CenterPhotoPanel();
        }

        private void CenterPhotoPanel()
        {
            if (pnlPhotoOuter == null || pnlPhotoInner == null)
                return;

            int left = (pnlPhotoOuter.ClientSize.Width - pnlPhotoInner.Width) / 2;
            int top = (pnlPhotoOuter.ClientSize.Height - pnlPhotoInner.Height) / 2;

            pnlPhotoInner.Left = Math.Max(0, left);
            pnlPhotoInner.Top = Math.Max(0, top);
        }

        private void ChargerPhotoDansPictureBox(string path)
        {
            ReleaseCurrentImage();

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return;

            try
            {
                using (FileStream fileStream = new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
                {
                    using (Image sourceImage = Image.FromStream(fileStream))
                    {
                        picPhoto.Image = new Bitmap(sourceImage);
                    }
                }
            }
            catch
            {
                picPhoto.Image = null;
            }
        }

        private void BtnBrowsePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Choisir une photo du patient",
                Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                CheckFileExists = true,
                Multiselect = false
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    ChargerPhotoDansPictureBox(dialog.FileName);
                    currentPhotoPath = dialog.FileName;
                    CenterPhotoPanel();
                }
                catch (Exception ex)
                {
                    ShowMessage(
                        "Impossible de charger l’image sélectionnée." + Environment.NewLine + ex.Message,
                        "Photo",
                        MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnClearPhoto_Click(object sender, EventArgs e)
        {
            currentPhotoPath = null;
            ChargerPhotoDansPictureBox(null);
            CenterPhotoPanel();
        }

        private void ReleaseCurrentImage()
        {
            if (picPhoto == null || picPhoto.Image == null)
                return;

            Image image = picPhoto.Image;
            picPhoto.Image = null;
            image.Dispose();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                if (dto == null)
                    dto = new PatientDetailDto();

                dto.Nom = txtNom.Text.Trim();
                dto.Prenom = txtPrenom.Text.Trim();
                dto.DateNaissance = dtpDateNaissance.Value.Date;
                dto.Adresse = txtAdresse.Text.Trim();
                dto.Telephone = txtTelephone.Text.Trim();
                dto.Cin = new Cin(txtCin.Text).Value;
                dto.Antecedents = txtAntecedents.Text.Trim();
                dto.PhotoPath = string.IsNullOrWhiteSpace(currentPhotoPath)
                    ? null
                    : currentPhotoPath.Trim();

                if (dto.Id == 0)
                    dto.Id = patientAppService.Creer(dto);
                else
                    patientAppService.MettreAJour(dto);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message, "Erreur de saisie", MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                ShowMessage(ex.Message, "Erreur métier", MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Une erreur inattendue s’est produite." + Environment.NewLine + ex.Message,
                    "Erreur",
                    MessageBoxIcon.Error);
            }
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool ValidateForm()
        {
            string nom = (txtNom.Text ?? string.Empty).Trim();
            string prenom = (txtPrenom.Text ?? string.Empty).Trim();
            string cinText = (txtCin.Text ?? string.Empty).Trim();
            string telephone = (txtTelephone.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(nom))
                return ShowValidation("Le nom du patient est obligatoire.", txtNom);

            if (string.IsNullOrWhiteSpace(prenom))
                return ShowValidation("Le prénom du patient est obligatoire.", txtPrenom);

            if (dtpDateNaissance.Value.Date > DateTime.Today)
                return ShowValidation("La date de naissance ne peut pas être dans le futur.", dtpDateNaissance);

            if (string.IsNullOrWhiteSpace(cinText))
                return ShowValidation("La CIN est obligatoire.", txtCin);

            if (string.IsNullOrWhiteSpace(telephone))
                return ShowValidation("Le numéro de téléphone est obligatoire.", txtTelephone);

            try
            {
                Cin cin = new Cin(cinText);

                if (cin == null || string.IsNullOrWhiteSpace(cin.Value))
                    return ShowValidation("La CIN est invalide.", txtCin);

                PatientIdentiteSnapshot identite = new PatientIdentiteSnapshot(nom, cin.Value);

                if (identite == null || string.IsNullOrWhiteSpace(identite.Nom))
                    return ShowValidation("L’identité du patient est invalide.", txtNom);
            }
            catch (ArgumentException ex)
            {
                string parameterName = ex.ParamName == null
                    ? string.Empty
                    : ex.ParamName.ToLowerInvariant();

                Control target = parameterName == "cin"
                    ? (Control)txtCin
                    : txtNom;

                return ShowValidation(ex.Message, target);
            }

            return true;
        }

        private bool ShowValidation(string message, Control target)
        {
            ShowMessage(message, "Validation", MessageBoxIcon.Information);

            if (target != null && target.CanFocus)
                target.Focus();

            return false;
        }

        private void ShowMessage(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, icon);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (responsiveScaler != null)
            {
                responsiveScaler.Dispose();
                responsiveScaler = null;
            }

            ReleaseCurrentImage();

            base.OnFormClosed(e);
        }
    }
}