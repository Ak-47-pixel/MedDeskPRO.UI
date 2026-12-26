using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public sealed partial class ModeleOrdonnancePickerForm : Form
    {
        private readonly IModeleOrdonnanceAppService modeleAppService;
        private readonly BindingList<ModeleOrdonnanceSelectionDto> bindingList;

        public ModeleOrdonnanceSelectionDto Selection
        {
            get
            {
                return dgvModeles?.CurrentRow?.DataBoundItem as ModeleOrdonnanceSelectionDto;
            }
        }

        public ModeleOrdonnancePickerForm(IModeleOrdonnanceAppService modeleAppService)
        {
            this.modeleAppService = modeleAppService ?? throw new ArgumentNullException(nameof(modeleAppService));
            bindingList = new BindingList<ModeleOrdonnanceSelectionDto>();

            InitializeComponent();
            InitialiserGrille();
            MettreAJourActions();
            RafraichirApercu();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ChargerListe();
        }

        private void InitialiserGrille()
        {
            dgvModeles.AutoGenerateColumns = false;
            dgvModeles.ReadOnly = true;
            dgvModeles.MultiSelect = false;
            dgvModeles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvModeles.AllowUserToAddRows = false;
            dgvModeles.AllowUserToDeleteRows = false;
            dgvModeles.AllowUserToResizeRows = false;
            dgvModeles.RowHeadersVisible = false;
            dgvModeles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvModeles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvModeles.DataSource = bindingList;

            dgvModeles.Columns.Clear();

            dgvModeles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ModeleOrdonnanceSelectionDto.Id),
                HeaderText = "Id",
                Name = "colId",
                FillWeight = 50f,
                MinimumWidth = 60
            });

            dgvModeles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ModeleOrdonnanceSelectionDto.TitreAffichage),
                HeaderText = "Modèle",
                Name = "colTitre",
                FillWeight = 160f,
                MinimumWidth = 140
            });

            dgvModeles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ModeleOrdonnanceSelectionDto.ResumeEntete),
                HeaderText = "Aperçu entête",
                Name = "colResumeEntete",
                FillWeight = 190f,
                MinimumWidth = 180
            });

            dgvModeles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ModeleOrdonnanceSelectionDto.ResumePied),
                HeaderText = "Aperçu pied",
                Name = "colResumePied",
                FillWeight = 190f,
                MinimumWidth = 180
            });
        }

        private void ChargerListe()
        {
            try
            {
                UseWaitCursor = true;
                Cursor = Cursors.WaitCursor;

                var texteRecherche = string.IsNullOrWhiteSpace(txtRecherche.Text)
                    ? null
                    : txtRecherche.Text.Trim();

                var items = (modeleAppService.RechercherSelectionnables() ?? Enumerable.Empty<ModeleOrdonnanceSelectionDto>())
                    .Where(x => x != null)
                    .Where(x =>
                        string.IsNullOrWhiteSpace(texteRecherche) ||
                        x.Id.ToString().Contains(texteRecherche) ||
                        (!string.IsNullOrWhiteSpace(x.TitreAffichage) &&
                         x.TitreAffichage.IndexOf(texteRecherche, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrWhiteSpace(x.TexteEntete) &&
                         x.TexteEntete.IndexOf(texteRecherche, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrWhiteSpace(x.TextePied) &&
                         x.TextePied.IndexOf(texteRecherche, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrWhiteSpace(x.Logopath) &&
                         x.Logopath.IndexOf(texteRecherche, StringComparison.OrdinalIgnoreCase) >= 0))
                    .OrderBy(x => x.Id)
                    .ToList();

                bindingList.RaiseListChangedEvents = false;
                bindingList.Clear();

                foreach (var item in items)
                {
                    bindingList.Add(item);
                }

                bindingList.RaiseListChangedEvents = true;
                bindingList.ResetBindings();

                if (dgvModeles.Rows.Count > 0)
                {
                    dgvModeles.ClearSelection();
                    dgvModeles.Rows[0].Selected = true;

                    if (dgvModeles.Rows[0].Cells.Count > 0)
                    {
                        dgvModeles.CurrentCell = dgvModeles.Rows[0].Cells[0];
                    }
                }
                else
                {
                    dgvModeles.ClearSelection();
                }

                RafraichirApercu();
                MettreAJourActions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
                Cursor = Cursors.Default;
            }
        }

        private void RafraichirApercu()
        {
            var selection = Selection;
            txtEntete.Text = selection?.TexteEntete ?? string.Empty;
            txtPied.Text = selection?.TextePied ?? string.Empty;
        }

        private void MettreAJourActions()
        {
            var selection = Selection;
            btnOk.Enabled = selection != null && selection.Id > 0;
        }

        private void TxtRechercheTextChanged(object sender, EventArgs e)
        {
            ChargerListe();
        }

        private void BtnRechercherClick(object sender, EventArgs e)
        {
            ChargerListe();
        }

        private void DgvModelesSelectionChanged(object sender, EventArgs e)
        {
            RafraichirApercu();
            MettreAJourActions();
        }

        private void DgvModelesCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ValiderSelection();
            }
        }

        private void BtnOkClick(object sender, EventArgs e)
        {
            ValiderSelection();
        }

        private void BtnAnnulerClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ValiderSelection()
        {
            var selection = Selection;
            if (selection == null || selection.Id <= 0)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un modèle valide.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}