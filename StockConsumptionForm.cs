using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class StockConsumptionForm : Form
    {
        private const decimal QuantiteMinimale = 0.01m;
        private const decimal QuantiteMaximaleParDefaut = 100000000m;

        private readonly IStockModuleAppService stockModuleAppService;
        private readonly IServiceProvider serviceProvider;
        private readonly NavigationThemeManager navigationThemeManager;

        private ResponsiveFormScaler responsiveScaler;
        private int? stockId;
        private bool isSaving;
        private StockDetailDto stock;

        public int? ConsommationIdCreee { get; private set; }

        public StockConsumptionForm(
            IStockModuleAppService stockModuleAppService,
            IServiceProvider serviceProvider)
        {
            this.stockModuleAppService = stockModuleAppService
                ?? throw new ArgumentNullException(nameof(stockModuleAppService));

            this.serviceProvider = serviceProvider
                ?? throw new ArgumentNullException(nameof(serviceProvider));

            navigationThemeManager = new NavigationThemeManager();

            InitializeComponent();
            InitialiserFormulaire();
            ConfigurerResponsiveScaling();
            ConfigurerTheme();
        }

        public StockConsumptionForm(
            IStockModuleAppService stockModuleAppService,
            IServiceProvider serviceProvider,
            int stockId)
            : this(stockModuleAppService, serviceProvider)
        {
            if (stockId <= 0)
                throw new ArgumentOutOfRangeException(nameof(stockId));

            this.stockId = stockId;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                ActualiserDateAutomatique();

                if (stockId.HasValue)
                    ChargerStock(stockId.Value);
                else
                    ReinitialiserAffichageStock();
            }
            catch (Exception ex)
            {
                ReinitialiserAffichageStock();

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Consommation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                MettreAJourEtatSaisie();
            }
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

                if (navigationThemeManager != null)
                    navigationThemeManager.Dispose();

                if (components != null)
                    components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitialiserFormulaire()
        {
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            nudQuantite.DecimalPlaces = 2;
            nudQuantite.Minimum = QuantiteMinimale;
            nudQuantite.Maximum = QuantiteMaximaleParDefaut;
            nudQuantite.ThousandsSeparator = true;
            nudQuantite.TextAlign = HorizontalAlignment.Right;

            txtCommentaire.MaxLength = 4000;

            AcceptButton = btnEnregistrer;
            CancelButton = btnAnnuler;

            ActualiserDateAutomatique();
            ReinitialiserAffichageStock();
        }

        private void ConfigurerResponsiveScaling()
        {
            responsiveScaler = this.EnableResponsiveScaling(s =>
            {
                s.MinScaleFactor = 0.96f;
                s.MaxScaleFactor = 1.08f;
                s.MinFontSize = 9.0f;
                s.MinHeadlineFontSize = 13.0f;
                s.ResizeFonts = true;
                s.ResizeLooseControls = false;
                s.ResizeDataGridViewRows = true;
                s.ResizePaddingAndMargins = false;
                s.RespectFixedDialogForms = true;
            });
        }

        private void ConfigurerTheme()
        {
            SuspendLayout();

            try
            {
                ThemeManager.Instance.ApplyToForm(this);
                ThemeManager.Instance.ApplyToControlTree(this);

                BackColor = UiThemeColors.AppBackground;
                ForeColor = UiThemeColors.TextPrimary;
                Font = UiFonts.Body;

                AppliquerSurfaces();
                AppliquerTextes();
                AppliquerChamps();
                AppliquerBoutons();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void AppliquerSurfaces()
        {
            UiSurfaceStyles.ApplyHeaderPanel(pnlHeader);
            UiSurfaceStyles.ApplyFooterPanel(pnlFooter);

            pnlRoot.BackColor = UiThemeColors.AppBackground;
            pnlRoot.ForeColor = UiThemeColors.TextPrimary;

            pnlHeader.BackColor = UiThemeColors.AppBackground;
            pnlHeader.BorderStyle = BorderStyle.None;

            tlpArticle.BackColor = Color.Transparent;
            tlpArticle.ForeColor = UiThemeColors.TextPrimary;
            tlpArticle.Margin = Padding.Empty;
            tlpArticle.Padding = Padding.Empty;

            tlpSaisie.BackColor = Color.Transparent;
            tlpSaisie.ForeColor = UiThemeColors.TextPrimary;
            tlpSaisie.Margin = Padding.Empty;
            tlpSaisie.Padding = Padding.Empty;

            StyliserCarte(pnlArticleCard);
            StyliserCarte(pnlSaisieCard);

            pnlFooter.BackColor = Color.Transparent;
            flpFooter.BackColor = Color.Transparent;
        }

        private static void StyliserCarte(Panel panel)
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

        private void AppliquerTextes()
        {
            UiSurfaceStyles.ApplyTitleLabel(lblTitre);
            UiSurfaceStyles.ApplyCaptionLabel(lblSousTitre);

            lblTitre.TextAlign = ContentAlignment.MiddleLeft;
            lblSousTitre.TextAlign = ContentAlignment.MiddleLeft;

            AppliquerLabelCaption(lblArticle);
            AppliquerLabelCaption(lblUnite);
            AppliquerLabelCaption(lblDisponible);
            AppliquerLabelCaption(lblPrix);
            AppliquerLabelCaption(lblQuantite);
            AppliquerLabelCaption(lblDateConsommation);
            AppliquerLabelCaption(lblCommentaire);

            AppliquerLabelValeur(lblArticleValeur, true);
            AppliquerLabelValeur(lblUniteValeur, false);
            AppliquerLabelValeur(lblDisponibleValeur, false);
            AppliquerLabelValeur(lblPrixValeur, false);
            AppliquerLabelValeur(lblDateConsommationValeur, false);
        }

        private static void AppliquerLabelCaption(Label label)
        {
            if (label == null)
                return;

            label.ForeColor = UiThemeColors.TextSecondary;
            label.Font = UiFonts.BodyBold;
            label.BackColor = Color.Transparent;
        }

        private static void AppliquerLabelValeur(Label label, bool isHeadline)
        {
            if (label == null)
                return;

            label.ForeColor = UiThemeColors.TextPrimary;
            label.Font = isHeadline ? UiFonts.BodyBold : UiFonts.Body;
            label.BackColor = Color.Transparent;
        }

        private void AppliquerChamps()
        {
            ThemeManager.Instance.ApplyToTextBoxBase(txtCommentaire);
            StyliserNumericUpDown(nudQuantite);
        }

        private static void StyliserNumericUpDown(NumericUpDown numericUpDown)
        {
            if (numericUpDown == null)
                return;

            numericUpDown.BackColor = UiThemeColors.InputBackground;
            numericUpDown.ForeColor = UiThemeColors.TextPrimary;
            numericUpDown.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown.Font = UiFonts.Input;
        }

        private void AppliquerBoutons()
        {
            UiButtonStyles.ApplyPrimary(btnChoisirArticle);
            UiButtonStyles.ApplyPrimary(btnEnregistrer);
            UiButtonStyles.ApplySecondary(btnAnnuler);

            btnChoisirArticle.Text = "Choisir un article";
            btnEnregistrer.Text = "Enregistrer";
            btnAnnuler.Text = "Annuler";
        }

        private void btnChoisirArticle_Click(object sender, EventArgs e)
        {
            if (isSaving)
                return;

            try
            {
                ChoisirArticle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Sélection article",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (isSaving)
                return;

            try
            {
                if (!stockId.HasValue || stockId.Value <= 0)
                {
                    throw new InvalidOperationException(
                        "Veuillez sélectionner un article à consommer.");
                }

                StockConsumptionCreateDto dto = ConstruireDto();

                isSaving = true;
                Cursor = Cursors.WaitCursor;
                MettreAJourEtatSaisie();

                StockConsumptionExecutionResultDto result =
                    stockModuleAppService.EnregistrerConsommation(dto);

                if (result == null)
                {
                    throw new InvalidOperationException(
                        "Aucun résultat n’a été retourné par le module stock.");
                }

                ConsommationIdCreee = result.Consommation != null
                    ? (int?)result.Consommation.Id
                    : null;

                if (result.Stock != null)
                    stock = result.Stock;

                string message = ConstruireMessageSucces(result);

                MessageBox.Show(
                    this,
                    message,
                    "Consommation enregistrée",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Consommation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isSaving = false;
                Cursor = Cursors.Default;
                MettreAJourEtatSaisie();
            }
        }

        private StockConsumptionCreateDto ConstruireDto()
        {
            if (!stockId.HasValue || stockId.Value <= 0)
            {
                throw new InvalidOperationException(
                    "Aucun article de stock n’est sélectionné.");
            }

            return new StockConsumptionCreateDto
            {
                StockId = stockId.Value,
                Quantite = nudQuantite.Value,
                DateConsommation = DateTime.Today,
                Commentaire = NullIfWhiteSpace(txtCommentaire.Text)
            };
        }

        private void ChoisirArticle()
        {
            using (StockPickerForm picker = serviceProvider
                .GetRequiredService<StockPickerForm>())
            {
                if (picker.ShowDialog(this) != DialogResult.OK ||
                    picker.StockSelectionne == null)
                {
                    return;
                }

                ChargerStock(picker.StockSelectionne.Id);
            }
        }

        private void ChargerStock(int id)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            StockDetailDto stockCharge = stockModuleAppService.ObtenirStockParId(id);

            if (stockCharge == null)
                throw new InvalidOperationException("Article de stock introuvable.");

            stockId = stockCharge.Id;
            stock = stockCharge;

            lblArticleValeur.Text = stock.NomArticle ?? "-";
            lblUniteValeur.Text = string.IsNullOrWhiteSpace(stock.Unite)
                ? "-"
                : stock.Unite;

            lblDisponibleValeur.Text = stock.Quantite.ToString("N2");
            lblPrixValeur.Text = stock.PrixUnitaire.ToString("N2");
            lblDateConsommationValeur.Text = DateTime.Today.ToShortDateString();

            decimal maximumSaisie = stock.Quantite > 0m
                ? stock.Quantite
                : QuantiteMinimale;

            nudQuantite.Maximum = maximumSaisie;
            nudQuantite.Value = ClampDecimal(
                QuantiteMinimale,
                nudQuantite.Minimum,
                nudQuantite.Maximum);

            MettreAJourEtatSaisie();
        }

        private void ReinitialiserAffichageStock()
        {
            stock = null;
            stockId = null;

            lblArticleValeur.Text = "-";
            lblUniteValeur.Text = "-";
            lblDisponibleValeur.Text = "0,00";
            lblPrixValeur.Text = "0,00";
            lblDateConsommationValeur.Text = DateTime.Today.ToShortDateString();

            nudQuantite.Maximum = QuantiteMaximaleParDefaut;
            nudQuantite.Value = ClampDecimal(
                QuantiteMinimale,
                nudQuantite.Minimum,
                nudQuantite.Maximum);

            txtCommentaire.Clear();

            MettreAJourEtatSaisie();
        }

        private void ActualiserDateAutomatique()
        {
            lblDateConsommationValeur.Text = DateTime.Today.ToShortDateString();
        }

        private void MettreAJourEtatSaisie()
        {
            bool articleCharge = stock != null &&
                                 stockId.HasValue &&
                                 stockId.Value > 0;

            bool saisieAutorisee = articleCharge && !isSaving;

            btnChoisirArticle.Enabled = !isSaving;
            nudQuantite.Enabled = saisieAutorisee;
            txtCommentaire.Enabled = saisieAutorisee;
            btnEnregistrer.Enabled = saisieAutorisee;
            btnAnnuler.Enabled = !isSaving;
        }

        private static string ConstruireMessageSucces(
            StockConsumptionExecutionResultDto result)
        {
            if (result == null)
                return "La consommation a été enregistrée.";

            string article = result.Stock != null &&
                             !string.IsNullOrWhiteSpace(result.Stock.NomArticle)
                ? result.Stock.NomArticle
                : "-";

            decimal quantiteAvant = result.QuantiteAvant;
            decimal quantiteConsommee = result.Consommation != null
                ? result.Consommation.Quantite
                : 0m;

            decimal quantiteApres = result.QuantiteApres;

            return
                "Article : " + article + Environment.NewLine +
                "Quantité avant : " + quantiteAvant.ToString("N2") + Environment.NewLine +
                "Quantité consommée : " + quantiteConsommee.ToString("N2") + Environment.NewLine +
                "Quantité après : " + quantiteApres.ToString("N2");
        }

        private static decimal ClampDecimal(
            decimal value,
            decimal minimum,
            decimal maximum)
        {
            if (maximum < minimum)
                return minimum;

            if (value < minimum)
                return minimum;

            if (value > maximum)
                return maximum;

            return value;
        }

        private static string NullIfWhiteSpace(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}