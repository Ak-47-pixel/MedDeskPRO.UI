using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class PatientListForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel tlpRoot;

        private Panel pnlHeader;
        private Label lblSousTitre;
        private Label lblTitre;

        private Panel pnlFiltres;
        private TableLayoutPanel tlpFiltres;
        private Label lblRecherche;
        private TextBox txtRecherche;

        private Panel pnlStats;
        private TableLayoutPanel tlpStats;
        private Panel pnlTotalPatients;
        private Label lblTotalPatientsValeur;
        private Label lblTotalPatients;
        private Panel pnlPatientsAvecTelephone;
        private Label lblPatientsAvecTelephoneValeur;
        private Label lblPatientsAvecTelephone;
        private Panel pnlPatientsAvecCin;
        private Label lblPatientsAvecCinValeur;
        private Label lblPatientsAvecCin;
        private Panel pnlAgeMoyen;
        private Label lblAgeMoyenValeur;
        private Label lblAgeMoyen;

        private Panel pnlGridHost;
        private DataGridView patientsGrid;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Label lblPageInfo;
        private Button btnPrev;
        private Button btnNext;
        private FlowLayoutPanel flpActions;
        private Button btnAjouter;
        private Button btnSupprimer;
        private Button btnFacturation;

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNomComplet;
        private DataGridViewTextBoxColumn colDateNaissance;
        private DataGridViewTextBoxColumn colCin;
        private DataGridViewTextBoxColumn colTelephone;
        private DataGridViewTextBoxColumn colAge;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();

            this.tlpRoot = new TableLayoutPanel();
            this.pnlHeader = new Panel();
            this.lblSousTitre = new Label();
            this.lblTitre = new Label();
            this.pnlFiltres = new Panel();
            this.tlpFiltres = new TableLayoutPanel();
            this.lblRecherche = new Label();
            this.txtRecherche = new TextBox();
            this.pnlStats = new Panel();
            this.tlpStats = new TableLayoutPanel();
            this.pnlTotalPatients = new Panel();
            this.lblTotalPatientsValeur = new Label();
            this.lblTotalPatients = new Label();
            this.pnlPatientsAvecTelephone = new Panel();
            this.lblPatientsAvecTelephoneValeur = new Label();
            this.lblPatientsAvecTelephone = new Label();
            this.pnlPatientsAvecCin = new Panel();
            this.lblPatientsAvecCinValeur = new Label();
            this.lblPatientsAvecCin = new Label();
            this.pnlAgeMoyen = new Panel();
            this.lblAgeMoyenValeur = new Label();
            this.lblAgeMoyen = new Label();
            this.pnlGridHost = new Panel();
            this.patientsGrid = new DataGridView();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.panelPagination = new Panel();
            this.btnNext = new Button();
            this.btnPrev = new Button();
            this.lblPageInfo = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnFacturation = new Button();
            this.btnSupprimer = new Button();
            this.btnAjouter = new Button();
            this.colId = new DataGridViewTextBoxColumn();
            this.colNomComplet = new DataGridViewTextBoxColumn();
            this.colDateNaissance = new DataGridViewTextBoxColumn();
            this.colCin = new DataGridViewTextBoxColumn();
            this.colTelephone = new DataGridViewTextBoxColumn();
            this.colAge = new DataGridViewTextBoxColumn();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalPatients.SuspendLayout();
            this.pnlPatientsAvecTelephone.SuspendLayout();
            this.pnlPatientsAvecCin.SuspendLayout();
            this.pnlAgeMoyen.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((ISupportInitialize)(this.patientsGrid)).BeginInit();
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
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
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
            this.lblSousTitre.Location = new Point(2, 32);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new Size(424, 20);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Recherchez, consultez et gérez les dossiers patients du cabinet.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Location = new Point(0, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new Size(255, 35);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Gestion des patients";

            // 
            // pnlFiltres
            // 
            this.pnlFiltres.Controls.Add(this.tlpFiltres);
            this.pnlFiltres.Dock = DockStyle.Fill;
            this.pnlFiltres.Location = new Point(19, 77);
            this.pnlFiltres.Name = "pnlFiltres";
            this.pnlFiltres.Padding = new Padding(12, 10, 12, 10);
            this.pnlFiltres.Size = new Size(1242, 66);
            this.pnlFiltres.TabIndex = 1;

            // 
            // tlpFiltres
            // 
            this.tlpFiltres.ColumnCount = 2;
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpFiltres.Controls.Add(this.lblRecherche, 0, 0);
            this.tlpFiltres.Controls.Add(this.txtRecherche, 1, 0);
            this.tlpFiltres.Dock = DockStyle.Fill;
            this.tlpFiltres.Location = new Point(12, 10);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.RowCount = 1;
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpFiltres.Size = new Size(1218, 46);
            this.tlpFiltres.TabIndex = 0;

            // 
            // lblRecherche
            // 
            this.lblRecherche.Anchor = AnchorStyles.Left;
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Location = new Point(3, 13);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new Size(81, 20);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Recherche";

            // 
            // txtRecherche
            // 
            this.txtRecherche.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtRecherche.Location = new Point(113, 12);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new Size(1102, 22);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new EventHandler(this.txtRecherche_TextChanged);

            // 
            // pnlStats
            // 
            this.pnlStats.Controls.Add(this.tlpStats);
            this.pnlStats.Dock = DockStyle.Fill;
            this.pnlStats.Location = new Point(19, 149);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new Size(1242, 64);
            this.pnlStats.TabIndex = 2;

            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 5;
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 22F));
            this.tlpStats.Controls.Add(this.pnlTotalPatients, 0, 0);
            this.tlpStats.Controls.Add(this.pnlPatientsAvecTelephone, 1, 0);
            this.tlpStats.Controls.Add(this.pnlPatientsAvecCin, 2, 0);
            this.tlpStats.Controls.Add(this.pnlAgeMoyen, 3, 0);
            this.tlpStats.Dock = DockStyle.Fill;
            this.tlpStats.Location = new Point(0, 0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpStats.Size = new Size(1242, 64);
            this.tlpStats.TabIndex = 0;

            // 
            // pnlTotalPatients
            // 
            this.pnlTotalPatients.Controls.Add(this.lblTotalPatientsValeur);
            this.pnlTotalPatients.Controls.Add(this.lblTotalPatients);
            this.pnlTotalPatients.Dock = DockStyle.Fill;
            this.pnlTotalPatients.Location = new Point(3, 3);
            this.pnlTotalPatients.Name = "pnlTotalPatients";
            this.pnlTotalPatients.Padding = new Padding(12, 8, 12, 8);
            this.pnlTotalPatients.Size = new Size(299, 58);
            this.pnlTotalPatients.TabIndex = 0;

            // 
            // lblTotalPatientsValeur
            // 
            this.lblTotalPatientsValeur.AutoSize = true;
            this.lblTotalPatientsValeur.Location = new Point(12, 24);
            this.lblTotalPatientsValeur.Name = "lblTotalPatientsValeur";
            this.lblTotalPatientsValeur.Size = new Size(26, 30);
            this.lblTotalPatientsValeur.TabIndex = 1;
            this.lblTotalPatientsValeur.Text = "0";

            // 
            // lblTotalPatients
            // 
            this.lblTotalPatients.AutoSize = true;
            this.lblTotalPatients.Location = new Point(12, 6);
            this.lblTotalPatients.Name = "lblTotalPatients";
            this.lblTotalPatients.Size = new Size(105, 20);
            this.lblTotalPatients.TabIndex = 0;
            this.lblTotalPatients.Text = "Total patients";

            // 
            // pnlPatientsAvecTelephone
            // 
            this.pnlPatientsAvecTelephone.Controls.Add(this.lblPatientsAvecTelephoneValeur);
            this.pnlPatientsAvecTelephone.Controls.Add(this.lblPatientsAvecTelephone);
            this.pnlPatientsAvecTelephone.Dock = DockStyle.Fill;
            this.pnlPatientsAvecTelephone.Location = new Point(308, 3);
            this.pnlPatientsAvecTelephone.Name = "pnlPatientsAvecTelephone";
            this.pnlPatientsAvecTelephone.Padding = new Padding(12, 8, 12, 8);
            this.pnlPatientsAvecTelephone.Size = new Size(299, 58);
            this.pnlPatientsAvecTelephone.TabIndex = 1;

            // 
            // lblPatientsAvecTelephoneValeur
            // 
            this.lblPatientsAvecTelephoneValeur.AutoSize = true;
            this.lblPatientsAvecTelephoneValeur.Location = new Point(12, 24);
            this.lblPatientsAvecTelephoneValeur.Name = "lblPatientsAvecTelephoneValeur";
            this.lblPatientsAvecTelephoneValeur.Size = new Size(26, 30);
            this.lblPatientsAvecTelephoneValeur.TabIndex = 1;
            this.lblPatientsAvecTelephoneValeur.Text = "0";

            // 
            // lblPatientsAvecTelephone
            // 
            this.lblPatientsAvecTelephone.AutoSize = true;
            this.lblPatientsAvecTelephone.Location = new Point(12, 6);
            this.lblPatientsAvecTelephone.Name = "lblPatientsAvecTelephone";
            this.lblPatientsAvecTelephone.Size = new Size(117, 20);
            this.lblPatientsAvecTelephone.TabIndex = 0;
            this.lblPatientsAvecTelephone.Text = "Avec téléphone";

            // 
            // pnlPatientsAvecCin
            // 
            this.pnlPatientsAvecCin.Controls.Add(this.lblPatientsAvecCinValeur);
            this.pnlPatientsAvecCin.Controls.Add(this.lblPatientsAvecCin);
            this.pnlPatientsAvecCin.Dock = DockStyle.Fill;
            this.pnlPatientsAvecCin.Location = new Point(613, 3);
            this.pnlPatientsAvecCin.Name = "pnlPatientsAvecCin";
            this.pnlPatientsAvecCin.Padding = new Padding(12, 8, 12, 8);
            this.pnlPatientsAvecCin.Size = new Size(299, 58);
            this.pnlPatientsAvecCin.TabIndex = 2;

            // 
            // lblPatientsAvecCinValeur
            // 
            this.lblPatientsAvecCinValeur.AutoSize = true;
            this.lblPatientsAvecCinValeur.Location = new Point(12, 24);
            this.lblPatientsAvecCinValeur.Name = "lblPatientsAvecCinValeur";
            this.lblPatientsAvecCinValeur.Size = new Size(26, 30);
            this.lblPatientsAvecCinValeur.TabIndex = 1;
            this.lblPatientsAvecCinValeur.Text = "0";

            // 
            // lblPatientsAvecCin
            // 
            this.lblPatientsAvecCin.AutoSize = true;
            this.lblPatientsAvecCin.Location = new Point(12, 6);
            this.lblPatientsAvecCin.Name = "lblPatientsAvecCin";
            this.lblPatientsAvecCin.Size = new Size(73, 20);
            this.lblPatientsAvecCin.TabIndex = 0;
            this.lblPatientsAvecCin.Text = "Avec CIN";

            // 
            // pnlAgeMoyen
            // 
            this.pnlAgeMoyen.Controls.Add(this.lblAgeMoyenValeur);
            this.pnlAgeMoyen.Controls.Add(this.lblAgeMoyen);
            this.pnlAgeMoyen.Dock = DockStyle.Fill;
            this.pnlAgeMoyen.Location = new Point(918, 3);
            this.pnlAgeMoyen.Name = "pnlAgeMoyen";
            this.pnlAgeMoyen.Padding = new Padding(12, 8, 12, 8);
            this.pnlAgeMoyen.Size = new Size(299, 58);
            this.pnlAgeMoyen.TabIndex = 3;

            // 
            // lblAgeMoyenValeur
            // 
            this.lblAgeMoyenValeur.AutoSize = true;
            this.lblAgeMoyenValeur.Location = new Point(12, 24);
            this.lblAgeMoyenValeur.Name = "lblAgeMoyenValeur";
            this.lblAgeMoyenValeur.Size = new Size(26, 30);
            this.lblAgeMoyenValeur.TabIndex = 1;
            this.lblAgeMoyenValeur.Text = "0";

            // 
            // lblAgeMoyen
            // 
            this.lblAgeMoyen.AutoSize = true;
            this.lblAgeMoyen.Location = new Point(12, 6);
            this.lblAgeMoyen.Name = "lblAgeMoyen";
            this.lblAgeMoyen.Size = new Size(89, 20);
            this.lblAgeMoyen.TabIndex = 0;
            this.lblAgeMoyen.Text = "Âge moyen";

            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.patientsGrid);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new Point(19, 219);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new Size(1242, 325);
            this.pnlGridHost.TabIndex = 3;

            // 
            // patientsGrid
            // 
            this.patientsGrid.AllowUserToAddRows = false;
            this.patientsGrid.AllowUserToDeleteRows = false;
            this.patientsGrid.AllowUserToResizeRows = false;
            this.patientsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.patientsGrid.Columns.AddRange(new DataGridViewColumn[] {
                this.colId,
                this.colNomComplet,
                this.colDateNaissance,
                this.colCin,
                this.colTelephone,
                this.colAge});
            this.patientsGrid.Dock = DockStyle.Fill;
            this.patientsGrid.Location = new Point(1, 1);
            this.patientsGrid.MultiSelect = false;
            this.patientsGrid.Name = "patientsGrid";
            this.patientsGrid.ReadOnly = true;
            this.patientsGrid.RowHeadersVisible = false;
            this.patientsGrid.RowHeadersWidth = 51;
            this.patientsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.patientsGrid.Size = new Size(1240, 323);
            this.patientsGrid.TabIndex = 0;
            this.patientsGrid.CellDoubleClick += new DataGridViewCellEventHandler(this.patientsGrid_CellDoubleClick);
            this.patientsGrid.SelectionChanged += new EventHandler(this.patientsGrid_SelectionChanged);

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
            // colNomComplet
            // 
            this.colNomComplet.DataPropertyName = "NomComplet";
            this.colNomComplet.HeaderText = "Patient";
            this.colNomComplet.MinimumWidth = 220;
            this.colNomComplet.Name = "colNomComplet";
            this.colNomComplet.ReadOnly = true;
            this.colNomComplet.Width = 300;

            // 
            // colDateNaissance
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Format = "dd/MM/yyyy";
            this.colDateNaissance.DefaultCellStyle = dataGridViewCellStyle1;
            this.colDateNaissance.HeaderText = "Naissance";
            this.colDateNaissance.MinimumWidth = 95;
            this.colDateNaissance.Name = "colDateNaissance";
            this.colDateNaissance.ReadOnly = true;
            this.colDateNaissance.Width = 110;

            // 
            // colCin
            // 
            this.colCin.DataPropertyName = "Cin";
            this.colCin.HeaderText = "CIN";
            this.colCin.MinimumWidth = 100;
            this.colCin.Name = "colCin";
            this.colCin.ReadOnly = true;
            this.colCin.Width = 120;

            // 
            // colTelephone
            // 
            this.colTelephone.DataPropertyName = "Telephone";
            this.colTelephone.HeaderText = "Téléphone";
            this.colTelephone.MinimumWidth = 120;
            this.colTelephone.Name = "colTelephone";
            this.colTelephone.ReadOnly = true;
            this.colTelephone.Width = 140;

            // 
            // colAge
            // 
            this.colAge.DataPropertyName = "Age";
            this.colAge.HeaderText = "Âge";
            this.colAge.MinimumWidth = 100;
            this.colAge.Name = "colAge";
            this.colAge.ReadOnly = true;
            this.colAge.Width = 120;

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
            this.flpActions.Controls.Add(this.btnFacturation);
            this.flpActions.Controls.Add(this.btnSupprimer);
            this.flpActions.Controls.Add(this.btnAjouter);
            this.flpActions.Dock = DockStyle.Fill;
            this.flpActions.FlowDirection = FlowDirection.RightToLeft;
            this.flpActions.Location = new Point(686, 3);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new Size(553, 36);
            this.flpActions.TabIndex = 1;

            // 
            // btnFacturation
            // 
            this.btnFacturation.Location = new Point(411, 3);
            this.btnFacturation.Margin = new Padding(0, 3, 8, 3);
            this.btnFacturation.Name = "btnFacturation";
            this.btnFacturation.Size = new Size(134, 26);
            this.btnFacturation.TabIndex = 0;
            this.btnFacturation.Text = "Facturation";
            this.btnFacturation.UseVisualStyleBackColor = true;
            this.btnFacturation.Click += new EventHandler(this.btnFacturation_Click);

            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new Point(293, 3);
            this.btnSupprimer.Margin = new Padding(0, 3, 8, 3);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new Size(110, 26);
            this.btnSupprimer.TabIndex = 1;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new EventHandler(this.btnSupprimer_Click);

            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new Point(105, 3);
            this.btnAjouter.Margin = new Padding(0, 3, 8, 3);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new Size(180, 26);
            this.btnAjouter.TabIndex = 2;
            this.btnAjouter.Text = "Nouveau patient";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new EventHandler(this.btnAjouter_Click);

            // 
            // PatientListForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new Size(1080, 544);
            this.Name = "PatientListForm";
            this.Text = "Patients";
            this.Load += new EventHandler(this.PatientListForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalPatients.ResumeLayout(false);
            this.pnlTotalPatients.PerformLayout();
            this.pnlPatientsAvecTelephone.ResumeLayout(false);
            this.pnlPatientsAvecTelephone.PerformLayout();
            this.pnlPatientsAvecCin.ResumeLayout(false);
            this.pnlPatientsAvecCin.PerformLayout();
            this.pnlAgeMoyen.ResumeLayout(false);
            this.pnlAgeMoyen.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)(this.patientsGrid)).EndInit();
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