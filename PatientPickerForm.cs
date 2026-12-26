using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Search;
using MedDeskPRO.Services.Applica.Interfaces;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class PatientPickerForm : Form
    {
        private readonly IPatientAppService _patientAppService;
        private readonly BindingList<PatientListItemDto> _bindingList;

        public PatientListItemDto PatientSelectionne { get; private set; }

        public PatientPickerForm(IPatientAppService patientAppService)
        {
            _patientAppService = patientAppService ?? throw new ArgumentNullException(nameof(patientAppService));
            _bindingList = new BindingList<PatientListItemDto>();

            InitializeComponent();

            dgvPatients.AutoGenerateColumns = false;
            dgvPatients.DataSource = _bindingList;
        }

        private void PatientPickerForm_Load(object sender, EventArgs e)
        {
            ChargerPatients();
        }

        private void TxtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerPatients();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            PatientSelectionne = ObtenirSelection();
            if (PatientSelectionne == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un patient.",
                    "Info",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void DgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            PatientSelectionne = ObtenirSelection();
            if (PatientSelectionne != null)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private PatientListItemDto ObtenirSelection()
        {
            return dgvPatients.CurrentRow?.DataBoundItem as PatientListItemDto;
        }

        private void ChargerPatients()
        {
            var search = txtRecherche.Text.Trim();

            var criteria = new PatientSearchCriteria
            {
                Texte = string.IsNullOrWhiteSpace(search) ? null : search
                // Laisse Nom, Prenom, Cin à null pour ne pas les utiliser ici
            };

            var result = _patientAppService.Rechercher(criteria, 0, 100);

            _bindingList.Clear();
            foreach (var dto in result.Items)
                _bindingList.Add(dto);
        }

    }
}
