using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using System;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class StockEditForm : Form
    {
        private readonly IStockModuleAppService stockModuleAppService;

        private int? currentId;
        private bool isSaving;

        public int? StockIdCreeOuModifie { get; private set; }

        public StockEditForm(IStockModuleAppService stockModuleAppService)
        {
            this.stockModuleAppService = stockModuleAppService
                ?? throw new ArgumentNullException(nameof(stockModuleAppService));

            InitializeComponent();
            InitialiserFormulaire();
        }

        public void ChargerPourCreation()
        {
            currentId = null;
            Text = "Nouvel article de stock";
            lblTitre.Text = "Création d'un article";

            Remplir(new StockDetailDto
            {
                Id = 0,
                Quantite = 0m,
                StockMinimum = 0m,
                PrixUnitaire = 0m,
                DateEntree = DateTime.Today,
                Actif = true,
                EstSousSeuil = false
            });

            ConfigurerModeCreationModification();
        }

        public void ChargerPourModification(int stockId)
        {
            if (stockId <= 0) throw new ArgumentOutOfRangeException(nameof(stockId));

            var dto = stockModuleAppService.ObtenirStockParId(stockId);
            if (dto == null)
            {
                throw new InvalidOperationException("Article de stock introuvable.");
            }

            currentId = dto.Id;
            Text = "Modifier article stock";
            lblTitre.Text = "Modification article";

            Remplir(dto);
            ConfigurerModeCreationModification();
        }

        private void InitialiserFormulaire()
        {
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            txtNomArticle.MaxLength = 255;
            txtUnite.MaxLength = 255;
            txtReference.MaxLength = 255;
            txtDetails.MaxLength = 4000;

            nudQuantiteInitiale.DecimalPlaces = 2;
            nudQuantiteInitiale.Minimum = 0m;
            nudQuantiteInitiale.Maximum = 100000000m;
            nudQuantiteInitiale.ThousandsSeparator = true;

            nudStockMinimum.DecimalPlaces = 2;
            nudStockMinimum.Minimum = 0m;
            nudStockMinimum.Maximum = 100000000m;
            nudStockMinimum.ThousandsSeparator = true;

            nudPrixUnitaire.DecimalPlaces = 2;
            nudPrixUnitaire.Minimum = 0m;
            nudPrixUnitaire.Maximum = 100000000m;
            nudPrixUnitaire.ThousandsSeparator = true;

            dtpDateEntree.Format = DateTimePickerFormat.Short;

            AcceptButton = btnEnregistrer;
            CancelButton = btnAnnuler;
        }

        private void ConfigurerModeCreationModification()
        {
            var isCreation = !currentId.HasValue || currentId.Value <= 0;

            lblQuantiteInitiale.Visible = isCreation;
            nudQuantiteInitiale.Visible = isCreation;
            nudQuantiteInitiale.Enabled = isCreation;

            lblQuantite.Visible = !isCreation;
            lblQuantiteValeur.Visible = !isCreation;

            lblActif.Visible = !isCreation;
            lblActifValeur.Visible = !isCreation;

            lblSousSeuil.Visible = !isCreation;
            lblSousSeuilValeur.Visible = !isCreation;

            if (isCreation)
            {
                lblAideQuantite.Text = "La quantité initiale n'est renseignée qu'à la création.";
            }
            else
            {
                lblAideQuantite.Text = "La quantité ne se modifie pas ici. Utilisez Entrée, Consommation ou Ajustement.";
            }
        }

        private void Remplir(StockDetailDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            txtNomArticle.Text = dto.NomArticle ?? string.Empty;
            txtUnite.Text = dto.Unite ?? string.Empty;
            nudQuantiteInitiale.Value = ClampDecimal(dto.Quantite, nudQuantiteInitiale.Minimum, nudQuantiteInitiale.Maximum);
            nudStockMinimum.Value = ClampDecimal(dto.StockMinimum, nudStockMinimum.Minimum, nudStockMinimum.Maximum);
            nudPrixUnitaire.Value = ClampDecimal(dto.PrixUnitaire, nudPrixUnitaire.Minimum, nudPrixUnitaire.Maximum);
            dtpDateEntree.Value = dto.DateEntree == default(DateTime) ? DateTime.Today : dto.DateEntree.Date;
            txtReference.Text = dto.Reference ?? string.Empty;
            txtDetails.Text = dto.Details ?? string.Empty;

            lblQuantiteValeur.Text = dto.Quantite.ToString("N2");
            lblActifValeur.Text = dto.Actif ? "Oui" : "Non";
            lblSousSeuilValeur.Text = dto.EstSousSeuil ? "Oui" : "Non";
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (isSaving) return;

            try
            {
                isSaving = true;
                Cursor = Cursors.WaitCursor;
                btnEnregistrer.Enabled = false;

                ValiderSaisie();

                if (EstModification)
                {
                    var dto = ConstruireUpdateDto();
                    stockModuleAppService.MettreAJourArticle(dto);
                    StockIdCreeOuModifie = dto.Id;
                }
                else
                {
                    var dto = ConstruireCreateDto();
                    StockIdCreeOuModifie = stockModuleAppService.CreerArticle(dto);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isSaving = false;
                Cursor = Cursors.Default;
                btnEnregistrer.Enabled = true;
            }
        }

        private bool EstModification
        {
            get { return currentId.HasValue && currentId.Value > 0; }
        }

        private StockCreateDto ConstruireCreateDto()
        {
            return new StockCreateDto
            {
                NomArticle = txtNomArticle.Text.Trim(),
                Unite = txtUnite.Text.Trim(),
                QuantiteInitiale = nudQuantiteInitiale.Value,
                StockMinimum = nudStockMinimum.Value,
                PrixUnitaire = nudPrixUnitaire.Value,
                DateEntree = dtpDateEntree.Value.Date,
                Reference = NullIfWhiteSpace(txtReference.Text),
                Details = NullIfWhiteSpace(txtDetails.Text)
            };
        }

        private StockUpdateDto ConstruireUpdateDto()
        {
            if (!currentId.HasValue || currentId.Value <= 0)
            {
                throw new InvalidOperationException("Impossible de construire une mise à jour sans identifiant.");
            }

            return new StockUpdateDto
            {
                Id = currentId.Value,
                NomArticle = txtNomArticle.Text.Trim(),
                Unite = txtUnite.Text.Trim(),
                StockMinimum = nudStockMinimum.Value,
                PrixUnitaire = nudPrixUnitaire.Value,
                DateEntree = dtpDateEntree.Value.Date,
                Reference = NullIfWhiteSpace(txtReference.Text),
                Details = NullIfWhiteSpace(txtDetails.Text)
            };
        }

        private void ValiderSaisie()
        {
            if (string.IsNullOrWhiteSpace(txtNomArticle.Text))
            {
                throw new InvalidOperationException("Le nom de l'article est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(txtUnite.Text))
            {
                throw new InvalidOperationException("L'unité est obligatoire.");
            }

            if (dtpDateEntree.Value.Date == default(DateTime))
            {
                throw new InvalidOperationException("La date d'entrée est obligatoire.");
            }

            if (!EstModification && nudQuantiteInitiale.Value < 0m)
            {
                throw new InvalidOperationException("La quantité initiale ne peut pas être négative.");
            }
        }

        private static decimal ClampDecimal(decimal value, decimal min, decimal max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static string NullIfWhiteSpace(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}