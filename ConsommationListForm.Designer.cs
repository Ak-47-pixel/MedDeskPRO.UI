using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class ConsommationListForm
    {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlFiltres = new System.Windows.Forms.Panel();
            this.tlpFiltres = new System.Windows.Forms.TableLayoutPanel();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.chkFiltrerParDate = new System.Windows.Forms.CheckBox();
            this.dtpDu = new System.Windows.Forms.DateTimePicker();
            this.lblAu = new System.Windows.Forms.Label();
            this.dtpAu = new System.Windows.Forms.DateTimePicker();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTotalConsommations = new System.Windows.Forms.Panel();
            this.lblTotalConsommationsValeur = new System.Windows.Forms.Label();
            this.lblTotalConsommations = new System.Windows.Forms.Label();
            this.pnlTotalQuantite = new System.Windows.Forms.Panel();
            this.lblTotalQuantiteValeur = new System.Windows.Forms.Label();
            this.lblTotalQuantite = new System.Windows.Forms.Label();
            this.pnlValeurTotale = new System.Windows.Forms.Panel();
            this.lblValeurTotaleValeur = new System.Windows.Forms.Label();
            this.lblValeurTotale = new System.Windows.Forms.Label();
            this.pnlArticlesDistincts = new System.Windows.Forms.Panel();
            this.lblArticlesDistinctsValeur = new System.Windows.Forms.Label();
            this.lblArticlesDistincts = new System.Windows.Forms.Label();
            this.pnlDerniereConsommation = new System.Windows.Forms.Panel();
            this.lblDerniereConsommationValeur = new System.Windows.Forms.Label();
            this.lblDerniereConsommation = new System.Windows.Forms.Label();
            this.pnlGridHost = new System.Windows.Forms.Panel();
            this.dgvConsommations = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDateConsommation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNomArticle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrixUnitaire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValeurConsommation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUtilisateur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommentaire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.panelPagination = new System.Windows.Forms.Panel();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnConsommer = new System.Windows.Forms.Button();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalConsommations.SuspendLayout();
            this.pnlTotalQuantite.SuspendLayout();
            this.pnlValeurTotale.SuspendLayout();
            this.pnlArticlesDistincts.SuspendLayout();
            this.pnlDerniereConsommation.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsommations)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.panelPagination.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlFiltres, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlStats, 0, 2);
            this.tlpRoot.Controls.Add(this.pnlGridHost, 0, 3);
            this.tlpRoot.Controls.Add(this.pnlFooter, 0, 4);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tlpRoot.RowCount = 5;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpRoot.Size = new System.Drawing.Size(1600, 760);
            this.tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblSousTitre);
            this.pnlHeader.Controls.Add(this.lblTitre);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(20, 16);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1560, 76);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSousTitre.Location = new System.Drawing.Point(0, 60);
            this.lblSousTitre.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(426, 16);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Recherchez, filtrez et consultez le journal des consommations de stock.";
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitre.Location = new System.Drawing.Point(0, 0);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(192, 16);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Historique des consommations";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFiltres
            // 
            this.pnlFiltres.Controls.Add(this.tlpFiltres);
            this.pnlFiltres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFiltres.Location = new System.Drawing.Point(20, 97);
            this.pnlFiltres.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlFiltres.Name = "pnlFiltres";
            this.pnlFiltres.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.pnlFiltres.Size = new System.Drawing.Size(1560, 114);
            this.pnlFiltres.TabIndex = 1;
            // 
            // tlpFiltres
            // 
            this.tlpFiltres.BackColor = System.Drawing.Color.Transparent;
            this.tlpFiltres.ColumnCount = 5;
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 131F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tlpFiltres.Controls.Add(this.lblRecherche, 0, 0);
            this.tlpFiltres.Controls.Add(this.txtRecherche, 1, 0);
            this.tlpFiltres.Controls.Add(this.chkFiltrerParDate, 0, 1);
            this.tlpFiltres.Controls.Add(this.dtpDu, 2, 1);
            this.tlpFiltres.Controls.Add(this.lblAu, 3, 1);
            this.tlpFiltres.Controls.Add(this.dtpAu, 4, 1);
            this.tlpFiltres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFiltres.Location = new System.Drawing.Point(15, 12);
            this.tlpFiltres.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.RowCount = 2;
            this.tlpFiltres.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFiltres.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFiltres.Size = new System.Drawing.Size(1530, 90);
            this.tlpFiltres.TabIndex = 0;
            // 
            // lblRecherche
            // 
            this.lblRecherche.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Location = new System.Drawing.Point(4, 11);
            this.lblRecherche.Margin = new System.Windows.Forms.Padding(4, 0, 10, 0);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(73, 16);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Recherche";
            this.lblRecherche.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRecherche
            // 
            this.txtRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpFiltres.SetColumnSpan(this.txtRecherche, 4);
            this.txtRecherche.Location = new System.Drawing.Point(138, 8);
            this.txtRecherche.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(1392, 22);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new System.EventHandler(this.TxtRecherche_TextChanged);
            // 
            // chkFiltrerParDate
            // 
            this.chkFiltrerParDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkFiltrerParDate.AutoSize = true;
            this.chkFiltrerParDate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkFiltrerParDate.Location = new System.Drawing.Point(4, 54);
            this.chkFiltrerParDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.chkFiltrerParDate.Name = "chkFiltrerParDate";
            this.chkFiltrerParDate.Size = new System.Drawing.Size(115, 20);
            this.chkFiltrerParDate.TabIndex = 2;
            this.chkFiltrerParDate.Text = "Filtrer par date";
            this.chkFiltrerParDate.UseVisualStyleBackColor = true;
            this.chkFiltrerParDate.CheckedChanged += new System.EventHandler(this.chkFiltrerParDate_CheckedChanged);
            // 
            // dtpDu
            // 
            this.dtpDu.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.dtpDu.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDu.Location = new System.Drawing.Point(1124, 53);
            this.dtpDu.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.dtpDu.Name = "dtpDu";
            this.dtpDu.Size = new System.Drawing.Size(120, 22);
            this.dtpDu.TabIndex = 4;
            this.dtpDu.ValueChanged += new System.EventHandler(this.dtpDu_ValueChanged);
            // 
            // lblAu
            // 
            this.lblAu.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblAu.AutoSize = true;
            this.lblAu.Location = new System.Drawing.Point(1359, 56);
            this.lblAu.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblAu.Name = "lblAu";
            this.lblAu.Size = new System.Drawing.Size(23, 16);
            this.lblAu.TabIndex = 5;
            this.lblAu.Text = "Au";
            this.lblAu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpAu
            // 
            this.dtpAu.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.dtpAu.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAu.Location = new System.Drawing.Point(1401, 53);
            this.dtpAu.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.dtpAu.Name = "dtpAu";
            this.dtpAu.Size = new System.Drawing.Size(129, 22);
            this.dtpAu.TabIndex = 6;
            this.dtpAu.ValueChanged += new System.EventHandler(this.dtpAu_ValueChanged);
            // 
            // pnlStats
            // 
            this.pnlStats.Controls.Add(this.tlpStats);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStats.Location = new System.Drawing.Point(20, 221);
            this.pnlStats.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(1560, 78);
            this.pnlStats.TabIndex = 2;
            // 
            // tlpStats
            // 
            this.tlpStats.BackColor = System.Drawing.Color.Transparent;
            this.tlpStats.ColumnCount = 5;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.Controls.Add(this.pnlTotalConsommations, 0, 0);
            this.tlpStats.Controls.Add(this.pnlTotalQuantite, 1, 0);
            this.tlpStats.Controls.Add(this.pnlValeurTotale, 2, 0);
            this.tlpStats.Controls.Add(this.pnlArticlesDistincts, 3, 0);
            this.tlpStats.Controls.Add(this.pnlDerniereConsommation, 4, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStats.Location = new System.Drawing.Point(0, 0);
            this.tlpStats.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1560, 78);
            this.tlpStats.TabIndex = 0;
            // 
            // pnlTotalConsommations
            // 
            this.pnlTotalConsommations.Controls.Add(this.lblTotalConsommationsValeur);
            this.pnlTotalConsommations.Controls.Add(this.lblTotalConsommations);
            this.pnlTotalConsommations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalConsommations.Location = new System.Drawing.Point(4, 4);
            this.pnlTotalConsommations.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTotalConsommations.Name = "pnlTotalConsommations";
            this.pnlTotalConsommations.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlTotalConsommations.Size = new System.Drawing.Size(304, 70);
            this.pnlTotalConsommations.TabIndex = 0;
            // 
            // lblTotalConsommationsValeur
            // 
            this.lblTotalConsommationsValeur.AutoSize = true;
            this.lblTotalConsommationsValeur.Location = new System.Drawing.Point(15, 30);
            this.lblTotalConsommationsValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalConsommationsValeur.Name = "lblTotalConsommationsValeur";
            this.lblTotalConsommationsValeur.Size = new System.Drawing.Size(14, 16);
            this.lblTotalConsommationsValeur.TabIndex = 1;
            this.lblTotalConsommationsValeur.Text = "0";
            // 
            // lblTotalConsommations
            // 
            this.lblTotalConsommations.AutoSize = true;
            this.lblTotalConsommations.Location = new System.Drawing.Point(15, 8);
            this.lblTotalConsommations.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalConsommations.Name = "lblTotalConsommations";
            this.lblTotalConsommations.Size = new System.Drawing.Size(136, 16);
            this.lblTotalConsommations.TabIndex = 0;
            this.lblTotalConsommations.Text = "Total consommations";
            // 
            // pnlTotalQuantite
            // 
            this.pnlTotalQuantite.Controls.Add(this.lblTotalQuantiteValeur);
            this.pnlTotalQuantite.Controls.Add(this.lblTotalQuantite);
            this.pnlTotalQuantite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalQuantite.Location = new System.Drawing.Point(316, 4);
            this.pnlTotalQuantite.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTotalQuantite.Name = "pnlTotalQuantite";
            this.pnlTotalQuantite.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlTotalQuantite.Size = new System.Drawing.Size(304, 70);
            this.pnlTotalQuantite.TabIndex = 1;
            // 
            // lblTotalQuantiteValeur
            // 
            this.lblTotalQuantiteValeur.AutoSize = true;
            this.lblTotalQuantiteValeur.Location = new System.Drawing.Point(15, 30);
            this.lblTotalQuantiteValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalQuantiteValeur.Name = "lblTotalQuantiteValeur";
            this.lblTotalQuantiteValeur.Size = new System.Drawing.Size(14, 16);
            this.lblTotalQuantiteValeur.TabIndex = 1;
            this.lblTotalQuantiteValeur.Text = "0";
            // 
            // lblTotalQuantite
            // 
            this.lblTotalQuantite.AutoSize = true;
            this.lblTotalQuantite.Location = new System.Drawing.Point(15, 8);
            this.lblTotalQuantite.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalQuantite.Name = "lblTotalQuantite";
            this.lblTotalQuantite.Size = new System.Drawing.Size(88, 16);
            this.lblTotalQuantite.TabIndex = 0;
            this.lblTotalQuantite.Text = "Total quantité";
            // 
            // pnlValeurTotale
            // 
            this.pnlValeurTotale.Controls.Add(this.lblValeurTotaleValeur);
            this.pnlValeurTotale.Controls.Add(this.lblValeurTotale);
            this.pnlValeurTotale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlValeurTotale.Location = new System.Drawing.Point(628, 4);
            this.pnlValeurTotale.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlValeurTotale.Name = "pnlValeurTotale";
            this.pnlValeurTotale.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlValeurTotale.Size = new System.Drawing.Size(304, 70);
            this.pnlValeurTotale.TabIndex = 2;
            // 
            // lblValeurTotaleValeur
            // 
            this.lblValeurTotaleValeur.AutoSize = true;
            this.lblValeurTotaleValeur.Location = new System.Drawing.Point(15, 30);
            this.lblValeurTotaleValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblValeurTotaleValeur.Name = "lblValeurTotaleValeur";
            this.lblValeurTotaleValeur.Size = new System.Drawing.Size(31, 16);
            this.lblValeurTotaleValeur.TabIndex = 1;
            this.lblValeurTotaleValeur.Text = "0,00";
            // 
            // lblValeurTotale
            // 
            this.lblValeurTotale.AutoSize = true;
            this.lblValeurTotale.Location = new System.Drawing.Point(15, 8);
            this.lblValeurTotale.Margin = new System.Windows.Forms.Padding(0);
            this.lblValeurTotale.Name = "lblValeurTotale";
            this.lblValeurTotale.Size = new System.Drawing.Size(82, 16);
            this.lblValeurTotale.TabIndex = 0;
            this.lblValeurTotale.Text = "Valeur totale";
            // 
            // pnlArticlesDistincts
            // 
            this.pnlArticlesDistincts.Controls.Add(this.lblArticlesDistinctsValeur);
            this.pnlArticlesDistincts.Controls.Add(this.lblArticlesDistincts);
            this.pnlArticlesDistincts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlArticlesDistincts.Location = new System.Drawing.Point(940, 4);
            this.pnlArticlesDistincts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlArticlesDistincts.Name = "pnlArticlesDistincts";
            this.pnlArticlesDistincts.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlArticlesDistincts.Size = new System.Drawing.Size(304, 70);
            this.pnlArticlesDistincts.TabIndex = 3;
            // 
            // lblArticlesDistinctsValeur
            // 
            this.lblArticlesDistinctsValeur.AutoSize = true;
            this.lblArticlesDistinctsValeur.Location = new System.Drawing.Point(15, 30);
            this.lblArticlesDistinctsValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblArticlesDistinctsValeur.Name = "lblArticlesDistinctsValeur";
            this.lblArticlesDistinctsValeur.Size = new System.Drawing.Size(14, 16);
            this.lblArticlesDistinctsValeur.TabIndex = 1;
            this.lblArticlesDistinctsValeur.Text = "0";
            // 
            // lblArticlesDistincts
            // 
            this.lblArticlesDistincts.AutoSize = true;
            this.lblArticlesDistincts.Location = new System.Drawing.Point(15, 8);
            this.lblArticlesDistincts.Margin = new System.Windows.Forms.Padding(0);
            this.lblArticlesDistincts.Name = "lblArticlesDistincts";
            this.lblArticlesDistincts.Size = new System.Drawing.Size(102, 16);
            this.lblArticlesDistincts.TabIndex = 0;
            this.lblArticlesDistincts.Text = "Articles distincts";
            // 
            // pnlDerniereConsommation
            // 
            this.pnlDerniereConsommation.Controls.Add(this.lblDerniereConsommationValeur);
            this.pnlDerniereConsommation.Controls.Add(this.lblDerniereConsommation);
            this.pnlDerniereConsommation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDerniereConsommation.Location = new System.Drawing.Point(1252, 4);
            this.pnlDerniereConsommation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlDerniereConsommation.Name = "pnlDerniereConsommation";
            this.pnlDerniereConsommation.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlDerniereConsommation.Size = new System.Drawing.Size(304, 70);
            this.pnlDerniereConsommation.TabIndex = 4;
            // 
            // lblDerniereConsommationValeur
            // 
            this.lblDerniereConsommationValeur.AutoSize = true;
            this.lblDerniereConsommationValeur.Location = new System.Drawing.Point(15, 30);
            this.lblDerniereConsommationValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblDerniereConsommationValeur.Name = "lblDerniereConsommationValeur";
            this.lblDerniereConsommationValeur.Size = new System.Drawing.Size(11, 16);
            this.lblDerniereConsommationValeur.TabIndex = 1;
            this.lblDerniereConsommationValeur.Text = "-";
            // 
            // lblDerniereConsommation
            // 
            this.lblDerniereConsommation.AutoSize = true;
            this.lblDerniereConsommation.Location = new System.Drawing.Point(15, 8);
            this.lblDerniereConsommation.Margin = new System.Windows.Forms.Padding(0);
            this.lblDerniereConsommation.Name = "lblDerniereConsommation";
            this.lblDerniereConsommation.Size = new System.Drawing.Size(150, 16);
            this.lblDerniereConsommation.TabIndex = 0;
            this.lblDerniereConsommation.Text = "Dernière consommation";
            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.dgvConsommations);
            this.pnlGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridHost.Location = new System.Drawing.Point(20, 304);
            this.pnlGridHost.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridHost.Size = new System.Drawing.Size(1560, 380);
            this.pnlGridHost.TabIndex = 3;
            // 
            // dgvConsommations
            // 
            this.dgvConsommations.AllowUserToAddRows = false;
            this.dgvConsommations.AllowUserToDeleteRows = false;
            this.dgvConsommations.AllowUserToResizeRows = false;
            this.dgvConsommations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvConsommations.ColumnHeadersHeight = 32;
            this.dgvConsommations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvConsommations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colDateConsommation,
            this.colNomArticle,
            this.colReference,
            this.colQuantite,
            this.colUnite,
            this.colPrixUnitaire,
            this.colValeurConsommation,
            this.colUtilisateur,
            this.colCommentaire});
            this.dgvConsommations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConsommations.Location = new System.Drawing.Point(1, 1);
            this.dgvConsommations.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvConsommations.MultiSelect = false;
            this.dgvConsommations.Name = "dgvConsommations";
            this.dgvConsommations.ReadOnly = true;
            this.dgvConsommations.RowHeadersVisible = false;
            this.dgvConsommations.RowHeadersWidth = 51;
            this.dgvConsommations.RowTemplate.Height = 27;
            this.dgvConsommations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConsommations.Size = new System.Drawing.Size(1558, 378);
            this.dgvConsommations.TabIndex = 0;
            // 
            // colId
            // 
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Id";
            this.colId.MinimumWidth = 60;
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;
            this.colId.Width = 70;
            // 
            // colDateConsommation
            // 
            this.colDateConsommation.DataPropertyName = "DateConsommation";
            this.colDateConsommation.HeaderText = "Date";
            this.colDateConsommation.MinimumWidth = 90;
            this.colDateConsommation.Name = "colDateConsommation";
            this.colDateConsommation.ReadOnly = true;
            this.colDateConsommation.Width = 95;
            // 
            // colNomArticle
            // 
            this.colNomArticle.DataPropertyName = "NomArticle";
            this.colNomArticle.HeaderText = "Article";
            this.colNomArticle.MinimumWidth = 180;
            this.colNomArticle.Name = "colNomArticle";
            this.colNomArticle.ReadOnly = true;
            this.colNomArticle.Width = 220;
            // 
            // colReference
            // 
            this.colReference.DataPropertyName = "Reference";
            this.colReference.HeaderText = "Référence";
            this.colReference.MinimumWidth = 90;
            this.colReference.Name = "colReference";
            this.colReference.ReadOnly = true;
            this.colReference.Width = 110;
            // 
            // colQuantite
            // 
            this.colQuantite.DataPropertyName = "Quantite";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N2";
            this.colQuantite.DefaultCellStyle = dataGridViewCellStyle1;
            this.colQuantite.HeaderText = "Quantité";
            this.colQuantite.MinimumWidth = 90;
            this.colQuantite.Name = "colQuantite";
            this.colQuantite.ReadOnly = true;
            this.colQuantite.Width = 95;
            // 
            // colUnite
            // 
            this.colUnite.DataPropertyName = "Unite";
            this.colUnite.HeaderText = "Unité";
            this.colUnite.MinimumWidth = 70;
            this.colUnite.Name = "colUnite";
            this.colUnite.ReadOnly = true;
            this.colUnite.Width = 80;
            // 
            // colPrixUnitaire
            // 
            this.colPrixUnitaire.DataPropertyName = "PrixUnitaire";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            this.colPrixUnitaire.DefaultCellStyle = dataGridViewCellStyle2;
            this.colPrixUnitaire.HeaderText = "Prix unitaire";
            this.colPrixUnitaire.MinimumWidth = 95;
            this.colPrixUnitaire.Name = "colPrixUnitaire";
            this.colPrixUnitaire.ReadOnly = true;
            this.colPrixUnitaire.Width = 110;
            // 
            // colValeurConsommation
            // 
            this.colValeurConsommation.DataPropertyName = "ValeurConsommation";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            this.colValeurConsommation.DefaultCellStyle = dataGridViewCellStyle3;
            this.colValeurConsommation.HeaderText = "Valeur";
            this.colValeurConsommation.MinimumWidth = 90;
            this.colValeurConsommation.Name = "colValeurConsommation";
            this.colValeurConsommation.ReadOnly = true;
            this.colValeurConsommation.Width = 95;
            // 
            // colUtilisateur
            // 
            this.colUtilisateur.DataPropertyName = "UtilisateurNom";
            this.colUtilisateur.HeaderText = "Utilisateur";
            this.colUtilisateur.MinimumWidth = 100;
            this.colUtilisateur.Name = "colUtilisateur";
            this.colUtilisateur.ReadOnly = true;
            this.colUtilisateur.Width = 130;
            // 
            // colCommentaire
            // 
            this.colCommentaire.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCommentaire.DataPropertyName = "Commentaire";
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.colCommentaire.DefaultCellStyle = dataGridViewCellStyle4;
            this.colCommentaire.HeaderText = "Commentaire";
            this.colCommentaire.MinimumWidth = 180;
            this.colCommentaire.Name = "colCommentaire";
            this.colCommentaire.ReadOnly = true;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(20, 684);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1560, 60);
            this.pnlFooter.TabIndex = 4;
            // 
            // tlpFooter
            // 
            this.tlpFooter.BackColor = System.Drawing.Color.Transparent;
            this.tlpFooter.ColumnCount = 2;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpFooter.Controls.Add(this.panelPagination, 0, 0);
            this.tlpFooter.Controls.Add(this.flpActions, 1, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(0, 0);
            this.tlpFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(1560, 60);
            this.tlpFooter.TabIndex = 0;
            // 
            // panelPagination
            // 
            this.panelPagination.BackColor = System.Drawing.Color.Transparent;
            this.panelPagination.Controls.Add(this.btnNext);
            this.panelPagination.Controls.Add(this.btnPrev);
            this.panelPagination.Controls.Add(this.lblPageInfo);
            this.panelPagination.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPagination.Location = new System.Drawing.Point(0, 0);
            this.panelPagination.Margin = new System.Windows.Forms.Padding(0);
            this.panelPagination.Name = "panelPagination";
            this.panelPagination.Size = new System.Drawing.Size(858, 60);
            this.panelPagination.TabIndex = 0;
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(142, 4);
            this.btnNext.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(125, 32);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "Suivant";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrev
            // 
            this.btnPrev.Location = new System.Drawing.Point(8, 4);
            this.btnPrev.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(125, 32);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "Précédent";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Location = new System.Drawing.Point(311, 10);
            this.lblPageInfo.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(119, 16);
            this.lblPageInfo.TabIndex = 0;
            this.lblPageInfo.Text = "Page 1 - 0 à 0 sur 0";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpActions
            // 
            this.flpActions.BackColor = System.Drawing.Color.Transparent;
            this.flpActions.Controls.Add(this.btnConsommer);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpActions.Location = new System.Drawing.Point(858, 0);
            this.flpActions.Margin = new System.Windows.Forms.Padding(0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(702, 60);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;
            // 
            // btnConsommer
            // 
            this.btnConsommer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConsommer.Location = new System.Drawing.Point(452, 6);
            this.btnConsommer.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.btnConsommer.Name = "btnConsommer";
            this.btnConsommer.Size = new System.Drawing.Size(250, 32);
            this.btnConsommer.TabIndex = 1;
            this.btnConsommer.Text = "Nouvelle consommation";
            this.btnConsommer.UseVisualStyleBackColor = true;
            this.btnConsommer.Click += new System.EventHandler(this.btnConsommer_Click);
            // 
            // ConsommationListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1600, 760);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(0);
            this.MinimumSize = new System.Drawing.Size(1350, 680);
            this.Name = "ConsommationListForm";
            this.Text = "Consommations";
            this.Load += new System.EventHandler(this.ConsommationListForm_Load);
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalConsommations.ResumeLayout(false);
            this.pnlTotalConsommations.PerformLayout();
            this.pnlTotalQuantite.ResumeLayout(false);
            this.pnlTotalQuantite.PerformLayout();
            this.pnlValeurTotale.ResumeLayout(false);
            this.pnlValeurTotale.PerformLayout();
            this.pnlArticlesDistincts.ResumeLayout(false);
            this.pnlArticlesDistincts.PerformLayout();
            this.pnlDerniereConsommation.ResumeLayout(false);
            this.pnlDerniereConsommation.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsommations)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.panelPagination.ResumeLayout(false);
            this.panelPagination.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlFiltres;
        private System.Windows.Forms.TableLayoutPanel tlpFiltres;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.CheckBox chkFiltrerParDate;
        private System.Windows.Forms.DateTimePicker dtpDu;
        private System.Windows.Forms.Label lblAu;
        private System.Windows.Forms.DateTimePicker dtpAu;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlTotalConsommations;
        private System.Windows.Forms.Label lblTotalConsommations;
        private System.Windows.Forms.Label lblTotalConsommationsValeur;
        private System.Windows.Forms.Panel pnlTotalQuantite;
        private System.Windows.Forms.Label lblTotalQuantite;
        private System.Windows.Forms.Label lblTotalQuantiteValeur;
        private System.Windows.Forms.Panel pnlValeurTotale;
        private System.Windows.Forms.Label lblValeurTotale;
        private System.Windows.Forms.Label lblValeurTotaleValeur;
        private System.Windows.Forms.Panel pnlArticlesDistincts;
        private System.Windows.Forms.Label lblArticlesDistincts;
        private System.Windows.Forms.Label lblArticlesDistinctsValeur;
        private System.Windows.Forms.Panel pnlDerniereConsommation;
        private System.Windows.Forms.Label lblDerniereConsommation;
        private System.Windows.Forms.Label lblDerniereConsommationValeur;
        private System.Windows.Forms.Panel pnlGridHost;
        private System.Windows.Forms.DataGridView dgvConsommations;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private System.Windows.Forms.Panel panelPagination;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnConsommer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDateConsommation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNomArticle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReference;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrixUnitaire;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValeurConsommation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUtilisateur;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommentaire;
    }
}
