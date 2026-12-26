using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.Services.Applica.Search;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class StockPickerForm : Form
    {
        private readonly IStockModuleAppService stockModuleAppService;
        private readonly BindingList<StockListItemDto> bindingList;

        public StockListItemDto StockSelectionne { get; private set; }

        public StockPickerForm(IStockModuleAppService stockModuleAppService)
        {
            this.stockModuleAppService = stockModuleAppService
                ?? throw new ArgumentNullException(nameof(stockModuleAppService));

            bindingList = new BindingList<StockListItemDto>();

            InitializeComponent();

            dgvStocks.AutoGenerateColumns = false;
            dgvStocks.DataSource = bindingList;
        }

        private void StockPickerForm_Load(object sender, EventArgs e)
        {
            chkActifsSeulement.Checked = true;
            chkDisponibleSeulement.Checked = true;
            ChargerStocks();
        }

        private void TxtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerStocks();
        }

        private void ChkActifsSeulement_CheckedChanged(object sender, EventArgs e)
        {
            ChargerStocks();
        }

        private void ChkDisponibleSeulement_CheckedChanged(object sender, EventArgs e)
        {
            ChargerStocks();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            StockSelectionne = ObtenirSelection();

            if (StockSelectionne == null)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un article.",
                    "Sélection article",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (chkDisponibleSeulement.Checked && StockSelectionne.Quantite <= 0m)
            {
                MessageBox.Show(
                    this,
                    "L'article sélectionné n'est pas disponible en stock.",
                    "Sélection article",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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

        private void DgvStocks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            StockSelectionne = ObtenirSelection();
            if (StockSelectionne == null)
                return;

            if (chkDisponibleSeulement.Checked && StockSelectionne.Quantite <= 0m)
            {
                MessageBox.Show(
                    this,
                    "L'article sélectionné n'est pas disponible en stock.",
                    "Sélection article",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private StockListItemDto ObtenirSelection()
        {
            return dgvStocks.CurrentRow != null
                ? dgvStocks.CurrentRow.DataBoundItem as StockListItemDto
                : null;
        }

        private void ChargerStocks()
        {
            try
            {
                var criteria = new StockSearchCriteria
                {
                    Texte = string.IsNullOrWhiteSpace(txtRecherche.Text)
                        ? null
                        : txtRecherche.Text.Trim(),
                    ActifSeulement = chkActifsSeulement.Checked ? (bool?)true : null
                };

                var result = stockModuleAppService.RechercherStocks(criteria, 0, 200);

                var items = (result != null && result.Items != null
                        ? result.Items
                        : Enumerable.Empty<StockListItemDto>())
                    .Where(x => x != null);

                if (chkDisponibleSeulement.Checked)
                    items = items.Where(x => x.Quantite > 0m);

                var liste = items
                    .OrderBy(x => x.NomArticle)
                    .ThenBy(x => x.Id)
                    .ToList();

                bindingList.Clear();

                foreach (var item in liste)
                    bindingList.Add(item);

                lblInfo.Text = liste.Count == 0
                    ? "Aucun article disponible."
                    : string.Format("{0} article(s) trouvé(s).", liste.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Chargement des articles",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}