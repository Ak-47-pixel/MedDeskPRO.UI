using System;
using System.Windows.Forms;
using MedDeskPRO.Domain.Enums;
using MedDeskPRO.Models;
using MedDeskPRO.Services;
using MedDeskPRO.Services.Applica.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MedDeskPRO.UI
{
    public partial class RendezVousEditForm : Form
    {
        private readonly IRendezVousAppService rdvAppService;
        private readonly IPatientAppService patientAppService;
        private readonly IUserContext userContext;

        private RendezVousDetailDto dto;

        public RendezVousEditForm(
            IRendezVousAppService rdvAppService,
            IPatientAppService patientAppService,
            IUserContext userContext)
        {
            this.rdvAppService = rdvAppService ?? throw new ArgumentNullException(nameof(rdvAppService));
            this.patientAppService = patientAppService ?? throw new ArgumentNullException(nameof(patientAppService));
            this.userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));

            InitializeComponent();
        }

        private void RendezVousEditFormLoad(object sender, EventArgs e)
        {
            // Rien de spécial à charger pour l'utilisateur ici.
            // Le praticien sera pris depuis userContext.CurrentMedecinId lors de la création.
        }

        /// <summary>
        /// Charge un rendez-vous existant ou prépare un nouveau.
        /// </summary>
        public void ChargerRendezVous(int? id)
        {
            if (id == null)
            {
                // Nouveau rendez-vous : utiliser le médecin courant si dispo,
                // sinon fallback sur l'utilisateur connecté.
                var praticienId = userContext.CurrentMedecinId ?? userContext.CurrentUserId ?? 0;

                dto = new RendezVousDetailDto
                {
                    DateRendezVous = DateTime.Today,
                    HeureRendezVous = new TimeSpan(9, 0, 0),
                    Statut = StatutRendezVous.Prevu,
                    UtilisateurId = praticienId
                };

                lblTitre.Text = "Nouveau rendez-vous";
            }
            else
            {
                dto = rdvAppService.ObtenirParId(id.Value);
                if (dto == null)
                    throw new InvalidOperationException("Rendez-vous introuvable.");

                lblTitre.Text = "Modifier le rendez-vous";

                // Si aucun praticien n'est défini sur ce rendez-vous, on affecte le médecin courant.
                if (dto.UtilisateurId == 0)
                {
                    dto.UtilisateurId = userContext.CurrentMedecinId ?? userContext.CurrentUserId ?? 0;
                }
            }

            // Charger les infos patient si déjà présent
            if (dto.PatientId != 0)
            {
                var patient = patientAppService.ObtenirParId(dto.PatientId);
                if (patient != null)
                    txtPatient.Text = $"{patient.Nom} {patient.Prenom}";
            }

            var date = dto.DateRendezVous == default ? DateTime.Today : dto.DateRendezVous;
            var heure = dto.HeureRendezVous == default ? new TimeSpan(9, 0, 0) : dto.HeureRendezVous;

            dtpDate.Value = date;
            dtpHeure.Value = date.Date.Add(heure);
            txtTypedeSoins.Text = dto.TypedeSoins;

            cmbStatut.DataSource = Enum.GetValues(typeof(StatutRendezVous));
            cmbStatut.SelectedItem = dto.Statut;
        }

        private void BtnChoisirPatientClick(object sender, EventArgs e)
        {
            using (var frm = Program.ServiceProvider.GetRequiredService<PatientPickerForm>())
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.PatientSelectionne != null)
                {
                    dto.PatientId = frm.PatientSelectionne.Id;
                    txtPatient.Text = frm.PatientSelectionne.NomComplet;
                }
            }
        }

        private void BtnOkClick(object sender, EventArgs e)
        {
            try
            {
                if (dto.PatientId == 0)
                {
                    MessageBox.Show(this,
                        "Veuillez sélectionner un patient.",
                        "Erreur de saisie",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTypedeSoins.Text))
                {
                    MessageBox.Show(this,
                        "Veuillez saisir le type de soins.",
                        "Erreur de saisie",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Déterminer le praticien utilisé pour ce rendez-vous
                var praticienId = userContext.CurrentMedecinId ?? userContext.CurrentUserId ?? 0;
                if (praticienId == 0)
                {
                    MessageBox.Show(this,
                        "Utilisateur / médecin courant introuvable. Veuillez vous reconnecter.",
                        "Erreur",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                dto.DateRendezVous = dtpDate.Value.Date;
                dto.HeureRendezVous = dtpHeure.Value.TimeOfDay;
                dto.TypedeSoins = txtTypedeSoins.Text;
                dto.Statut = (StatutRendezVous)cmbStatut.SelectedItem;
                dto.UtilisateurId = praticienId;

                var isCreation = dto.Id == 0;
                if (isCreation)
                {
                    dto.Id = rdvAppService.Creer(dto);
                }
                else
                {
                    rdvAppService.MettreAJour(dto);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this,
                    ex.Message,
                    "Erreur de saisie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this,
                    ex.Message,
                    "Erreur métier",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Une erreur inattendue s'est produite.\r\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnCancelClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
