using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using System;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class UtilisateurEditForm : Form
    {
        private readonly IUtilisateurAppService utilisateurAppService;
        private UtilisateurDetailDto dto;

        public UtilisateurEditForm(IUtilisateurAppService utilisateurAppService)
        {
            this.utilisateurAppService = utilisateurAppService ?? throw new ArgumentNullException(nameof(utilisateurAppService));
            InitializeComponent();
        }
        public void ChargerUtilisateur(int? id)
        {
            if (id == null)
            {
                dto = new UtilisateurDetailDto();
                lblTitre.Text = "Nouvel utilisateur";
            }
            else
            {
                dto = utilisateurAppService.ObtenirParId(id.Value)
                      ?? throw new InvalidOperationException("Utilisateur introuvable.");
                lblTitre.Text = "Modifier l'utilisateur";
            }

            RafraichirEcran();
        }

        private void RafraichirEcran()
        {
            txtUsername.Text = dto.Username;
            txtPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;

            // Sélection du rôle dans la combo
            if (!string.IsNullOrWhiteSpace(dto.Role))
            {
                var index = cmbRole.FindStringExact(dto.Role);
                cmbRole.SelectedIndex = index >= 0 ? index : -1;
            }
            else
            {
                cmbRole.SelectedIndex = -1;
            }
        }

        private void MettreAJourDtoDepuisEcran()
        {
            dto.Username = txtUsername.Text;
            dto.Role = cmbRole.SelectedItem as string;   // rôle choisi dans la combo
            dto.Password = txtPassword.Text;
            dto.ConfirmPassword = txtConfirmPassword.Text;
        }

        private void BtnOkClick(object sender, EventArgs e)
        {
            try
            {
                MettreAJourDtoDepuisEcran();

                if (dto.Id == 0)
                {
                    dto.Id = utilisateurAppService.CreerUtilisateur(dto);
                }
                else
                {
                    utilisateurAppService.MettreAJourUtilisateur(dto);
                }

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
                MessageBox.Show(this, "Une erreur inattendue s'est produite.\n\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAnnulerClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
