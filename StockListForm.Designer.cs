using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class StockListForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot;

        private Panel pnlHeader;
        private Label lblTitre;
        private Label lblSousTitre;

        private Panel pnlFiltres;
        private TableLayoutPanel tlpFiltres;
        private Label lblRecherche;
        private TextBox txtRecherche;
        private Label lblEtat;
        private CheckBox chkActifsSeulement;
        private CheckBox chkSousSeuilSeulement;

        private Panel pnlStats;
        private TableLayoutPanel tlpStats;
        private Panel pnlTotalArticles;
        private Label lblTotalArticlesValeur;
        private Label lblTotalArticles;
        private Panel pnlArticlesSousSeuil;
        private Label lblArticlesSousSeuilValeur;
        private Label lblArticlesSousSeuil;
        private Panel pnlArticlesActifs;
        private Label lblArticlesActifsValeur;
        private Label lblArticlesActifs;
        private Panel pnlValeurStock;
        private Label lblValeurStockValeur;
        private Label lblValeurStock;

        private Panel pnlGridHost;
        private DataGridView dgvStocks;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Button btnNext;
        private Button btnPrev;
        private Label lblPageInfo;
        private FlowLayoutPanel flpActions;
        private Button btnNouveau;
        private Button btnBasculerActif;

        private DataGridViewTextBoxColumn colStockId;
        private DataGridViewTextBoxColumn colStockNomArticle;
        private DataGridViewTextBoxColumn colStockUnite;
        private DataGridViewTextBoxColumn colStockQuantite;
        private DataGridViewTextBoxColumn colStockMinimum;
        private DataGridViewTextBoxColumn colStockPrixUnitaire;
        private DataGridViewCheckBoxColumn colStockActif;
        private DataGridViewCheckBoxColumn colStockSousSeuil;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                    components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();

            this.tlpRoot = new TableLayoutPanel();
            this.pnlHeader = new Panel();
            this.lblSousTitre = new Label();
            this.lblTitre = new Label();
            this.pnlFiltres = new Panel();
            this.tlpFiltres = new TableLayoutPanel();
            this.lblRecherche = new Label();
            this.txtRecherche = new TextBox();
            this.lblEtat = new Label();
            this.chkActifsSeulement = new CheckBox();
            this.chkSousSeuilSeulement = new CheckBox();
            this.pnlStats = new Panel();
            this.tlpStats = new TableLayoutPanel();
            this.pnlTotalArticles = new Panel();
            this.lblTotalArticlesValeur = new Label();
            this.lblTotalArticles = new Label();
            this.pnlArticlesSousSeuil = new Panel();
            this.lblArticlesSousSeuilValeur = new Label();
            this.lblArticlesSousSeuil = new Label();
            this.pnlArticlesActifs = new Panel();
            this.lblArticlesActifsValeur = new Label();
            this.lblArticlesActifs = new Label();
            this.pnlValeurStock = new Panel();
            this.lblValeurStockValeur = new Label();
            this.lblValeurStock = new Label();
            this.pnlGridHost = new Panel();
            this.dgvStocks = new DataGridView();
            this.colStockId = new DataGridViewTextBoxColumn();
            this.colStockNomArticle = new DataGridViewTextBoxColumn();
            this.colStockUnite = new DataGridViewTextBoxColumn();
            this.colStockQuantite = new DataGridViewTextBoxColumn();
            this.colStockMinimum = new DataGridViewTextBoxColumn();
            this.colStockPrixUnitaire = new DataGridViewTextBoxColumn();
            this.colStockActif = new DataGridViewCheckBoxColumn();
            this.colStockSousSeuil = new DataGridViewCheckBoxColumn();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.panelPagination = new Panel();
            this.btnNext = new Button();
            this.btnPrev = new Button();
            this.lblPageInfo = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnBasculerActif = new Button();
            this.btnNouveau = new Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalArticles.SuspendLayout();
            this.pnlArticlesSousSeuil.SuspendLayout();
            this.pnlArticlesActifs.SuspendLayout();
            this.pnlValeurStock.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((ISupportInitialize)(this.dgvStocks)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.panelPagination.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.SuspendLayout();

            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlFiltres, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlStats, 0, 2);
            this.tlpRoot.Controls.Add(this.pnlGridHost, 0, 3);
            this.tlpRoot.Controls.Add(this.pnlFooter, 0, 4);
            this.tlpRoot.Dock = DockStyle.Fill;
            this.tlpRoot.Location = new Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new Padding(16, 13, 16, 13);
            this.tlpRoot.RowCount = 5;
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 61F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 99F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            this.tlpRoot.Size = new Size(1280, 608);
            this.tlpRoot.TabIndex = 0;

            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblSousTitre);
            this.pnlHeader.Controls.Add(this.lblTitre);
            this.pnlHeader.Dock = DockStyle.Fill;
            this.pnlHeader.Location = new Point(19, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1242, 55);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new Font("Segoe UI", 9F);
            this.lblSousTitre.Location = new Point(2, 32);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new Size(489, 20);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Consultez, recherchez et gérez les articles et niveaux de stock du cabinet.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblTitre.Location = new Point(0, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new Size(211, 35);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Gestion du stock";

            // 
            // pnlFiltres
            // 
            this.pnlFiltres.Controls.Add(this.tlpFiltres);
            this.pnlFiltres.Dock = DockStyle.Fill;
            this.pnlFiltres.Location = new Point(19, 77);
            this.pnlFiltres.Name = "pnlFiltres";
            this.pnlFiltres.Padding = new Padding(12, 10, 12, 10);
            this.pnlFiltres.Size = new Size(1242, 93);
            this.pnlFiltres.TabIndex = 1;

            // 
            // tlpFiltres
            // 
            this.tlpFiltres.ColumnCount = 5;
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.Controls.Add(this.lblRecherche, 0, 0);
            this.tlpFiltres.Controls.Add(this.txtRecherche, 1, 0);
            this.tlpFiltres.Controls.Add(this.lblEtat, 0, 1);
            this.tlpFiltres.Controls.Add(this.chkActifsSeulement, 1, 1);
            this.tlpFiltres.Controls.Add(this.chkSousSeuilSeulement, 2, 1);
            this.tlpFiltres.Dock = DockStyle.Fill;
            this.tlpFiltres.Location = new Point(12, 10);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.RowCount = 2;
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.tlpFiltres.Size = new Size(1218, 73);
            this.tlpFiltres.TabIndex = 0;

            // 
            // lblRecherche
            // 
            this.lblRecherche.Anchor = AnchorStyles.Left;
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRecherche.Location = new Point(3, 4);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new Size(81, 20);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Recherche";

            // 
            // txtRecherche
            // 
            this.txtRecherche.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.tlpFiltres.SetColumnSpan(this.txtRecherche, 4);
            this.txtRecherche.Location = new Point(113, 3);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new Size(1102, 22);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new EventHandler(this.txtRecherche_TextChanged);

            // 
            // lblEtat
            // 
            this.lblEtat.Anchor = AnchorStyles.Left;
            this.lblEtat.AutoSize = true;
            this.lblEtat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblEtat.Location = new Point(3, 30);
            this.lblEtat.Name = "lblEtat";
            this.lblEtat.Size = new Size(60, 40);
            this.lblEtat.TabIndex = 2;
            this.lblEtat.Text = "Filtres rapides";

            // 
            // chkActifsSeulement
            // 
            this.chkActifsSeulement.Anchor = AnchorStyles.Left;
            this.chkActifsSeulement.AutoSize = true;
            this.chkActifsSeulement.CheckAlign = ContentAlignment.MiddleRight;
            this.chkActifsSeulement.Font = new Font("Segoe UI", 9F);
            this.chkActifsSeulement.Location = new Point(113, 38);
            this.chkActifsSeulement.Name = "chkActifsSeulement";
            this.chkActifsSeulement.Size = new Size(140, 24);
            this.chkActifsSeulement.TabIndex = 2;
            this.chkActifsSeulement.Text = "Actifs seulement";
            this.chkActifsSeulement.UseVisualStyleBackColor = true;
            this.chkActifsSeulement.CheckedChanged += new EventHandler(this.chkActifsSeulement_CheckedChanged);

            // 
            // chkSousSeuilSeulement
            // 
            this.chkSousSeuilSeulement.Anchor = AnchorStyles.Left;
            this.chkSousSeuilSeulement.AutoSize = true;
            this.chkSousSeuilSeulement.CheckAlign = ContentAlignment.MiddleRight;
            this.chkSousSeuilSeulement.Font = new Font("Segoe UI", 9F);
            this.chkSousSeuilSeulement.Location = new Point(751, 38);
            this.chkSousSeuilSeulement.Name = "chkSousSeuilSeulement";
            this.chkSousSeuilSeulement.Size = new Size(168, 24);
            this.chkSousSeuilSeulement.TabIndex = 3;
            this.chkSousSeuilSeulement.Text = "Sous seuil seulement";
            this.chkSousSeuilSeulement.UseVisualStyleBackColor = true;
            this.chkSousSeuilSeulement.CheckedChanged += new EventHandler(this.chkSousSeuilSeulement_CheckedChanged);

            // 
            // pnlStats
            // 
            this.pnlStats.Controls.Add(this.tlpStats);
            this.pnlStats.Dock = DockStyle.Fill;
            this.pnlStats.Location = new Point(19, 176);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new Size(1242, 64);
            this.pnlStats.TabIndex = 2;

            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.pnlTotalArticles, 0, 0);
            this.tlpStats.Controls.Add(this.pnlArticlesSousSeuil, 1, 0);
            this.tlpStats.Controls.Add(this.pnlArticlesActifs, 2, 0);
            this.tlpStats.Controls.Add(this.pnlValeurStock, 3, 0);
            this.tlpStats.Dock = DockStyle.Fill;
            this.tlpStats.Location = new Point(0, 0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpStats.Size = new Size(1242, 64);
            this.tlpStats.TabIndex = 0;

            // 
            // pnlTotalArticles
            // 
            this.pnlTotalArticles.Controls.Add(this.lblTotalArticlesValeur);
            this.pnlTotalArticles.Controls.Add(this.lblTotalArticles);
            this.pnlTotalArticles.Dock = DockStyle.Fill;
            this.pnlTotalArticles.Location = new Point(3, 3);
            this.pnlTotalArticles.Name = "pnlTotalArticles";
            this.pnlTotalArticles.Padding = new Padding(12, 8, 12, 8);
            this.pnlTotalArticles.Size = new Size(304, 58);
            this.pnlTotalArticles.TabIndex = 0;

            // 
            // lblTotalArticlesValeur
            // 
            this.lblTotalArticlesValeur.AutoSize = true;
            this.lblTotalArticlesValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTotalArticlesValeur.Location = new Point(12, 24);
            this.lblTotalArticlesValeur.Name = "lblTotalArticlesValeur";
            this.lblTotalArticlesValeur.Size = new Size(26, 30);
            this.lblTotalArticlesValeur.TabIndex = 1;
            this.lblTotalArticlesValeur.Text = "0";

            // 
            // lblTotalArticles
            // 
            this.lblTotalArticles.AutoSize = true;
            this.lblTotalArticles.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTotalArticles.Location = new Point(12, 6);
            this.lblTotalArticles.Name = "lblTotalArticles";
            this.lblTotalArticles.Size = new Size(62, 20);
            this.lblTotalArticles.TabIndex = 0;
            this.lblTotalArticles.Text = "Articles";

            // 
            // pnlArticlesSousSeuil
            // 
            this.pnlArticlesSousSeuil.Controls.Add(this.lblArticlesSousSeuilValeur);
            this.pnlArticlesSousSeuil.Controls.Add(this.lblArticlesSousSeuil);
            this.pnlArticlesSousSeuil.Dock = DockStyle.Fill;
            this.pnlArticlesSousSeuil.Location = new Point(313, 3);
            this.pnlArticlesSousSeuil.Name = "pnlArticlesSousSeuil";
            this.pnlArticlesSousSeuil.Padding = new Padding(12, 8, 12, 8);
            this.pnlArticlesSousSeuil.Size = new Size(304, 58);
            this.pnlArticlesSousSeuil.TabIndex = 1;

            // 
            // lblArticlesSousSeuilValeur
            // 
            this.lblArticlesSousSeuilValeur.AutoSize = true;
            this.lblArticlesSousSeuilValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblArticlesSousSeuilValeur.Location = new Point(12, 24);
            this.lblArticlesSousSeuilValeur.Name = "lblArticlesSousSeuilValeur";
            this.lblArticlesSousSeuilValeur.Size = new Size(26, 30);
            this.lblArticlesSousSeuilValeur.TabIndex = 1;
            this.lblArticlesSousSeuilValeur.Text = "0";

            // 
            // lblArticlesSousSeuil
            // 
            this.lblArticlesSousSeuil.AutoSize = true;
            this.lblArticlesSousSeuil.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblArticlesSousSeuil.Location = new Point(12, 6);
            this.lblArticlesSousSeuil.Name = "lblArticlesSousSeuil";
            this.lblArticlesSousSeuil.Size = new Size(78, 20);
            this.lblArticlesSousSeuil.TabIndex = 0;
            this.lblArticlesSousSeuil.Text = "Sous seuil";

            // 
            // pnlArticlesActifs
            // 
            this.pnlArticlesActifs.Controls.Add(this.lblArticlesActifsValeur);
            this.pnlArticlesActifs.Controls.Add(this.lblArticlesActifs);
            this.pnlArticlesActifs.Dock = DockStyle.Fill;
            this.pnlArticlesActifs.Location = new Point(623, 3);
            this.pnlArticlesActifs.Name = "pnlArticlesActifs";
            this.pnlArticlesActifs.Padding = new Padding(12, 8, 12, 8);
            this.pnlArticlesActifs.Size = new Size(304, 58);
            this.pnlArticlesActifs.TabIndex = 2;

            // 
            // lblArticlesActifsValeur
            // 
            this.lblArticlesActifsValeur.AutoSize = true;
            this.lblArticlesActifsValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblArticlesActifsValeur.Location = new Point(12, 24);
            this.lblArticlesActifsValeur.Name = "lblArticlesActifsValeur";
            this.lblArticlesActifsValeur.Size = new Size(26, 30);
            this.lblArticlesActifsValeur.TabIndex = 1;
            this.lblArticlesActifsValeur.Text = "0";

            // 
            // lblArticlesActifs
            // 
            this.lblArticlesActifs.AutoSize = true;
            this.lblArticlesActifs.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblArticlesActifs.Location = new Point(12, 6);
            this.lblArticlesActifs.Name = "lblArticlesActifs";
            this.lblArticlesActifs.Size = new Size(104, 20);
            this.lblArticlesActifs.TabIndex = 0;
            this.lblArticlesActifs.Text = "Articles actifs";

            // 
            // pnlValeurStock
            // 
            this.pnlValeurStock.Controls.Add(this.lblValeurStockValeur);
            this.pnlValeurStock.Controls.Add(this.lblValeurStock);
            this.pnlValeurStock.Dock = DockStyle.Fill;
            this.pnlValeurStock.Location = new Point(933, 3);
            this.pnlValeurStock.Name = "pnlValeurStock";
            this.pnlValeurStock.Padding = new Padding(12, 8, 12, 8);
            this.pnlValeurStock.Size = new Size(306, 58);
            this.pnlValeurStock.TabIndex = 3;

            // 
            // lblValeurStockValeur
            // 
            this.lblValeurStockValeur.AutoSize = true;
            this.lblValeurStockValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblValeurStockValeur.Location = new Point(12, 24);
            this.lblValeurStockValeur.Name = "lblValeurStockValeur";
            this.lblValeurStockValeur.Size = new Size(58, 30);
            this.lblValeurStockValeur.TabIndex = 1;
            this.lblValeurStockValeur.Text = "0,00";

            // 
            // lblValeurStock
            // 
            this.lblValeurStock.AutoSize = true;
            this.lblValeurStock.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblValeurStock.Location = new Point(12, 6);
            this.lblValeurStock.Name = "lblValeurStock";
            this.lblValeurStock.Size = new Size(113, 20);
            this.lblValeurStock.TabIndex = 0;
            this.lblValeurStock.Text = "Valeur affichée";

            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.dgvStocks);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new Point(19, 246);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new Size(1242, 298);
            this.pnlGridHost.TabIndex = 3;

            // 
            // dgvStocks
            // 
            this.dgvStocks.AllowUserToAddRows = false;
            this.dgvStocks.AllowUserToDeleteRows = false;
            this.dgvStocks.AllowUserToResizeRows = false;
            this.dgvStocks.ColumnHeadersHeight = 29;
            this.dgvStocks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStocks.Columns.AddRange(new DataGridViewColumn[] {
                this.colStockId,
                this.colStockNomArticle,
                this.colStockUnite,
                this.colStockQuantite,
                this.colStockMinimum,
                this.colStockPrixUnitaire,
                this.colStockActif,
                this.colStockSousSeuil});
            this.dgvStocks.Dock = DockStyle.Fill;
            this.dgvStocks.Location = new Point(1, 1);
            this.dgvStocks.MultiSelect = false;
            this.dgvStocks.Name = "dgvStocks";
            this.dgvStocks.ReadOnly = true;
            this.dgvStocks.RowHeadersVisible = false;
            this.dgvStocks.RowHeadersWidth = 51;
            this.dgvStocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvStocks.Size = new Size(1240, 296);
            this.dgvStocks.TabIndex = 0;
            this.dgvStocks.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvStocks_CellDoubleClick);
            this.dgvStocks.SelectionChanged += new EventHandler(this.dgvStocks_SelectionChanged);

            // 
            // colStockId
            // 
            this.colStockId.DataPropertyName = "Id";
            this.colStockId.HeaderText = "Id";
            this.colStockId.MinimumWidth = 60;
            this.colStockId.Name = "colStockId";
            this.colStockId.ReadOnly = true;
            this.colStockId.Visible = false;
            this.colStockId.Width = 70;

            // 
            // colStockNomArticle
            // 
            this.colStockNomArticle.DataPropertyName = "NomArticle";
            this.colStockNomArticle.HeaderText = "Article";
            this.colStockNomArticle.MinimumWidth = 220;
            this.colStockNomArticle.Name = "colStockNomArticle";
            this.colStockNomArticle.ReadOnly = true;
            this.colStockNomArticle.Width = 300;

            // 
            // colStockUnite
            // 
            this.colStockUnite.DataPropertyName = "Unite";
            this.colStockUnite.HeaderText = "Unité";
            this.colStockUnite.MinimumWidth = 70;
            this.colStockUnite.Name = "colStockUnite";
            this.colStockUnite.ReadOnly = true;
            this.colStockUnite.Width = 90;

            // 
            // colStockQuantite
            // 
            this.colStockQuantite.DataPropertyName = "Quantite";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            this.colStockQuantite.DefaultCellStyle = dataGridViewCellStyle4;
            this.colStockQuantite.HeaderText = "Stock";
            this.colStockQuantite.MinimumWidth = 90;
            this.colStockQuantite.Name = "colStockQuantite";
            this.colStockQuantite.ReadOnly = true;
            this.colStockQuantite.Width = 110;

            // 
            // colStockMinimum
            // 
            this.colStockMinimum.DataPropertyName = "StockMinimum";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N2";
            this.colStockMinimum.DefaultCellStyle = dataGridViewCellStyle5;
            this.colStockMinimum.HeaderText = "Seuil";
            this.colStockMinimum.MinimumWidth = 90;
            this.colStockMinimum.Name = "colStockMinimum";
            this.colStockMinimum.ReadOnly = true;
            this.colStockMinimum.Width = 110;

            // 
            // colStockPrixUnitaire
            // 
            this.colStockPrixUnitaire.DataPropertyName = "PrixUnitaire";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N2";
            this.colStockPrixUnitaire.DefaultCellStyle = dataGridViewCellStyle6;
            this.colStockPrixUnitaire.HeaderText = "Prix unitaire";
            this.colStockPrixUnitaire.MinimumWidth = 105;
            this.colStockPrixUnitaire.Name = "colStockPrixUnitaire";
            this.colStockPrixUnitaire.ReadOnly = true;
            this.colStockPrixUnitaire.Width = 130;

            // 
            // colStockActif
            // 
            this.colStockActif.DataPropertyName = "Actif";
            this.colStockActif.HeaderText = "Actif";
            this.colStockActif.MinimumWidth = 65;
            this.colStockActif.Name = "colStockActif";
            this.colStockActif.ReadOnly = true;
            this.colStockActif.Width = 90;

            // 
            // colStockSousSeuil
            // 
            this.colStockSousSeuil.DataPropertyName = "EstSousSeuil";
            this.colStockSousSeuil.HeaderText = "Sous seuil";
            this.colStockSousSeuil.MinimumWidth = 85;
            this.colStockSousSeuil.Name = "colStockSousSeuil";
            this.colStockSousSeuil.ReadOnly = true;
            this.colStockSousSeuil.Width = 105;

            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = DockStyle.Fill;
            this.pnlFooter.Location = new Point(19, 550);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new Size(1242, 42);
            this.pnlFooter.TabIndex = 4;

            // 
            // tlpFooter
            // 
            this.tlpFooter.ColumnCount = 2;
            this.tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            this.tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            this.tlpFooter.Controls.Add(this.panelPagination, 0, 0);
            this.tlpFooter.Controls.Add(this.flpActions, 1, 0);
            this.tlpFooter.Dock = DockStyle.Fill;
            this.tlpFooter.Location = new Point(0, 0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpFooter.Size = new Size(1242, 42);
            this.tlpFooter.TabIndex = 0;

            // 
            // panelPagination
            // 
            this.panelPagination.Controls.Add(this.btnNext);
            this.panelPagination.Controls.Add(this.btnPrev);
            this.panelPagination.Controls.Add(this.lblPageInfo);
            this.panelPagination.Dock = DockStyle.Fill;
            this.panelPagination.Location = new Point(3, 3);
            this.panelPagination.Name = "panelPagination";
            this.panelPagination.Size = new Size(677, 36);
            this.panelPagination.TabIndex = 0;

            // 
            // btnNext
            // 
            this.btnNext.Location = new Point(116, 3);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new Size(90, 24);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "Suivant";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new EventHandler(this.btnNext_Click);

            // 
            // btnPrev
            // 
            this.btnPrev.Location = new Point(20, 3);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new Size(90, 24);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "Précédent";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new EventHandler(this.btnPrev_Click);

            // 
            // lblPageInfo
            // 
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Location = new Point(226, 5);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new Size(119, 16);
            this.lblPageInfo.TabIndex = 0;
            this.lblPageInfo.Text = "Page 1 - 0 à 0 sur 0";

            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnBasculerActif);
            this.flpActions.Controls.Add(this.btnNouveau);
            this.flpActions.Dock = DockStyle.Fill;
            this.flpActions.FlowDirection = FlowDirection.RightToLeft;
            this.flpActions.Location = new Point(686, 3);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new Size(553, 36);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;

            // 
            // btnBasculerActif
            // 
            this.btnBasculerActif.Location = new Point(410, 3);
            this.btnBasculerActif.Name = "btnBasculerActif";
            this.btnBasculerActif.Size = new Size(140, 26);
            this.btnBasculerActif.TabIndex = 2;
            this.btnBasculerActif.Text = "Activer / Désactiver";
            this.btnBasculerActif.UseVisualStyleBackColor = true;
            this.btnBasculerActif.Click += new EventHandler(this.btnBasculerActif_Click);

            // 
            // btnNouveau
            // 
            this.btnNouveau.Location = new Point(136, 3);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new Size(268, 26);
            this.btnNouveau.TabIndex = 1;
            this.btnNouveau.Text = "Nouvel article";
            this.btnNouveau.UseVisualStyleBackColor = true;
            this.btnNouveau.Click += new EventHandler(this.btnNouveau_Click);

            // 
            // StockListForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new Size(1080, 544);
            this.Name = "StockListForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestion du stock";
            this.Load += new EventHandler(this.StockListForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalArticles.ResumeLayout(false);
            this.pnlTotalArticles.PerformLayout();
            this.pnlArticlesSousSeuil.ResumeLayout(false);
            this.pnlArticlesSousSeuil.PerformLayout();
            this.pnlArticlesActifs.ResumeLayout(false);
            this.pnlArticlesActifs.PerformLayout();
            this.pnlValeurStock.ResumeLayout(false);
            this.pnlValeurStock.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvStocks)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.panelPagination.ResumeLayout(false);
            this.panelPagination.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}