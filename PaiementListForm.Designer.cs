using System;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class PaiementListForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel tlpRoot;

        private Panel pnlHeader;
        private Label lblTitre;
        private Label lblSousTitre;

        private Panel pnlFiltres;
        private TableLayoutPanel tlpFiltres;
        private Label lblRecherche;
        private TextBox txtRecherche;
        private CheckBox chkFiltrerParDate;
        private DateTimePicker dtpDu;
        private Label lblAu;
        private DateTimePicker dtpAu;

        private Panel pnlStats;
        private TableLayoutPanel tlpStats;
        private Panel pnlTotalPaiements;
        private Label lblTotalPaiements;
        private Label lblTotalPaiementsValeur;
        private Panel pnlTotalEncaisse;
        private Label lblTotalEncaisse;
        private Label lblTotalEncaisseValeur;
        private Panel pnlResteGlobal;
        private Label lblResteGlobal;
        private Label lblResteGlobalValeur;
        private Panel pnlDernierPaiement;
        private Label lblDernierPaiement;
        private Label lblDernierPaiementValeur;

        private Panel pnlGridHost;
        private DataGridView dgvPaiements;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Button btnPrecedent;
        private Button btnSuivant;
        private Label lblStatut;
        private FlowLayoutPanel flpActions;
        private Button btnAjouter;

        private DataGridViewTextBoxColumn colDatePaiement;
        private DataGridViewTextBoxColumn colPatientNom;
        private DataGridViewTextBoxColumn colTypeDeSoins;
        private DataGridViewTextBoxColumn colDateActe;
        private DataGridViewTextBoxColumn colMontant;
        private DataGridViewTextBoxColumn colModePaiement;
        private DataGridViewTextBoxColumn colUtilisateurNom;
        private DataGridViewTextBoxColumn colResteApresPaiement;
        private DataGridViewTextBoxColumn colPatientCin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tlpRoot = new TableLayoutPanel();
            this.pnlHeader = new Panel();
            this.lblSousTitre = new Label();
            this.lblTitre = new Label();
            this.pnlFiltres = new Panel();
            this.tlpFiltres = new TableLayoutPanel();
            this.lblRecherche = new Label();
            this.txtRecherche = new TextBox();
            this.chkFiltrerParDate = new CheckBox();
            this.dtpDu = new DateTimePicker();
            this.lblAu = new Label();
            this.dtpAu = new DateTimePicker();
            this.pnlStats = new Panel();
            this.tlpStats = new TableLayoutPanel();
            this.pnlTotalPaiements = new Panel();
            this.lblTotalPaiementsValeur = new Label();
            this.lblTotalPaiements = new Label();
            this.pnlTotalEncaisse = new Panel();
            this.lblTotalEncaisseValeur = new Label();
            this.lblTotalEncaisse = new Label();
            this.pnlResteGlobal = new Panel();
            this.lblResteGlobalValeur = new Label();
            this.lblResteGlobal = new Label();
            this.pnlDernierPaiement = new Panel();
            this.lblDernierPaiementValeur = new Label();
            this.lblDernierPaiement = new Label();
            this.pnlGridHost = new Panel();
            this.dgvPaiements = new DataGridView();
            this.colDatePaiement = new DataGridViewTextBoxColumn();
            this.colPatientNom = new DataGridViewTextBoxColumn();
            this.colTypeDeSoins = new DataGridViewTextBoxColumn();
            this.colDateActe = new DataGridViewTextBoxColumn();
            this.colMontant = new DataGridViewTextBoxColumn();
            this.colModePaiement = new DataGridViewTextBoxColumn();
            this.colUtilisateurNom = new DataGridViewTextBoxColumn();
            this.colResteApresPaiement = new DataGridViewTextBoxColumn();
            this.colPatientCin = new DataGridViewTextBoxColumn();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.panelPagination = new Panel();
            this.btnSuivant = new Button();
            this.btnPrecedent = new Button();
            this.lblStatut = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnAjouter = new Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalPaiements.SuspendLayout();
            this.pnlTotalEncaisse.SuspendLayout();
            this.pnlResteGlobal.SuspendLayout();
            this.pnlDernierPaiement.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaiements)).BeginInit();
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
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new Padding(16, 13, 16, 13);
            this.tlpRoot.RowCount = 5;
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 61F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 99F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            this.tlpRoot.Size = new System.Drawing.Size(1280, 608);
            this.tlpRoot.TabIndex = 0;

            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblSousTitre);
            this.pnlHeader.Controls.Add(this.lblTitre);
            this.pnlHeader.Dock = DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(19, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1242, 55);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSousTitre.Location = new System.Drawing.Point(2, 32);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(386, 20);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Recherchez, filtrez et consultez les paiements enregistrés.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(0, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(315, 35);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Historique des paiements";

            // 
            // pnlFiltres
            // 
            this.pnlFiltres.Controls.Add(this.tlpFiltres);
            this.pnlFiltres.Dock = DockStyle.Fill;
            this.pnlFiltres.Location = new System.Drawing.Point(19, 77);
            this.pnlFiltres.Name = "pnlFiltres";
            this.pnlFiltres.Padding = new Padding(12, 10, 12, 10);
            this.pnlFiltres.Size = new System.Drawing.Size(1242, 93);
            this.pnlFiltres.TabIndex = 1;

            // 
            // tlpFiltres
            // 
            this.tlpFiltres.ColumnCount = 5;
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.Controls.Add(this.lblRecherche, 0, 0);
            this.tlpFiltres.Controls.Add(this.txtRecherche, 1, 0);
            this.tlpFiltres.Controls.Add(this.chkFiltrerParDate, 0, 1);
            this.tlpFiltres.Controls.Add(this.dtpDu, 2, 1);
            this.tlpFiltres.Controls.Add(this.lblAu, 3, 1);
            this.tlpFiltres.Controls.Add(this.dtpAu, 4, 1);
            this.tlpFiltres.Dock = DockStyle.Fill;
            this.tlpFiltres.Location = new System.Drawing.Point(12, 10);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.RowCount = 2;
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.tlpFiltres.Size = new System.Drawing.Size(1218, 73);
            this.tlpFiltres.TabIndex = 0;

            // 
            // lblRecherche
            // 
            this.lblRecherche.Anchor = AnchorStyles.Left;
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRecherche.Location = new System.Drawing.Point(3, 4);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(81, 20);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Recherche";

            // 
            // txtRecherche
            // 
            this.txtRecherche.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.tlpFiltres.SetColumnSpan(this.txtRecherche, 4);
            this.txtRecherche.Location = new System.Drawing.Point(113, 3);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(1102, 22);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new EventHandler(this.TxtRecherche_TextChanged);

            // 
            // chkFiltrerParDate
            // 
            this.chkFiltrerParDate.Anchor = AnchorStyles.Left;
            this.chkFiltrerParDate.AutoSize = true;
            this.chkFiltrerParDate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkFiltrerParDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkFiltrerParDate.Location = new System.Drawing.Point(3, 38);
            this.chkFiltrerParDate.Name = "chkFiltrerParDate";
            this.chkFiltrerParDate.Size = new System.Drawing.Size(104, 24);
            this.chkFiltrerParDate.TabIndex = 2;
            this.chkFiltrerParDate.Text = "Filtrer par date";
            this.chkFiltrerParDate.UseVisualStyleBackColor = true;
            this.chkFiltrerParDate.CheckedChanged += new EventHandler(this.ChkFiltrerParDate_CheckedChanged);

            // 
            // dtpDu
            // 
            this.dtpDu.Anchor = AnchorStyles.Left;
            this.dtpDu.Format = DateTimePickerFormat.Short;
            this.dtpDu.Location = new System.Drawing.Point(896, 39);
            this.dtpDu.Name = "dtpDu";
            this.dtpDu.Size = new System.Drawing.Size(99, 22);
            this.dtpDu.TabIndex = 4;
            this.dtpDu.ValueChanged += new EventHandler(this.DtpDu_ValueChanged);

            // 
            // lblAu
            // 
            this.lblAu.Anchor = AnchorStyles.Left;
            this.lblAu.AutoSize = true;
            this.lblAu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAu.Location = new System.Drawing.Point(1001, 40);
            this.lblAu.Name = "lblAu";
            this.lblAu.Size = new System.Drawing.Size(29, 20);
            this.lblAu.TabIndex = 5;
            this.lblAu.Text = "Au";

            // 
            // dtpAu
            // 
            this.dtpAu.Anchor = AnchorStyles.Left;
            this.dtpAu.Format = DateTimePickerFormat.Short;
            this.dtpAu.Location = new System.Drawing.Point(1111, 39);
            this.dtpAu.Name = "dtpAu";
            this.dtpAu.Size = new System.Drawing.Size(104, 22);
            this.dtpAu.TabIndex = 6;
            this.dtpAu.ValueChanged += new EventHandler(this.DtpAu_ValueChanged);

            // 
            // pnlStats
            // 
            this.pnlStats.Controls.Add(this.tlpStats);
            this.pnlStats.Dock = DockStyle.Fill;
            this.pnlStats.Location = new System.Drawing.Point(19, 176);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(1242, 64);
            this.pnlStats.TabIndex = 2;

            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.pnlTotalPaiements, 0, 0);
            this.tlpStats.Controls.Add(this.pnlTotalEncaisse, 1, 0);
            this.tlpStats.Controls.Add(this.pnlResteGlobal, 2, 0);
            this.tlpStats.Controls.Add(this.pnlDernierPaiement, 3, 0);
            this.tlpStats.Dock = DockStyle.Fill;
            this.tlpStats.Location = new System.Drawing.Point(0, 0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1242, 64);
            this.tlpStats.TabIndex = 0;

            // 
            // pnlTotalPaiements
            // 
            this.pnlTotalPaiements.Controls.Add(this.lblTotalPaiementsValeur);
            this.pnlTotalPaiements.Controls.Add(this.lblTotalPaiements);
            this.pnlTotalPaiements.Dock = DockStyle.Fill;
            this.pnlTotalPaiements.Location = new System.Drawing.Point(3, 3);
            this.pnlTotalPaiements.Name = "pnlTotalPaiements";
            this.pnlTotalPaiements.Padding = new Padding(12, 8, 12, 8);
            this.pnlTotalPaiements.Size = new System.Drawing.Size(304, 58);
            this.pnlTotalPaiements.TabIndex = 0;

            // 
            // lblTotalPaiementsValeur
            // 
            this.lblTotalPaiementsValeur.AutoSize = true;
            this.lblTotalPaiementsValeur.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalPaiementsValeur.Location = new System.Drawing.Point(12, 24);
            this.lblTotalPaiementsValeur.Name = "lblTotalPaiementsValeur";
            this.lblTotalPaiementsValeur.Size = new System.Drawing.Size(26, 30);
            this.lblTotalPaiementsValeur.TabIndex = 1;
            this.lblTotalPaiementsValeur.Text = "0";

            // 
            // lblTotalPaiements
            // 
            this.lblTotalPaiements.AutoSize = true;
            this.lblTotalPaiements.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalPaiements.Location = new System.Drawing.Point(12, 6);
            this.lblTotalPaiements.Name = "lblTotalPaiements";
            this.lblTotalPaiements.Size = new System.Drawing.Size(121, 20);
            this.lblTotalPaiements.TabIndex = 0;
            this.lblTotalPaiements.Text = "Total paiements";

            // 
            // pnlTotalEncaisse
            // 
            this.pnlTotalEncaisse.Controls.Add(this.lblTotalEncaisseValeur);
            this.pnlTotalEncaisse.Controls.Add(this.lblTotalEncaisse);
            this.pnlTotalEncaisse.Dock = DockStyle.Fill;
            this.pnlTotalEncaisse.Location = new System.Drawing.Point(313, 3);
            this.pnlTotalEncaisse.Name = "pnlTotalEncaisse";
            this.pnlTotalEncaisse.Padding = new Padding(12, 8, 12, 8);
            this.pnlTotalEncaisse.Size = new System.Drawing.Size(304, 58);
            this.pnlTotalEncaisse.TabIndex = 1;

            // 
            // lblTotalEncaisseValeur
            // 
            this.lblTotalEncaisseValeur.AutoSize = true;
            this.lblTotalEncaisseValeur.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalEncaisseValeur.Location = new System.Drawing.Point(12, 24);
            this.lblTotalEncaisseValeur.Name = "lblTotalEncaisseValeur";
            this.lblTotalEncaisseValeur.Size = new System.Drawing.Size(58, 30);
            this.lblTotalEncaisseValeur.TabIndex = 1;
            this.lblTotalEncaisseValeur.Text = "0,00";

            // 
            // lblTotalEncaisse
            // 
            this.lblTotalEncaisse.AutoSize = true;
            this.lblTotalEncaisse.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalEncaisse.Location = new System.Drawing.Point(12, 6);
            this.lblTotalEncaisse.Name = "lblTotalEncaisse";
            this.lblTotalEncaisse.Size = new System.Drawing.Size(106, 20);
            this.lblTotalEncaisse.TabIndex = 0;
            this.lblTotalEncaisse.Text = "Total encaissé";

            // 
            // pnlResteGlobal
            // 
            this.pnlResteGlobal.Controls.Add(this.lblResteGlobalValeur);
            this.pnlResteGlobal.Controls.Add(this.lblResteGlobal);
            this.pnlResteGlobal.Dock = DockStyle.Fill;
            this.pnlResteGlobal.Location = new System.Drawing.Point(623, 3);
            this.pnlResteGlobal.Name = "pnlResteGlobal";
            this.pnlResteGlobal.Padding = new Padding(12, 8, 12, 8);
            this.pnlResteGlobal.Size = new System.Drawing.Size(304, 58);
            this.pnlResteGlobal.TabIndex = 2;

            // 
            // lblResteGlobalValeur
            // 
            this.lblResteGlobalValeur.AutoSize = true;
            this.lblResteGlobalValeur.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblResteGlobalValeur.Location = new System.Drawing.Point(12, 24);
            this.lblResteGlobalValeur.Name = "lblResteGlobalValeur";
            this.lblResteGlobalValeur.Size = new System.Drawing.Size(58, 30);
            this.lblResteGlobalValeur.TabIndex = 1;
            this.lblResteGlobalValeur.Text = "0,00";

            // 
            // lblResteGlobal
            // 
            this.lblResteGlobal.AutoSize = true;
            this.lblResteGlobal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblResteGlobal.Location = new System.Drawing.Point(12, 6);
            this.lblResteGlobal.Name = "lblResteGlobal";
            this.lblResteGlobal.Size = new System.Drawing.Size(95, 20);
            this.lblResteGlobal.TabIndex = 0;
            this.lblResteGlobal.Text = "Reste global";

            // 
            // pnlDernierPaiement
            // 
            this.pnlDernierPaiement.Controls.Add(this.lblDernierPaiementValeur);
            this.pnlDernierPaiement.Controls.Add(this.lblDernierPaiement);
            this.pnlDernierPaiement.Dock = DockStyle.Fill;
            this.pnlDernierPaiement.Location = new System.Drawing.Point(933, 3);
            this.pnlDernierPaiement.Name = "pnlDernierPaiement";
            this.pnlDernierPaiement.Padding = new Padding(12, 8, 12, 8);
            this.pnlDernierPaiement.Size = new System.Drawing.Size(306, 58);
            this.pnlDernierPaiement.TabIndex = 3;

            // 
            // lblDernierPaiementValeur
            // 
            this.lblDernierPaiementValeur.AutoSize = true;
            this.lblDernierPaiementValeur.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDernierPaiementValeur.Location = new System.Drawing.Point(12, 24);
            this.lblDernierPaiementValeur.Name = "lblDernierPaiementValeur";
            this.lblDernierPaiementValeur.Size = new System.Drawing.Size(22, 30);
            this.lblDernierPaiementValeur.TabIndex = 1;
            this.lblDernierPaiementValeur.Text = "-";

            // 
            // lblDernierPaiement
            // 
            this.lblDernierPaiement.AutoSize = true;
            this.lblDernierPaiement.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDernierPaiement.Location = new System.Drawing.Point(12, 6);
            this.lblDernierPaiement.Name = "lblDernierPaiement";
            this.lblDernierPaiement.Size = new System.Drawing.Size(131, 20);
            this.lblDernierPaiement.TabIndex = 0;
            this.lblDernierPaiement.Text = "Dernier paiement";

            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.dgvPaiements);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new System.Drawing.Point(19, 246);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new System.Drawing.Size(1242, 298);
            this.pnlGridHost.TabIndex = 3;

            // 
            // dgvPaiements
            // 
            this.dgvPaiements.AllowUserToAddRows = false;
            this.dgvPaiements.AllowUserToDeleteRows = false;
            this.dgvPaiements.AllowUserToResizeRows = false;
            this.dgvPaiements.ColumnHeadersHeight = 29;
            this.dgvPaiements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPaiements.Columns.AddRange(new DataGridViewColumn[] {
                this.colDatePaiement,
                this.colPatientNom,
                this.colTypeDeSoins,
                this.colDateActe,
                this.colMontant,
                this.colModePaiement,
                this.colUtilisateurNom,
                this.colResteApresPaiement,
                this.colPatientCin});
            this.dgvPaiements.Dock = DockStyle.Fill;
            this.dgvPaiements.Location = new System.Drawing.Point(1, 1);
            this.dgvPaiements.MultiSelect = false;
            this.dgvPaiements.Name = "dgvPaiements";
            this.dgvPaiements.ReadOnly = true;
            this.dgvPaiements.RowHeadersVisible = false;
            this.dgvPaiements.RowHeadersWidth = 51;
            this.dgvPaiements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaiements.Size = new System.Drawing.Size(1240, 296);
            this.dgvPaiements.TabIndex = 0;
            this.dgvPaiements.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvPaiements_CellDoubleClick);
            this.dgvPaiements.SelectionChanged += new EventHandler(this.DgvPaiements_SelectionChanged);

            // 
            // colDatePaiement
            // 
            this.colDatePaiement.DataPropertyName = "DatePaiement";
            this.colDatePaiement.HeaderText = "Date paiement";
            this.colDatePaiement.MinimumWidth = 6;
            this.colDatePaiement.Name = "colDatePaiement";
            this.colDatePaiement.ReadOnly = true;
            this.colDatePaiement.Width = 105;

            // 
            // colPatientNom
            // 
            this.colPatientNom.DataPropertyName = "PatientNom";
            this.colPatientNom.HeaderText = "Patient";
            this.colPatientNom.MinimumWidth = 6;
            this.colPatientNom.Name = "colPatientNom";
            this.colPatientNom.ReadOnly = true;
            this.colPatientNom.Width = 220;

            // 
            // colTypeDeSoins
            // 
            this.colTypeDeSoins.DataPropertyName = "TypeDeSoins";
            this.colTypeDeSoins.HeaderText = "Type de soins";
            this.colTypeDeSoins.MinimumWidth = 6;
            this.colTypeDeSoins.Name = "colTypeDeSoins";
            this.colTypeDeSoins.ReadOnly = true;
            this.colTypeDeSoins.Width = 180;

            // 
            // colDateActe
            // 
            this.colDateActe.DataPropertyName = "DateActe";
            this.colDateActe.HeaderText = "Date acte";
            this.colDateActe.MinimumWidth = 6;
            this.colDateActe.Name = "colDateActe";
            this.colDateActe.ReadOnly = true;
            this.colDateActe.Width = 105;

            // 
            // colMontant
            // 
            this.colMontant.DataPropertyName = "Montant";
            this.colMontant.HeaderText = "Montant";
            this.colMontant.MinimumWidth = 6;
            this.colMontant.Name = "colMontant";
            this.colMontant.ReadOnly = true;
            this.colMontant.Width = 110;

            // 
            // colModePaiement
            // 
            this.colModePaiement.DataPropertyName = "ModePaiementTexte";
            this.colModePaiement.HeaderText = "Mode";
            this.colModePaiement.MinimumWidth = 6;
            this.colModePaiement.Name = "colModePaiement";
            this.colModePaiement.ReadOnly = true;
            this.colModePaiement.Width = 110;

            // 
            // colUtilisateurNom
            // 
            this.colUtilisateurNom.DataPropertyName = "UtilisateurNom";
            this.colUtilisateurNom.HeaderText = "Encaissé par";
            this.colUtilisateurNom.MinimumWidth = 6;
            this.colUtilisateurNom.Name = "colUtilisateurNom";
            this.colUtilisateurNom.ReadOnly = true;
            this.colUtilisateurNom.Width = 140;

            // 
            // colResteApresPaiement
            // 
            this.colResteApresPaiement.DataPropertyName = "ResteApresPaiement";
            this.colResteApresPaiement.HeaderText = "Reste acte";
            this.colResteApresPaiement.MinimumWidth = 6;
            this.colResteApresPaiement.Name = "colResteApresPaiement";
            this.colResteApresPaiement.ReadOnly = true;
            this.colResteApresPaiement.Width = 110;

            // 
            // colPatientCin
            // 
            this.colPatientCin.DataPropertyName = "PatientCin";
            this.colPatientCin.HeaderText = "CIN";
            this.colPatientCin.MinimumWidth = 6;
            this.colPatientCin.Name = "colPatientCin";
            this.colPatientCin.ReadOnly = true;
            this.colPatientCin.Width = 120;

            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(19, 550);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1242, 42);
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
            this.tlpFooter.Location = new System.Drawing.Point(0, 0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(1242, 42);
            this.tlpFooter.TabIndex = 0;

            // 
            // panelPagination
            // 
            this.panelPagination.Controls.Add(this.btnSuivant);
            this.panelPagination.Controls.Add(this.btnPrecedent);
            this.panelPagination.Controls.Add(this.lblStatut);
            this.panelPagination.Dock = DockStyle.Fill;
            this.panelPagination.Location = new System.Drawing.Point(3, 3);
            this.panelPagination.Name = "panelPagination";
            this.panelPagination.Size = new System.Drawing.Size(677, 36);
            this.panelPagination.TabIndex = 0;

            // 
            // btnSuivant
            // 
            this.btnSuivant.Location = new System.Drawing.Point(121, 3);
            this.btnSuivant.Name = "btnSuivant";
            this.btnSuivant.Size = new System.Drawing.Size(95, 26);
            this.btnSuivant.TabIndex = 2;
            this.btnSuivant.Text = "Suivant";
            this.btnSuivant.UseVisualStyleBackColor = true;
            this.btnSuivant.Click += new EventHandler(this.BtnSuivant_Click);

            // 
            // btnPrecedent
            // 
            this.btnPrecedent.Location = new System.Drawing.Point(20, 3);
            this.btnPrecedent.Name = "btnPrecedent";
            this.btnPrecedent.Size = new System.Drawing.Size(95, 26);
            this.btnPrecedent.TabIndex = 1;
            this.btnPrecedent.Text = "Précédent";
            this.btnPrecedent.UseVisualStyleBackColor = true;
            this.btnPrecedent.Click += new EventHandler(this.BtnPrecedent_Click);

            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Location = new System.Drawing.Point(236, 8);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(119, 16);
            this.lblStatut.TabIndex = 0;
            this.lblStatut.Text = "Page 1 - 0 à 0 sur 0";

            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnAjouter);
            this.flpActions.Dock = DockStyle.Fill;
            this.flpActions.FlowDirection = FlowDirection.RightToLeft;
            this.flpActions.Location = new System.Drawing.Point(686, 3);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(553, 36);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;

            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new System.Drawing.Point(343, 3);
            this.btnAjouter.Margin = new Padding(0, 3, 8, 3);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(202, 28);
            this.btnAjouter.TabIndex = 0;
            this.btnAjouter.Text = "Nouveau paiement";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new EventHandler(this.BtnAjouter_Click);

            // 
            // PaiementListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(1080, 544);
            this.Name = "PaiementListForm";
            this.Text = "Historique des paiements";
            this.Load += new EventHandler(this.PaiementListForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalPaiements.ResumeLayout(false);
            this.pnlTotalPaiements.PerformLayout();
            this.pnlTotalEncaisse.ResumeLayout(false);
            this.pnlTotalEncaisse.PerformLayout();
            this.pnlResteGlobal.ResumeLayout(false);
            this.pnlResteGlobal.PerformLayout();
            this.pnlDernierPaiement.ResumeLayout(false);
            this.pnlDernierPaiement.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaiements)).EndInit();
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