using MedDeskPRO.Domain.Enums;
using MedDeskPRO.Models;
using MedDeskPRO.Services;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    // CORRECTIF (analyse masterclass, même famille de correctifs que MainForm) : la Form
    // héritait de BufferedForm (double buffering uniquement). ThemedForm offre tout ce qui lui
    // manquait pour ce rôle : barre de titre sombre DWM (DwmTheme.Apply), et surtout une
    // réaction automatique à tout changement de thème pendant que la boîte de dialogue est
    // ouverte. Ce dernier point est plus important ici que sur MainForm : l'ancienne version de
    // cette classe n'avait STRICTEMENT AUCUN abonnement à un événement de thème — le thème
    // n'était appliqué qu'une seule fois, dans le constructeur. Si l'utilisateur modifiait le
    // thème système pendant qu'une saisie était ouverte (bascule automatique jour/nuit de
    // Windows, par exemple), cette boîte de dialogue restait figée dans l'ancien thème jusqu'à
    // sa fermeture.
    public partial class ActeFactureEditForm : ThemedForm
    {
        private readonly IFactureActeAppService factureActeAppService;
        private readonly IPatientAppService patientAppService;
        private readonly IUtilisateurAppService utilisateurAppService;
        private readonly IFactureGlobaleAppService factureGlobaleAppService;
        private readonly IUserContext userContext;

        private ResponsiveFormScaler responsiveScaler;

        private int currentPatientId;
        private int? currentActeId;
        private bool isSaving;

        public int? ActeIdCreeOuModifie { get; private set; }

        public ActeFactureEditForm(
            IFactureActeAppService factureActeAppService,
            IPatientAppService patientAppService,
            IUtilisateurAppService utilisateurAppService,
            IFactureGlobaleAppService factureGlobaleAppService,
            IUserContext userContext)
        {
            this.factureActeAppService = factureActeAppService
                ?? throw new ArgumentNullException(nameof(factureActeAppService));

            this.patientAppService = patientAppService
                ?? throw new ArgumentNullException(nameof(patientAppService));

            this.utilisateurAppService = utilisateurAppService
                ?? throw new ArgumentNullException(nameof(utilisateurAppService));

            this.factureGlobaleAppService = factureGlobaleAppService
                ?? throw new ArgumentNullException(nameof(factureGlobaleAppService));

            this.userContext = userContext
                ?? throw new ArgumentNullException(nameof(userContext));

            InitializeComponent();

            InitialiserFormulaire();
            AppliquerStylesTheme();
            InitialiserResponsiveScaling();
        }

        public void ChargerPourCreation(int patientId)
        {
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId));

            currentActeId = null;
            currentPatientId = patientId;
            ActeIdCreeOuModifie = null;

            Text = "Nouvel acte";
            lblTitre.Text = "Création d’un acte";
            lblSousTitre.Text = "Saisie d’un acte patient avec praticien, date, type de soins et coût.";

            AppliquerHeaderVisuel();

            ChargerPatient(patientId);
            ChargerPraticiens();
            ChargerFactureGlobalePatient(patientId);
            InitialiserNouvelleSaisie();
        }

        public void ChargerPourModification(int acteId)
        {
            if (acteId <= 0)
                throw new ArgumentOutOfRangeException(nameof(acteId));

            FactureActeDetailDto dto = factureActeAppService.ObtenirParId(acteId);

            if (dto == null)
                throw new InvalidOperationException("Acte introuvable.");

            currentActeId = dto.Id;
            currentPatientId = dto.PatientId;
            ActeIdCreeOuModifie = dto.Id;

            Text = "Modifier acte";
            lblTitre.Text = "Modification d’un acte";
            lblSousTitre.Text = "Mettez à jour les informations de l’acte et contrôlez son rattachement métier.";

            AppliquerHeaderVisuel();

            ChargerPatient(dto.PatientId);
            ChargerPraticiens();
            ChargerFactureGlobalePatient(dto.PatientId);

            txtTypeSoins.Text = dto.TypedeSoins ?? string.Empty;
            dtpDateActe.Value = dto.DateActe == default(DateTime)
                ? DateTime.Today
                : dto.DateActe.Date;

            nudCout.Value = ClampDecimal(dto.Cout, nudCout.Minimum, nudCout.Maximum);

            if (dto.MedecinId.HasValue)
                cboPraticien.SelectedValue = dto.MedecinId.Value;
            else if (cboPraticien.Items.Count > 0)
                cboPraticien.SelectedIndex = 0;

            // CORRECTIF (cohérence visuelle) : un coût verrouillé (paiement déjà enregistré)
            // utilisait un troisième couple de couleurs ad hoc (SurfaceAlt / TextSecondary),
            // distinct à la fois du traitement des champs en lecture seule de ce même formulaire
            // (txtPatientNom/txtPatientCin, voir StyliserChampLectureSeule) et des tokens que la
            // palette définit précisément pour cet usage : EditReadOnlyBackground /
            // EditReadOnlyText. Les trois champs "non modifiables" du formulaire ont maintenant
            // un seul et même traitement visuel, cohérent avec le reste de l'application.
            bool coutVerrouille = dto.TotalPaye > 0m;

            nudCout.Enabled = !coutVerrouille;
            nudCout.ReadOnly = coutVerrouille;
            nudCout.BackColor = coutVerrouille
                ? UiThemeColors.EditReadOnlyBackground
                : UiThemeColors.InputBackground;

            nudCout.ForeColor = coutVerrouille
                ? UiThemeColors.EditReadOnlyText
                : UiThemeColors.TextPrimary;
        }

        private void InitialiserFormulaire()
        {
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            ShowInTaskbar = true;

            AccessibleRole = AccessibleRole.Dialog;
            AccessibleName = "Édition d’un acte de facturation";

            MinimumSize = new Size(840, 500);

            dtpDateActe.Value = DateTime.Today;

            nudCout.DecimalPlaces = 2;
            nudCout.Minimum = 0;
            nudCout.Maximum = 100000000;
            nudCout.ThousandsSeparator = true;
            nudCout.TextAlign = HorizontalAlignment.Right;

            txtPatientNom.ReadOnly = true;
            txtPatientCin.ReadOnly = true;

            cboPraticien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFactureGlobale.DropDownStyle = ComboBoxStyle.DropDownList;

            AcceptButton = btnEnregistrer;
            CancelButton = btnAnnuler;

            btnEnregistrer.AccessibleName = "Enregistrer l’acte";
            btnEnregistrerPaiement.AccessibleName = "Enregistrer l’acte puis saisir un paiement";
            btnAnnuler.AccessibleName = "Annuler et fermer";
        }

        private void InitialiserResponsiveScaling()
        {
            responsiveScaler = this.EnableResponsiveScaling(scaler =>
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

            responsiveScaler.RegisterHeadline(lblTitre);
            responsiveScaler.Exclude(flpActions);
        }

        #region Theme

        // CORRECTIF : remplace l'ancien InitialiserTheme(), qui appelait manuellement
        // ThemeManager.Instance.ApplyToForm(this) + ApplyToControlTree(this) — strictement
        // équivalent à ThemeManager.Instance.ApplyToFormTree(this), que ThemedForm.ApplyTheme()
        // appelle déjà tout seul, avant d'invoquer OnThemeApplied(). Ce point d'extension,
        // documenté par ThemedForm pour les styles propres à l'écran, est déclenché au
        // chargement, à chaque changement de thème ET à chaque changement de DPI — alors que
        // l'ancien code ne s'exécutait qu'une seule fois, dans le constructeur.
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
                AppliquerStylesDesSurfaces();
                AppliquerStylesDesTextes();
                AppliquerStylesDesChamps();
                AppliquerStylesDesActions();
                AppliquerHeaderVisuel();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        #endregion

        private void AppliquerStylesDesSurfaces()
        {
            UiSurfaceStyles.ApplyHeaderPanel(pnlHeader);
            UiSurfaceStyles.ApplyFooterPanel(pnlFooter);

            AppliquerSurfaceNeutre(this);
            AppliquerSurfaceNeutre(tlpRoot);
            AppliquerSurfaceNeutre(pnlHeader);
            AppliquerSurfaceNeutre(tlpHeader);
            AppliquerSurfaceNeutre(pnlBody);
            AppliquerSurfaceNeutre(tlpBody);
            AppliquerSurfaceNeutre(pnlContent);
            AppliquerSurfaceNeutre(tlpContent);
            AppliquerSurfaceNeutre(pnlFooter);
            AppliquerSurfaceNeutre(tlpFooter);
            AppliquerSurfaceNeutre(flpActions);

            StyliserSection(pnlSection1);
            StyliserSection(pnlSection2);

            StyliserTableLayout(tlpSection1);
            StyliserTableLayout(tlpSection2);
        }

        private static void AppliquerSurfaceNeutre(Control control)
        {
            if (control == null)
                return;

            control.BackColor = UiThemeColors.AppBackground;
            control.ForeColor = UiThemeColors.TextPrimary;
        }

        private static void StyliserSection(Panel panel)
        {
            if (panel == null)
                return;

            panel.BackColor = UiThemeColors.Surface;
            panel.ForeColor = UiThemeColors.TextPrimary;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Padding = new Padding(
                UiMetrics.Card.PaddingHorizontal,
                UiMetrics.Card.PaddingVertical,
                UiMetrics.Card.PaddingHorizontal,
                UiMetrics.Card.PaddingVertical);
        }

        private static void StyliserTableLayout(TableLayoutPanel table)
        {
            if (table == null)
                return;

            table.BackColor = UiThemeColors.Surface;
            table.ForeColor = UiThemeColors.TextPrimary;
            table.Margin = Padding.Empty;
            table.Padding = Padding.Empty;
        }

        private void AppliquerStylesDesTextes()
        {
            UiSurfaceStyles.ApplyTitleLabel(lblTitre);
            UiSurfaceStyles.ApplyCaptionLabel(lblSousTitre);

            AppliquerLabelChamp(lblPatient);
            AppliquerLabelChamp(lblCin);
            AppliquerLabelChamp(lblPraticien);
            AppliquerLabelChamp(lblDateActe);
            AppliquerLabelChamp(lblTypeSoins);
            AppliquerLabelChamp(lblCout);
            AppliquerLabelChamp(lblFactureGlobale);

            lblTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblSousTitre.TextAlign = ContentAlignment.MiddleLeft;

            lblRemarque.BackColor = Color.Transparent;
            lblRemarque.ForeColor = UiThemeColors.TextSecondary;
            lblRemarque.Font = UiFonts.Caption;
            lblRemarque.TextAlign = ContentAlignment.MiddleLeft;
        }

        private static void AppliquerLabelChamp(Label label)
        {
            if (label == null)
                return;

            label.BackColor = Color.Transparent;
            label.ForeColor = UiThemeColors.TextPrimary;
            label.Font = UiFonts.BodyBold;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void AppliquerStylesDesChamps()
        {
            StyliserChampLectureSeule(txtPatientNom);
            StyliserChampLectureSeule(txtPatientCin);

            StyliserChampEditable(txtTypeSoins);

            StyliserCombo(cboPraticien);
            StyliserCombo(cboFactureGlobale);

            StyliserDatePicker(dtpDateActe);
            StyliserNumeric(nudCout);
        }

        private void AppliquerStylesDesActions()
        {
            UiButtonStyles.ApplySuccess(btnEnregistrer);
            UiButtonStyles.ApplyPrimary(btnEnregistrerPaiement);
            UiButtonStyles.ApplyDanger(btnAnnuler);
        }

        // CORRECTIF (bug confirmé, cohérence visuelle) : ThemeManager.Instance.ApplyToTextBoxBase
        // applique déjà, en fonction de textBox.ReadOnly, les tokens EditReadOnlyBackground /
        // EditReadOnlyText — que la palette définit précisément pour un champ en lecture seule.
        // Comme txtPatientNom/txtPatientCin ont déjà ReadOnly = true au moment de cet appel
        // (posé par InitialiserFormulaire, exécuté avant AppliquerStylesTheme), ApplyToTextBoxBase
        // calcule donc déjà la bonne paire de couleurs. L'ancien code l'écrasait aussitôt par
        // InputDisabledBack / TextPrimary — les tokens prévus pour un champ DÉSACTIVÉ
        // (Enabled = false), pas pour un champ en lecture seule — un mélange qui ne correspond à
        // aucune des deux paires officielles de la palette. Ces deux lignes sont supprimées : le
        // résultat de ApplyToTextBoxBase est conservé tel quel.
        private static void StyliserChampLectureSeule(TextBox textBox)
        {
            if (textBox == null)
                return;

            ThemeManager.Instance.ApplyToTextBoxBase(textBox);

            textBox.ReadOnly = true;
            textBox.TabStop = false;
        }

        private static void StyliserChampEditable(TextBox textBox)
        {
            if (textBox == null)
                return;

            ThemeManager.Instance.ApplyToTextBoxBase(textBox);

            textBox.BackColor = UiThemeColors.InputBackground;
            textBox.ForeColor = UiThemeColors.TextPrimary;
        }

        private static void StyliserCombo(ComboBox comboBox)
        {
            if (comboBox == null)
                return;

            comboBox.Font = UiFonts.Input;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.IntegralHeight = false;
            comboBox.DropDownHeight = UiDpi.Scale(comboBox, 220);
            comboBox.DropDownWidth = Math.Max(comboBox.Width, UiDpi.Scale(comboBox, 260));

            AppliquerEtatCombo(comboBox);
        }

        private static void AppliquerEtatCombo(ComboBox comboBox)
        {
            if (comboBox == null)
                return;

            comboBox.BackColor = comboBox.Enabled
                ? UiThemeColors.InputBackground
                : UiThemeColors.InputDisabledBack;

            comboBox.ForeColor = comboBox.Enabled
                ? UiThemeColors.TextPrimary
                : UiThemeColors.InputDisabledText;
        }

        private static void StyliserDatePicker(DateTimePicker dateTimePicker)
        {
            if (dateTimePicker == null)
                return;

            ThemeManager.Instance.ApplyToDateTimePicker(dateTimePicker);
            dateTimePicker.Format = DateTimePickerFormat.Short;
        }

        private static void StyliserNumeric(NumericUpDown numericUpDown)
        {
            if (numericUpDown == null)
                return;

            numericUpDown.Font = UiFonts.Input;
            numericUpDown.BackColor = UiThemeColors.InputBackground;
            numericUpDown.ForeColor = UiThemeColors.TextPrimary;
            numericUpDown.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown.ThousandsSeparator = true;
            numericUpDown.TextAlign = HorizontalAlignment.Right;
        }

        private void AppliquerHeaderVisuel()
        {
            UiSurfaceStyles.ApplyTitleLabel(lblTitre);
            UiSurfaceStyles.ApplyCaptionLabel(lblSousTitre);

            lblTitre.ForeColor = UiThemeColors.TextPrimary;
            lblSousTitre.ForeColor = UiThemeColors.TextSecondary;
        }

        private void InitialiserNouvelleSaisie()
        {
            txtTypeSoins.Clear();
            dtpDateActe.Value = DateTime.Today;

            nudCout.Value = 0m;
            nudCout.Enabled = true;
            nudCout.ReadOnly = false;
            nudCout.BackColor = UiThemeColors.InputBackground;
            nudCout.ForeColor = UiThemeColors.TextPrimary;

            if (cboPraticien.Items.Count > 0)
                cboPraticien.SelectedIndex = 0;
        }

        private void ChargerPatient(int patientId)
        {
            PatientDetailDto patient = patientAppService.ObtenirParId(patientId);

            if (patient == null)
                throw new InvalidOperationException("Patient introuvable.");

            currentPatientId = patient.Id;
            txtPatientNom.Text = patient.NomComplet;
            txtPatientCin.Text = patient.Cin ?? string.Empty;
        }

        private void ChargerPraticiens()
        {
            List<UtilisateurListItemDto> medecins = utilisateurAppService
                .RechercherTous()
                .Where(x => x.RoleMedical == RoleMedical.Medecin)
                .OrderBy(x => x.Username)
                .ToList();

            if (medecins.Count == 0)
            {
                throw new InvalidOperationException(
                    "Aucun médecin n’est configuré dans le système. Impossible de créer ou modifier un acte sans médecin.");
            }

            List<ComboItemInt> source = medecins
                .Select(x => new ComboItemInt
                {
                    Value = x.Id,
                    Text = x.Username
                })
                .ToList();

            cboPraticien.DisplayMember = "Text";
            cboPraticien.ValueMember = "Value";
            cboPraticien.DataSource = source;

            PreselectionnerPraticienCourant(medecins);
        }

        private void PreselectionnerPraticienCourant(IList<UtilisateurListItemDto> medecins)
        {
            if (medecins == null || medecins.Count == 0)
                throw new InvalidOperationException("Aucun médecin n’est disponible.");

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

        private void ChargerFactureGlobalePatient(int patientId)
        {
            cboFactureGlobale.DisplayMember = "Text";
            cboFactureGlobale.ValueMember = "Value";

            FactureGlobaleDetailDto facture =
                factureGlobaleAppService.ObtenirParPatient(patientId);

            string patientNom = (txtPatientNom.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(patientNom))
                patientNom = "Patient " + patientId;

            List<ComboItemInt> source = new List<ComboItemInt>();

            if (facture != null)
            {
                source.Add(new ComboItemInt
                {
                    Value = facture.Id,
                    Text = string.Format(
                        "Patient {0} | Facture {1} - {2} | Payé {3:N2}/{4:N2} - {5}",
                        patientNom,
                        facture.Id,
                        facture.Libelle,
                        facture.TotalPayer,
                        facture.TotalCout,
                        facture.StatutTexte)
                });
            }
            else
            {
                source.Add(new ComboItemInt
                {
                    Value = null,
                    Text = "Patient " + patientNom + " | Aucune facture globale active"
                });
            }

            cboFactureGlobale.DataSource = source;
            cboFactureGlobale.Enabled = false;

            AppliquerEtatCombo(cboFactureGlobale);
        }

        private FactureActeDetailDto BuildDto()
        {
            string patientNom = txtPatientNom.Text.Trim();
            string patientCin = txtPatientCin.Text.Trim();

            if (!(cboPraticien.SelectedValue is int))
                throw new InvalidOperationException("Le médecin est obligatoire.");

            int medecinId = (int)cboPraticien.SelectedValue;

            ComboItemInt selectedPraticien = cboPraticien.SelectedItem as ComboItemInt;
            string medecinNom = selectedPraticien != null
                ? selectedPraticien.Text
                : string.Empty;

            int? factureGlobaleId = null;

            ComboItemInt selectedFacture = cboFactureGlobale.SelectedItem as ComboItemInt;

            if (selectedFacture != null && selectedFacture.Value.HasValue)
                factureGlobaleId = selectedFacture.Value.Value;

            return new FactureActeDetailDto
            {
                Id = currentActeId.GetValueOrDefault(),
                PatientId = currentPatientId,
                MedecinId = medecinId,
                DateActe = dtpDateActe.Value.Date,
                TypedeSoins = txtTypeSoins.Text.Trim(),
                Cout = nudCout.Value,
                PatientNom = patientNom,
                PatientCin = patientCin,
                MedecinNom = medecinNom,
                FactureGlobaleId = factureGlobaleId
            };
        }

        private void ValiderSaisie()
        {
            if (currentPatientId <= 0)
                throw new InvalidOperationException("Le patient est obligatoire.");

            if (!(cboPraticien.SelectedValue is int))
                throw new InvalidOperationException("Le médecin est obligatoire.");

            if (string.IsNullOrWhiteSpace(txtTypeSoins.Text))
                throw new InvalidOperationException("Le type de soins est obligatoire.");

            if (nudCout.Value <= 0m)
                throw new InvalidOperationException("Le coût de l’acte doit être supérieur à zéro.");
        }

        private int EnregistrerInterne()
        {
            ValiderSaisie();

            FactureActeDetailDto dto = BuildDto();

            if (currentActeId.HasValue && currentActeId.Value > 0)
            {
                factureActeAppService.MettreAJour(dto);

                ActeIdCreeOuModifie = currentActeId.Value;
                return currentActeId.Value;
            }

            int newId = factureActeAppService.Creer(dto);

            currentActeId = newId;
            ActeIdCreeOuModifie = newId;

            return newId;
        }

        private void OuvrirPaiement(int acteId)
        {
            using (PaiementEditForm frm = Program.ServiceProvider
                .GetRequiredService<PaiementEditForm>())
            {
                frm.ChargerActe(acteId);
                frm.ShowDialog(this);
            }
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            if (isSaving)
                return;

            try
            {
                isSaving = true;
                ActiverEtatSauvegarde(false);

                bool isModification = currentActeId.HasValue && currentActeId.Value > 0;

                EnregistrerInterne();

                MessageBox.Show(
                    this,
                    isModification
                        ? "Acte modifié avec succès."
                        : "Acte créé avec succès.",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Erreur lors de l’enregistrement de l’acte :" + Environment.NewLine + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isSaving = false;
                ActiverEtatSauvegarde(true);
            }
        }

        private void BtnEnregistrerPaiement_Click(object sender, EventArgs e)
        {
            if (isSaving)
                return;

            try
            {
                isSaving = true;
                ActiverEtatSauvegarde(false);

                int acteId = EnregistrerInterne();

                DialogResult reponse = MessageBox.Show(
                    this,
                    "Acte enregistré avec succès. Voulez-vous enregistrer un paiement maintenant ?",
                    "Paiement",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (reponse == DialogResult.Yes)
                    OuvrirPaiement(acteId);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Erreur lors de l’enregistrement de l’acte :" + Environment.NewLine + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isSaving = false;
                ActiverEtatSauvegarde(true);
            }
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            if (isSaving)
                return;

            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ActiverEtatSauvegarde(bool enabled)
        {
            btnEnregistrer.Enabled = enabled;
            btnEnregistrerPaiement.Enabled = enabled;
            btnAnnuler.Enabled = enabled;

            UseWaitCursor = !enabled;
            Cursor = enabled ? Cursors.Default : Cursors.WaitCursor;
        }

        private static decimal ClampDecimal(decimal value, decimal min, decimal max)
        {
            if (value < min)
                return min;

            if (value > max)
                return max;

            return value;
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

        private sealed class ComboItemInt
        {
            public int? Value { get; set; }

            public string Text { get; set; }

            public override string ToString()
            {
                return Text ?? string.Empty;
            }
        }
    }
}
