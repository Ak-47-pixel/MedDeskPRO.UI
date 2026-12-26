using MedDeskPRO.Domain.Enums;
using MedDeskPRO.Models;
using MedDeskPRO.Services;
using MedDeskPRO.Services.Applica;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class OrdonnanceEditForm : Form
    {
        private static readonly Color EditZoneBackColor = UiThemeColors.Primary;
        private static readonly Color EditZoneForeColor = UiThemeColors.TextOnPrimary;

        private readonly IOrdonnanceAppService appService;
        private readonly IModeleOrdonnanceAppService modeleAppService;
        private readonly IPatientAppService patientAppService;
        private readonly IAuditContext auditContext;
        private readonly IOrdonnancePrintWorkflow printWorkflow;
        private readonly IServiceProvider serviceProvider;

        private OrdonnanceDetailDto dto;
        private bool isLoading;
        private string currentMedecinNom;
        private string currentTexteEntete;
        private string currentTextePied;
        private ResponsiveFormScaler responsiveScaler;

        public OrdonnanceEditForm(
            IOrdonnanceAppService appService,
            IModeleOrdonnanceAppService modeleAppService,
            IPatientAppService patientAppService,
            IAuditContext auditContext,
            IOrdonnancePrintWorkflow printWorkflow,
            IServiceProvider serviceProvider)
        {
            this.appService = appService ?? throw new ArgumentNullException(nameof(appService));
            this.modeleAppService = modeleAppService ?? throw new ArgumentNullException(nameof(modeleAppService));
            this.patientAppService = patientAppService ?? throw new ArgumentNullException(nameof(patientAppService));
            this.auditContext = auditContext ?? throw new ArgumentNullException(nameof(auditContext));
            this.printWorkflow = printWorkflow ?? throw new ArgumentNullException(nameof(printWorkflow));
            this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

            InitializeComponent();
            ApplyTheme();

            dtpDate.Enabled = false;
            dtpDate.TabStop = false;
            txtPatient.ReadOnly = true;
            txtCin.ReadOnly = true;
            txtModeleId.ReadOnly = true;
            txtTexteEntete.ReadOnly = true;
            txtTextePied.ReadOnly = true;
            txtMedecin.ReadOnly = true;
            txtContenu.MaxLength = 4000;
            txtContenu.ScrollBars = ScrollBars.Vertical;
            txtTexteEntete.ScrollBars = ScrollBars.Vertical;
            txtTextePied.ScrollBars = ScrollBars.Vertical;
            AcceptButton = btnSauvegarder;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (responsiveScaler == null)
            {
                responsiveScaler = this.EnableResponsiveScaling(scaler =>
                {
                    scaler.MinFontSize = 8.5f;
                    scaler.MinScaleFactor = 0.95f;
                    scaler.MaxScaleFactor = 1.20f;
                    scaler.ResizeFonts = true;
                    scaler.ResizeLooseControls = false;
                    scaler.ResizeDataGridViewRows = true;
                    scaler.RespectFixedDialogForms = true;
                });
            }
        }

        public void ChargerPourCreation()
        {
            var currentMedecinId = GetCurrentMedecinId();
            currentMedecinNom = GetCurrentMedecinNom();

            currentTexteEntete = null;
            currentTextePied = null;

            dto = new OrdonnanceDetailDto
            {
                Id = 0,
                PatientId = 0,
                PatientNom = null,
                PatientCin = null,
                MedecinId = currentMedecinId,
                ModeleId = 0,
                Type = TypeOrdonnance.Autre,
                Statut = StatutOrdonnance.Brouillon,
                DateCreation = DateTime.Now,
                ContenuTexteLibre = null
            };

            InitUI();
            Text = "Nouvelle ordonnance";
        }

        public void ChargerPourEdition(int id)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));

            dto = appService.ObtenirParId(id) ?? throw new InvalidOperationException("Ordonnance introuvable.");

            if (dto.MedecinId <= 0)
            {
                var currentMedecinId = GetCurrentMedecinId();
                if (currentMedecinId > 0)
                {
                    dto.MedecinId = currentMedecinId;
                }
            }

            currentMedecinNom = GetCurrentMedecinNom();
            if (string.IsNullOrWhiteSpace(currentMedecinNom))
            {
                currentMedecinNom = dto.MedecinId > 0
                    ? string.Format("Médecin #{0}", dto.MedecinId)
                    : "Médecin courant non défini";
            }

            ChargerInfosModeleCourant();
            dto.Type = TypeOrdonnance.Autre;

            InitUI();
            Text = string.Format("Modification ordonnance #{0}", dto.Id);
            VerrouillerSiNonModifiable();
        }

        private void ChargerInfosModeleCourant()
        {
            currentTexteEntete = null;
            currentTextePied = null;

            if (dto == null || dto.ModeleId <= 0)
            {
                return;
            }

            var modele = modeleAppService.ObtenirParId(dto.ModeleId);
            if (modele == null)
            {
                return;
            }

            currentTexteEntete = modele.TexteEntete;
            currentTextePied = modele.TextePied;
        }

        private void InitUI()
        {
            if (dto == null)
            {
                dto = new OrdonnanceDetailDto();
            }

            isLoading = true;
            try
            {
                InjecterMedecinCourantSiNecessaire();

                txtPatient.Text = string.IsNullOrWhiteSpace(dto.PatientNom) ? string.Empty : dto.PatientNom;
                txtCin.Text = dto.PatientCin ?? string.Empty;

                txtMedecin.Text = dto.MedecinId > 0
                    ? (string.IsNullOrWhiteSpace(currentMedecinNom)
                        ? string.Format("Médecin #{0}", dto.MedecinId)
                        : currentMedecinNom)
                    : "Médecin courant non défini";

                if (dto.DateCreation != default(DateTime))
                {
                    var localDate = dto.DateCreation.Kind == DateTimeKind.Utc
                        ? dto.DateCreation.ToLocalTime()
                        : dto.DateCreation;

                    var dateValue = localDate.Date;
                    if (dateValue < dtpDate.MinDate) dateValue = dtpDate.MinDate;
                    if (dateValue > dtpDate.MaxDate) dateValue = dtpDate.MaxDate;

                    dtpDate.Value = dateValue;
                }
                else
                {
                    dtpDate.Value = DateTime.Today;
                }

                txtModeleId.Text = dto.ModeleId > 0 ? dto.ModeleId.ToString() : string.Empty;
                txtContenu.Text = dto.ContenuTexteLibre ?? string.Empty;
                txtTexteEntete.Text = currentTexteEntete ?? string.Empty;
                txtTextePied.Text = currentTextePied ?? string.Empty;
                lblStatut.Text = dto.Statut.ToString();
            }
            finally
            {
                isLoading = false;
            }

            MettreAJourActions();
        }

        private void InjecterMedecinCourantSiNecessaire()
        {
            var currentMedecinId = GetCurrentMedecinId();
            if (currentMedecinId <= 0)
            {
                return;
            }

            if (dto.MedecinId <= 0)
            {
                dto.MedecinId = currentMedecinId;
            }

            if (string.IsNullOrWhiteSpace(currentMedecinNom))
            {
                currentMedecinNom = GetCurrentMedecinNom();
            }
        }

        private bool EstNonModifiable()
        {
            return dto != null &&
                   (dto.Statut == StatutOrdonnance.Imprimee || dto.Statut == StatutOrdonnance.Annulee);
        }

        private void VerrouillerSiNonModifiable()
        {
            if (!EstNonModifiable())
            {
                return;
            }

            btnChoisirPatient.Enabled = false;
            btnChoisirModele.Enabled = false;
            txtCin.ReadOnly = true;
            txtContenu.ReadOnly = true;
            txtModeleId.ReadOnly = true;
            btnSauvegarder.Enabled = false;
            btnFinaliser.Enabled = false;
        }

        private void MettreAJourActions()
        {
            if (dto == null)
            {
                btnSauvegarder.Enabled = false;
                btnFinaliser.Enabled = false;
                btnAnnulerDoc.Enabled = false;
                btnImprimer.Enabled = false;
                return;
            }

            bool estBrouillon = dto.Statut == StatutOrdonnance.Brouillon;
            bool estFinalisee = dto.Statut == StatutOrdonnance.Finalisee;
            bool estImprimee = dto.Statut == StatutOrdonnance.Imprimee;
            bool estAnnulee = dto.Statut == StatutOrdonnance.Annulee;
            bool nonModifiable = estImprimee || estAnnulee;

            bool contenuValide = !string.IsNullOrWhiteSpace(txtContenu.Text);
            bool patientValide = dto.PatientId > 0 && !string.IsNullOrWhiteSpace(txtPatient.Text);

            int modeleId;
            bool modeleValide = int.TryParse(txtModeleId.Text, out modeleId) && modeleId > 0;
            bool medecinValide = dto.MedecinId > 0;

            btnSauvegarder.Enabled = !nonModifiable;
            btnFinaliser.Enabled = estBrouillon && patientValide && modeleValide && contenuValide && medecinValide;
            btnAnnulerDoc.Enabled = dto.Id > 0 && !estImprimee && !estAnnulee;
            btnImprimer.Enabled = dto.Id > 0 && estFinalisee;

            lblStatut.Text = dto.Statut.ToString();
        }

        private bool ValiderSaisie()
        {
            if (dto == null)
            {
                MessageBox.Show(this, "Aucune ordonnance n'est en cours d'édition.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dto.PatientId <= 0)
            {
                MessageBox.Show(this, "Veuillez sélectionner un patient.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dto.MedecinId <= 0)
            {
                MessageBox.Show(this, "Aucun médecin courant valide n'est défini.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int modeleId;
            if (!int.TryParse(txtModeleId.Text, out modeleId) || modeleId <= 0)
            {
                MessageBox.Show(this, "Veuillez sélectionner un modèle d'ordonnance.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContenu.Text))
            {
                MessageBox.Show(this, "Le contenu de l'ordonnance est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContenu.Focus();
                return false;
            }

            if (txtContenu.Text.Length > 4000)
            {
                MessageBox.Show(this, "Le contenu de l'ordonnance est trop long (max 4000 caractères).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContenu.Focus();
                return false;
            }

            return true;
        }

        private void SynchroniserDtoDepuisUI()
        {
            if (dto == null)
            {
                dto = new OrdonnanceDetailDto();
            }

            InjecterMedecinCourantSiNecessaire();

            dto.PatientNom = string.IsNullOrWhiteSpace(txtPatient.Text) ? null : txtPatient.Text.Trim();
            dto.PatientCin = string.IsNullOrWhiteSpace(txtCin.Text) ? null : txtCin.Text.Trim();
            dto.ContenuTexteLibre = string.IsNullOrWhiteSpace(txtContenu.Text) ? null : txtContenu.Text.Trim();
            dto.Type = TypeOrdonnance.Autre;

            int modeleId;
            dto.ModeleId = int.TryParse(txtModeleId.Text, out modeleId) && modeleId > 0 ? modeleId : 0;

            if (dto.DateCreation == default(DateTime))
            {
                dto.DateCreation = dtpDate.Value.Date;
            }
        }

        private bool SauvegarderSilencieusement()
        {
            if (!ValiderSaisie())
            {
                return false;
            }

            SynchroniserDtoDepuisUI();

            if (dto.Id > 0)
            {
                appService.MettreAJour(dto);
                dto = appService.ObtenirParId(dto.Id) ?? dto;
            }
            else
            {
                var newId = appService.Creer(dto);
                if (newId <= 0)
                {
                    throw new InvalidOperationException("La création de l'ordonnance a échoué.");
                }

                dto = appService.ObtenirParId(newId)
                    ?? throw new InvalidOperationException("L'ordonnance a été créée mais n'a pas pu être rechargée.");
            }

            ChargerInfosModeleCourant();
            InitUI();
            VerrouillerSiNonModifiable();

            return true;
        }

        private void BtnChoisirPatientClick(object sender, EventArgs e)
        {
            try
            {
                using (var frm = serviceProvider.GetRequiredService<PatientPickerForm>())
                {
                    if (frm.ShowDialog(this) != DialogResult.OK || frm.PatientSelectionne == null)
                    {
                        return;
                    }

                    dto.PatientId = frm.PatientSelectionne.Id;
                    dto.PatientNom = frm.PatientSelectionne.NomComplet;
                    dto.PatientCin = frm.PatientSelectionne.Cin;

                    txtPatient.Text = dto.PatientNom ?? string.Empty;
                    txtCin.Text = dto.PatientCin ?? string.Empty;

                    MettreAJourActions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnChoisirModeleClick(object sender, EventArgs e)
        {
            try
            {
                using (var frm = serviceProvider.GetRequiredService<ModeleOrdonnancePickerForm>())
                {
                    if (frm.ShowDialog(this) != DialogResult.OK || frm.Selection == null)
                    {
                        return;
                    }

                    dto.ModeleId = frm.Selection.Id;
                    txtModeleId.Text = dto.ModeleId.ToString();

                    currentTexteEntete = frm.Selection.TexteEntete;
                    currentTextePied = frm.Selection.TextePied;

                    txtTexteEntete.Text = currentTexteEntete ?? string.Empty;
                    txtTextePied.Text = currentTextePied ?? string.Empty;

                    MettreAJourActions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtContenuTextChanged(object sender, EventArgs e)
        {
            if (isLoading)
            {
                return;
            }

            MettreAJourActions();
        }

        private void BtnSauvegarderClick(object sender, EventArgs e)
        {
            try
            {
                if (!SauvegarderSilencieusement())
                {
                    return;
                }

                MessageBox.Show(this, "Ordonnance enregistrée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur métier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFinaliserClick(object sender, EventArgs e)
        {
            try
            {
                if (!SauvegarderSilencieusement())
                {
                    return;
                }

                if (dto == null || dto.Id <= 0)
                {
                    throw new InvalidOperationException("Impossible de finaliser une ordonnance non enregistrée.");
                }

                appService.Finaliser(dto.Id);
                dto = appService.ObtenirParId(dto.Id) ?? dto;

                ChargerInfosModeleCourant();
                InitUI();
                VerrouillerSiNonModifiable();

                MessageBox.Show(this, "Ordonnance finalisée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur métier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAnnulerDocClick(object sender, EventArgs e)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                {
                    MessageBox.Show(this, "Aucune ordonnance enregistrée à annuler.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show(this, "Annuler définitivement cette ordonnance ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }

                appService.Annuler(dto.Id);
                dto = appService.ObtenirParId(dto.Id) ?? dto;

                ChargerInfosModeleCourant();
                InitUI();
                VerrouillerSiNonModifiable();

                MessageBox.Show(this, "Ordonnance annulée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnImprimerClick(object sender, EventArgs e)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                {
                    MessageBox.Show(this, "Veuillez d'abord enregistrer l'ordonnance.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (dto.Statut != StatutOrdonnance.Finalisee)
                {
                    MessageBox.Show(this, "Seule une ordonnance finalisée peut être imprimée.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                printWorkflow.AfficherApercuEtConfirmer(this, dto.Id);

                dto = appService.ObtenirParId(dto.Id) ?? dto;
                ChargerInfosModeleCourant();
                InitUI();
                VerrouillerSiNonModifiable();

                MessageBox.Show(this, "Ordonnance marquée comme imprimée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyTheme()
        {
            ThemeManager.Instance.ApplyToForm(this);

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
            ApplyEditZone(pnlSection3);
            ApplyEditZone(tlpSection3);
            ApplyEditZone(pnlFooter);
            ApplyEditZone(tlpFooter);
            ApplyEditZone(flptActions);

            ApplyEditZoneLabel(lblTitre);
            ApplyEditZoneLabel(lblSousTitre);
            ApplyEditZoneLabel(lblPatient);
            ApplyEditZoneLabel(lblCin);
            ApplyEditZoneLabel(lblMedecin);
            ApplyEditZoneLabel(lblDate);
            ApplyEditZoneLabel(lblModele);
            ApplyEditZoneLabel(lblStatutTitre);
            ApplyEditZoneLabel(lblStatut);
            ApplyEditZoneLabel(lblContenu);
            ApplyEditZoneLabel(lblTexteEntete);
            ApplyEditZoneLabel(lblTextePied);

            ThemeManager.Instance.ApplyToTextBoxBase(txtPatient);
            ThemeManager.Instance.ApplyToTextBoxBase(txtCin);
            ThemeManager.Instance.ApplyToTextBoxBase(txtMedecin);
            ThemeManager.Instance.ApplyToTextBoxBase(txtModeleId);
            ThemeManager.Instance.ApplyToTextBoxBase(txtContenu);
            ThemeManager.Instance.ApplyToTextBoxBase(txtTexteEntete);
            ThemeManager.Instance.ApplyToTextBoxBase(txtTextePied);

            ThemeManager.Instance.ApplyToDateTimePicker(dtpDate);

            UiButtonStyles.ApplyPrimary(btnSauvegarder);
            UiButtonStyles.ApplySuccess(btnFinaliser);
            UiButtonStyles.ApplyInfo(btnImprimer);
            UiButtonStyles.ApplyDanger(btnAnnulerDoc);

            UiButtonStyles.ApplySecondary(btnChoisirPatient);
            UiButtonStyles.ApplySecondary(btnChoisirModele);
        }

        private static void ApplyEditZone(Control control)
        {
            if (control == null)
            {
                return;
            }

            control.BackColor = EditZoneBackColor;
            control.ForeColor = EditZoneForeColor;
        }

        private static void ApplyEditZoneLabel(Label label)
        {
            UiSurfaceStyles.ApplyEditZoneLabel(label);
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private int GetCurrentMedecinId()
        {
            try
            {
                return auditContext.GetRequiredUserId();
            }
            catch
            {
                return 0;
            }
        }

        private string GetCurrentMedecinNom()
        {
            try
            {
                var username = auditContext.GetRequiredUsername();
                return string.IsNullOrWhiteSpace(username)
                    ? "Médecin courant non défini"
                    : username.Trim();
            }
            catch
            {
                return "Médecin courant non défini";
            }
        }
    }
}