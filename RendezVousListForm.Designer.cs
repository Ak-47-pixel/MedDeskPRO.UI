using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class RendezVousListForm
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
        private Panel pnlTotalRdv;
        private Label lblTotalRdvValeur;
        private Label lblTotalRdvLabel;
        private Panel pnlRealises;
        private Label lblRealisesValeur;
        private Label lblRealisesLabel;
        private Panel pnlAnnules;
        private Label lblAnnulesValeur;
        private Label lblAnnulesLabel;
        private Panel pnlDistincts;
        private Label lblPatientsDistinctsValeur;
        private Label lblPatientsDistinctsLabel;

        private Panel pnlGridHost;
        private DataGridView dgvRendezVous;

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colHeure;
        private DataGridViewTextBoxColumn colPatient;
        private DataGridViewTextBoxColumn colTelephone;
        private DataGridViewTextBoxColumn colMotif;
        private DataGridViewTextBoxColumn colStatut;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Button btnPrev;
        private Button btnNext;
        private Label lblPageInfo;
        private FlowLayoutPanel flpActions;
        private Button btnAdd;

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
            this.pnlTotalRdv = new Panel();
            this.lblTotalRdvValeur = new Label();
            this.lblTotalRdvLabel = new Label();
            this.pnlRealises = new Panel();
            this.lblRealisesValeur = new Label();
            this.lblRealisesLabel = new Label();
            this.pnlAnnules = new Panel();
            this.lblAnnulesValeur = new Label();
            this.lblAnnulesLabel = new Label();
            this.pnlDistincts = new Panel();
            this.lblPatientsDistinctsValeur = new Label();
            this.lblPatientsDistinctsLabel = new Label();
            this.pnlGridHost = new Panel();
            this.dgvRendezVous = new DataGridView();
            this.colId = new DataGridViewTextBoxColumn();
            this.colDate = new DataGridViewTextBoxColumn();
            this.colHeure = new DataGridViewTextBoxColumn();
            this.colPatient = new DataGridViewTextBoxColumn();
            this.colTelephone = new DataGridViewTextBoxColumn();
            this.colMotif = new DataGridViewTextBoxColumn();
            this.colStatut = new DataGridViewTextBoxColumn();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.panelPagination = new Panel();
            this.btnPrev = new Button();
            this.btnNext = new Button();
            this.lblPageInfo = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnAdd = new Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalRdv.SuspendLayout();
            this.pnlRealises.SuspendLayout();
            this.pnlAnnules.SuspendLayout();
            this.pnlDistincts.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((ISupportInitialize)(this.dgvRendezVous)).BeginInit();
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
            this.lblSousTitre.Size = new Size(315, 20);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Consultez et gérez les rendez-vous du cabinet.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblTitre.Location = new Point(0, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new Size(304, 35);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Agenda des rendez-vous";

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
            this.txtRecherche.TextChanged += new EventHandler(this.TxtRecherche_TextChanged);

            // 
            // chkFiltrerParDate
            // 
            this.chkFiltrerParDate.Anchor = AnchorStyles.Left;
            this.chkFiltrerParDate.AutoSize = true;
            this.chkFiltrerParDate.CheckAlign = ContentAlignment.MiddleRight;
            this.chkFiltrerParDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.chkFiltrerParDate.Location = new Point(3, 38);
            this.chkFiltrerParDate.Name = "chkFiltrerParDate";
            this.chkFiltrerParDate.Size = new Size(104, 24);
            this.chkFiltrerParDate.TabIndex = 2;
            this.chkFiltrerParDate.Text = "Filtrer par date";
            this.chkFiltrerParDate.UseVisualStyleBackColor = true;
            this.chkFiltrerParDate.CheckedChanged += new EventHandler(this.ChkFiltrerParDate_CheckedChanged);

            // 
            // dtpDu
            // 
            this.dtpDu.Anchor = AnchorStyles.Left;
            this.dtpDu.Format = DateTimePickerFormat.Short;
            this.dtpDu.Location = new Point(896, 39);
            this.dtpDu.Name = "dtpDu";
            this.dtpDu.Size = new Size(99, 22);
            this.dtpDu.TabIndex = 3;
            this.dtpDu.ValueChanged += new EventHandler(this.DtpDu_ValueChanged);

            // 
            // lblAu
            // 
            this.lblAu.Anchor = AnchorStyles.Left;
            this.lblAu.AutoSize = true;
            this.lblAu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAu.Location = new Point(1001, 40);
            this.lblAu.Name = "lblAu";
            this.lblAu.Size = new Size(29, 20);
            this.lblAu.TabIndex = 4;
            this.lblAu.Text = "Au";

            // 
            // dtpAu
            // 
            this.dtpAu.Anchor = AnchorStyles.Left;
            this.dtpAu.Format = DateTimePickerFormat.Short;
            this.dtpAu.Location = new Point(1111, 39);
            this.dtpAu.Name = "dtpAu";
            this.dtpAu.Size = new Size(104, 22);
            this.dtpAu.TabIndex = 5;
            this.dtpAu.ValueChanged += new EventHandler(this.DtpAu_ValueChanged);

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
            this.tlpStats.Controls.Add(this.pnlTotalRdv, 0, 0);
            this.tlpStats.Controls.Add(this.pnlRealises, 1, 0);
            this.tlpStats.Controls.Add(this.pnlAnnules, 2, 0);
            this.tlpStats.Controls.Add(this.pnlDistincts, 3, 0);
            this.tlpStats.Dock = DockStyle.Fill;
            this.tlpStats.Location = new Point(0, 0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpStats.Size = new Size(1242, 64);
            this.tlpStats.TabIndex = 0;

            // 
            // pnlTotalRdv
            // 
            this.pnlTotalRdv.Controls.Add(this.lblTotalRdvValeur);
            this.pnlTotalRdv.Controls.Add(this.lblTotalRdvLabel);
            this.pnlTotalRdv.Dock = DockStyle.Fill;
            this.pnlTotalRdv.Location = new Point(3, 3);
            this.pnlTotalRdv.Name = "pnlTotalRdv";
            this.pnlTotalRdv.Padding = new Padding(12, 8, 12, 8);
            this.pnlTotalRdv.Size = new Size(304, 58);
            this.pnlTotalRdv.TabIndex = 0;

            // 
            // lblTotalRdvValeur
            // 
            this.lblTotalRdvValeur.AutoSize = true;
            this.lblTotalRdvValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTotalRdvValeur.Location = new Point(12, 24);
            this.lblTotalRdvValeur.Name = "lblTotalRdvValeur";
            this.lblTotalRdvValeur.Size = new Size(26, 30);
            this.lblTotalRdvValeur.TabIndex = 1;
            this.lblTotalRdvValeur.Text = "0";

            // 
            // lblTotalRdvLabel
            // 
            this.lblTotalRdvLabel.AutoSize = true;
            this.lblTotalRdvLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTotalRdvLabel.Location = new Point(12, 6);
            this.lblTotalRdvLabel.Name = "lblTotalRdvLabel";
            this.lblTotalRdvLabel.Size = new Size(79, 20);
            this.lblTotalRdvLabel.TabIndex = 0;
            this.lblTotalRdvLabel.Text = "Total RDV";

            // 
            // pnlRealises
            // 
            this.pnlRealises.Controls.Add(this.lblRealisesValeur);
            this.pnlRealises.Controls.Add(this.lblRealisesLabel);
            this.pnlRealises.Dock = DockStyle.Fill;
            this.pnlRealises.Location = new Point(313, 3);
            this.pnlRealises.Name = "pnlRealises";
            this.pnlRealises.Padding = new Padding(12, 8, 12, 8);
            this.pnlRealises.Size = new Size(304, 58);
            this.pnlRealises.TabIndex = 1;

            // 
            // lblRealisesValeur
            // 
            this.lblRealisesValeur.AutoSize = true;
            this.lblRealisesValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblRealisesValeur.Location = new Point(12, 24);
            this.lblRealisesValeur.Name = "lblRealisesValeur";
            this.lblRealisesValeur.Size = new Size(26, 30);
            this.lblRealisesValeur.TabIndex = 1;
            this.lblRealisesValeur.Text = "0";

            // 
            // lblRealisesLabel
            // 
            this.lblRealisesLabel.AutoSize = true;
            this.lblRealisesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblRealisesLabel.Location = new Point(12, 6);
            this.lblRealisesLabel.Name = "lblRealisesLabel";
            this.lblRealisesLabel.Size = new Size(65, 20);
            this.lblRealisesLabel.TabIndex = 0;
            this.lblRealisesLabel.Text = "Réalisés";

            // 
            // pnlAnnules
            // 
            this.pnlAnnules.Controls.Add(this.lblAnnulesValeur);
            this.pnlAnnules.Controls.Add(this.lblAnnulesLabel);
            this.pnlAnnules.Dock = DockStyle.Fill;
            this.pnlAnnules.Location = new Point(623, 3);
            this.pnlAnnules.Name = "pnlAnnules";
            this.pnlAnnules.Padding = new Padding(12, 8, 12, 8);
            this.pnlAnnules.Size = new Size(304, 58);
            this.pnlAnnules.TabIndex = 2;

            // 
            // lblAnnulesValeur
            // 
            this.lblAnnulesValeur.AutoSize = true;
            this.lblAnnulesValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblAnnulesValeur.Location = new Point(12, 24);
            this.lblAnnulesValeur.Name = "lblAnnulesValeur";
            this.lblAnnulesValeur.Size = new Size(26, 30);
            this.lblAnnulesValeur.TabIndex = 1;
            this.lblAnnulesValeur.Text = "0";

            // 
            // lblAnnulesLabel
            // 
            this.lblAnnulesLabel.AutoSize = true;
            this.lblAnnulesLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblAnnulesLabel.Location = new Point(12, 6);
            this.lblAnnulesLabel.Name = "lblAnnulesLabel";
            this.lblAnnulesLabel.Size = new Size(66, 20);
            this.lblAnnulesLabel.TabIndex = 0;
            this.lblAnnulesLabel.Text = "Annulés";

            // 
            // pnlDistincts
            // 
            this.pnlDistincts.Controls.Add(this.lblPatientsDistinctsValeur);
            this.pnlDistincts.Controls.Add(this.lblPatientsDistinctsLabel);
            this.pnlDistincts.Dock = DockStyle.Fill;
            this.pnlDistincts.Location = new Point(933, 3);
            this.pnlDistincts.Name = "pnlDistincts";
            this.pnlDistincts.Padding = new Padding(12, 8, 12, 8);
            this.pnlDistincts.Size = new Size(306, 58);
            this.pnlDistincts.TabIndex = 3;

            // 
            // lblPatientsDistinctsValeur
            // 
            this.lblPatientsDistinctsValeur.AutoSize = true;
            this.lblPatientsDistinctsValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblPatientsDistinctsValeur.Location = new Point(12, 24);
            this.lblPatientsDistinctsValeur.Name = "lblPatientsDistinctsValeur";
            this.lblPatientsDistinctsValeur.Size = new Size(26, 30);
            this.lblPatientsDistinctsValeur.TabIndex = 1;
            this.lblPatientsDistinctsValeur.Text = "0";

            // 
            // lblPatientsDistinctsLabel
            // 
            this.lblPatientsDistinctsLabel.AutoSize = true;
            this.lblPatientsDistinctsLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblPatientsDistinctsLabel.Location = new Point(12, 6);
            this.lblPatientsDistinctsLabel.Name = "lblPatientsDistinctsLabel";
            this.lblPatientsDistinctsLabel.Size = new Size(89, 20);
            this.lblPatientsDistinctsLabel.TabIndex = 0;
            this.lblPatientsDistinctsLabel.Text = "Sur période";

            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.dgvRendezVous);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new Point(19, 246);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new Size(1242, 298);
            this.pnlGridHost.TabIndex = 3;

            // 
            // dgvRendezVous
            // 
            this.dgvRendezVous.AllowUserToAddRows = false;
            this.dgvRendezVous.AllowUserToDeleteRows = false;
            this.dgvRendezVous.AllowUserToResizeRows = false;
            this.dgvRendezVous.ColumnHeadersHeight = 29;
            this.dgvRendezVous.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRendezVous.Columns.AddRange(new DataGridViewColumn[] {
                this.colId,
                this.colDate,
                this.colHeure,
                this.colPatient,
                this.colTelephone,
                this.colMotif,
                this.colStatut});
            this.dgvRendezVous.Dock = DockStyle.Fill;
            this.dgvRendezVous.Location = new Point(1, 1);
            this.dgvRendezVous.MultiSelect = false;
            this.dgvRendezVous.Name = "dgvRendezVous";
            this.dgvRendezVous.ReadOnly = true;
            this.dgvRendezVous.RowHeadersVisible = false;
            this.dgvRendezVous.RowHeadersWidth = 51;
            this.dgvRendezVous.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRendezVous.Size = new Size(1240, 296);
            this.dgvRendezVous.TabIndex = 0;
            this.dgvRendezVous.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvRendezVous_CellDoubleClick);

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
            // colDate
            // 
            this.colDate.DataPropertyName = "DateAffichage";
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            this.colDate.Width = 95;

            // 
            // colHeure
            // 
            this.colHeure.DataPropertyName = "HeureAffichage";
            this.colHeure.HeaderText = "Heure";
            this.colHeure.MinimumWidth = 6;
            this.colHeure.Name = "colHeure";
            this.colHeure.ReadOnly = true;
            this.colHeure.Width = 75;

            // 
            // colPatient
            // 
            this.colPatient.DataPropertyName = "PatientNom";
            this.colPatient.HeaderText = "Patient";
            this.colPatient.MinimumWidth = 6;
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            this.colPatient.Width = 220;

            // 
            // colTelephone
            // 
            this.colTelephone.DataPropertyName = "PatientTelephone";
            this.colTelephone.HeaderText = "Téléphone";
            this.colTelephone.MinimumWidth = 6;
            this.colTelephone.Name = "colTelephone";
            this.colTelephone.ReadOnly = true;
            this.colTelephone.Width = 120;

            // 
            // colMotif
            // 
            this.colMotif.DataPropertyName = "TypedeSoins";
            this.colMotif.HeaderText = "Motif";
            this.colMotif.MinimumWidth = 6;
            this.colMotif.Name = "colMotif";
            this.colMotif.ReadOnly = true;
            this.colMotif.Width = 180;

            // 
            // colStatut
            // 
            this.colStatut.DataPropertyName = "StatutTexte";
            this.colStatut.HeaderText = "Statut";
            this.colStatut.MinimumWidth = 6;
            this.colStatut.Name = "colStatut";
            this.colStatut.ReadOnly = true;
            this.colStatut.Width = 110;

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
            this.panelPagination.Controls.Add(this.btnPrev);
            this.panelPagination.Controls.Add(this.btnNext);
            this.panelPagination.Controls.Add(this.lblPageInfo);
            this.panelPagination.Dock = DockStyle.Fill;
            this.panelPagination.Location = new Point(3, 3);
            this.panelPagination.Name = "panelPagination";
            this.panelPagination.Size = new Size(677, 36);
            this.panelPagination.TabIndex = 0;

            // 
            // btnPrev
            // 
            this.btnPrev.Location = new Point(20, 3);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new Size(90, 24);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "Précédent";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new EventHandler(this.BtnPrev_Click);

            // 
            // btnNext
            // 
            this.btnNext.Location = new Point(116, 3);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new Size(90, 24);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "Suivant";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new EventHandler(this.BtnNext_Click);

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
            this.flpActions.Controls.Add(this.btnAdd);
            this.flpActions.Dock = DockStyle.Fill;
            this.flpActions.FlowDirection = FlowDirection.RightToLeft;
            this.flpActions.Location = new Point(686, 3);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new Size(553, 36);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;

            // 
            // btnAdd
            // 
            this.btnAdd.Location = new Point(365, 3);
            this.btnAdd.Margin = new Padding(0, 3, 8, 3);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(180, 26);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Nouveau Rendez-Vous";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new EventHandler(this.BtnAdd_Click);

            // 
            // RendezVousListForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new Size(1080, 544);
            this.Name = "RendezVousListForm";
            this.Text = "Rendez-vous";
            this.Load += new EventHandler(this.RendezVousListForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalRdv.ResumeLayout(false);
            this.pnlTotalRdv.PerformLayout();
            this.pnlRealises.ResumeLayout(false);
            this.pnlRealises.PerformLayout();
            this.pnlAnnules.ResumeLayout(false);
            this.pnlAnnules.PerformLayout();
            this.pnlDistincts.ResumeLayout(false);
            this.pnlDistincts.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvRendezVous)).EndInit();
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