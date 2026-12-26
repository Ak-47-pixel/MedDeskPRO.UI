using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class OrdonnanceListForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot;

        private Panel pnlHeader;
        private Label lblSousTitre;
        private Label lblTitre;

        private Panel pnlFiltres;
        private TableLayoutPanel tlpFiltres;
        private Label lblRecherche;
        private TextBox txtRecherche;
        private Label lblStatut;
        private ComboBox cmbStatut;
        private CheckBox chkFiltreDate;
        private DateTimePicker dtpDu;
        private Label lblAu;
        private DateTimePicker dtpAu;

        private Panel pnlStats;
        private TableLayoutPanel tlpStats;
        private Panel pnlTotalOrdonnances;
        private Label lblTotalOrdonnancesValeur;
        private Label lblTotalOrdonnances;
        private Panel pnlBrouillon;
        private Label lblBrouillonsValeur;
        private Label lblBrouillons;
        private Panel pnlFinalisees;
        private Label lblFinaliseesValeur;
        private Label lblFinalisees;
        private Panel pnlAnnulees;
        private Label lblAnnuleesValeur;
        private Label lblAnnulees;

        private Panel pnlGridHost;
        private DataGridView dgvOrdonnances;

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colPatient;
        private DataGridViewTextBoxColumn colModeleId;
        private DataGridViewTextBoxColumn colStatut;
        private DataGridViewTextBoxColumn colResume;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Button btnPrev;
        private Button btnNext;
        private Label lblPageInfo;
        private FlowLayoutPanel flpActions;
        private Button btnNouveau;
        private Button btnModifier;
        private Button btnAnnuler;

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
            this.tlpRoot = new TableLayoutPanel();
            this.pnlHeader = new Panel();
            this.lblSousTitre = new Label();
            this.lblTitre = new Label();
            this.pnlFiltres = new Panel();
            this.tlpFiltres = new TableLayoutPanel();
            this.lblRecherche = new Label();
            this.txtRecherche = new TextBox();
            this.lblStatut = new Label();
            this.cmbStatut = new ComboBox();
            this.chkFiltreDate = new CheckBox();
            this.dtpDu = new DateTimePicker();
            this.lblAu = new Label();
            this.dtpAu = new DateTimePicker();
            this.pnlStats = new Panel();
            this.tlpStats = new TableLayoutPanel();
            this.pnlTotalOrdonnances = new Panel();
            this.lblTotalOrdonnancesValeur = new Label();
            this.lblTotalOrdonnances = new Label();
            this.pnlBrouillon = new Panel();
            this.lblBrouillonsValeur = new Label();
            this.lblBrouillons = new Label();
            this.pnlFinalisees = new Panel();
            this.lblFinaliseesValeur = new Label();
            this.lblFinalisees = new Label();
            this.pnlAnnulees = new Panel();
            this.lblAnnuleesValeur = new Label();
            this.lblAnnulees = new Label();
            this.pnlGridHost = new Panel();
            this.dgvOrdonnances = new DataGridView();
            this.colId = new DataGridViewTextBoxColumn();
            this.colDate = new DataGridViewTextBoxColumn();
            this.colPatient = new DataGridViewTextBoxColumn();
            this.colModeleId = new DataGridViewTextBoxColumn();
            this.colStatut = new DataGridViewTextBoxColumn();
            this.colResume = new DataGridViewTextBoxColumn();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.panelPagination = new Panel();
            this.btnNext = new Button();
            this.btnPrev = new Button();
            this.lblPageInfo = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnAnnuler = new Button();
            this.btnModifier = new Button();
            this.btnNouveau = new Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalOrdonnances.SuspendLayout();
            this.pnlBrouillon.SuspendLayout();
            this.pnlFinalisees.SuspendLayout();
            this.pnlAnnulees.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((ISupportInitialize)(this.dgvOrdonnances)).BeginInit();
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
            this.lblSousTitre.Size = new Size(410, 20);
            this.lblSousTitre.TabIndex = 0;
            this.lblSousTitre.Text = "Recherchez, filtrez et consultez les ordonnances enregistrées.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblTitre.Location = new Point(0, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new Size(309, 35);
            this.lblTitre.TabIndex = 1;
            this.lblTitre.Text = "Gestion des ordonnances";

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
            this.tlpFiltres.ColumnCount = 4;
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.Controls.Add(this.lblRecherche, 0, 0);
            this.tlpFiltres.Controls.Add(this.txtRecherche, 1, 0);
            this.tlpFiltres.Controls.Add(this.lblStatut, 2, 0);
            this.tlpFiltres.Controls.Add(this.cmbStatut, 3, 0);
            this.tlpFiltres.Controls.Add(this.chkFiltreDate, 0, 1);
            this.tlpFiltres.Controls.Add(this.dtpDu, 1, 1);
            this.tlpFiltres.Controls.Add(this.lblAu, 2, 1);
            this.tlpFiltres.Controls.Add(this.dtpAu, 3, 1);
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
            this.txtRecherche.Dock = DockStyle.Fill;
            this.txtRecherche.Location = new Point(113, 3);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new Size(882, 22);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new EventHandler(this.TxtRecherche_TextChanged);

            // 
            // lblStatut
            // 
            this.lblStatut.Anchor = AnchorStyles.Left;
            this.lblStatut.AutoSize = true;
            this.lblStatut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStatut.Location = new Point(1001, 4);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new Size(52, 20);
            this.lblStatut.TabIndex = 2;
            this.lblStatut.Text = "Statut";

            // 
            // cmbStatut
            // 
            this.cmbStatut.Dock = DockStyle.Fill;
            this.cmbStatut.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStatut.Location = new Point(1111, 3);
            this.cmbStatut.FormattingEnabled = true;
            this.cmbStatut.Name = "cmbStatut";
            this.cmbStatut.Size = new Size(104, 24);
            this.cmbStatut.TabIndex = 3;
            this.cmbStatut.SelectedIndexChanged += new EventHandler(this.cmbStatut_SelectedIndexChanged);

            // 
            // chkFiltreDate
            // 
            this.chkFiltreDate.Anchor = AnchorStyles.Left;
            this.chkFiltreDate.AutoSize = true;
            this.chkFiltreDate.CheckAlign = ContentAlignment.MiddleRight;
            this.chkFiltreDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.chkFiltreDate.Location = new Point(3, 38);
            this.chkFiltreDate.Name = "chkFiltreDate";
            this.chkFiltreDate.Size = new Size(104, 24);
            this.chkFiltreDate.TabIndex = 4;
            this.chkFiltreDate.Text = "Filtrer par date";
            this.chkFiltreDate.UseVisualStyleBackColor = true;
            this.chkFiltreDate.CheckedChanged += new EventHandler(this.ChkFiltreDate_CheckedChanged);

            // 
            // dtpDu
            // 
            this.dtpDu.Anchor = AnchorStyles.Right;
            this.dtpDu.Format = DateTimePickerFormat.Short;
            this.dtpDu.Location = new Point(891, 39);
            this.dtpDu.Name = "dtpDu";
            this.dtpDu.Size = new Size(104, 22);
            this.dtpDu.TabIndex = 5;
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
            this.lblAu.TabIndex = 6;
            this.lblAu.Text = "Au";

            // 
            // dtpAu
            // 
            this.dtpAu.Anchor = AnchorStyles.Left;
            this.dtpAu.Format = DateTimePickerFormat.Short;
            this.dtpAu.Location = new Point(1111, 39);
            this.dtpAu.Name = "dtpAu";
            this.dtpAu.Size = new Size(104, 22);
            this.dtpAu.TabIndex = 7;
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
            this.tlpStats.ColumnCount = 5;
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.pnlTotalOrdonnances, 0, 0);
            this.tlpStats.Controls.Add(this.pnlBrouillon, 1, 0);
            this.tlpStats.Controls.Add(this.pnlFinalisees, 2, 0);
            this.tlpStats.Controls.Add(this.pnlAnnulees, 3, 0);
            this.tlpStats.Dock = DockStyle.Fill;
            this.tlpStats.Location = new Point(0, 0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            this.tlpStats.Size = new Size(1242, 64);
            this.tlpStats.TabIndex = 0;

            // 
            // pnlTotalOrdonnances
            // 
            this.pnlTotalOrdonnances.Controls.Add(this.lblTotalOrdonnancesValeur);
            this.pnlTotalOrdonnances.Controls.Add(this.lblTotalOrdonnances);
            this.pnlTotalOrdonnances.Dock = DockStyle.Fill;
            this.pnlTotalOrdonnances.Location = new Point(3, 3);
            this.pnlTotalOrdonnances.Name = "pnlTotalOrdonnances";
            this.pnlTotalOrdonnances.Padding = new Padding(12, 8, 12, 8);
            this.pnlTotalOrdonnances.Size = new Size(242, 58);
            this.pnlTotalOrdonnances.TabIndex = 0;

            // 
            // lblTotalOrdonnancesValeur
            // 
            this.lblTotalOrdonnancesValeur.AutoSize = true;
            this.lblTotalOrdonnancesValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTotalOrdonnancesValeur.Location = new Point(12, 24);
            this.lblTotalOrdonnancesValeur.Name = "lblTotalOrdonnancesValeur";
            this.lblTotalOrdonnancesValeur.Size = new Size(26, 30);
            this.lblTotalOrdonnancesValeur.TabIndex = 0;
            this.lblTotalOrdonnancesValeur.Text = "0";

            // 
            // lblTotalOrdonnances
            // 
            this.lblTotalOrdonnances.AutoSize = true;
            this.lblTotalOrdonnances.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTotalOrdonnances.Location = new Point(12, 6);
            this.lblTotalOrdonnances.Name = "lblTotalOrdonnances";
            this.lblTotalOrdonnances.Size = new Size(138, 20);
            this.lblTotalOrdonnances.TabIndex = 1;
            this.lblTotalOrdonnances.Text = "Total ordonnances";

            // 
            // pnlBrouillon
            // 
            this.pnlBrouillon.Controls.Add(this.lblBrouillonsValeur);
            this.pnlBrouillon.Controls.Add(this.lblBrouillons);
            this.pnlBrouillon.Dock = DockStyle.Fill;
            this.pnlBrouillon.Location = new Point(251, 3);
            this.pnlBrouillon.Name = "pnlBrouillon";
            this.pnlBrouillon.Padding = new Padding(12, 8, 12, 8);
            this.pnlBrouillon.Size = new Size(242, 58);
            this.pnlBrouillon.TabIndex = 1;

            // 
            // lblBrouillonsValeur
            // 
            this.lblBrouillonsValeur.AutoSize = true;
            this.lblBrouillonsValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblBrouillonsValeur.Location = new Point(12, 24);
            this.lblBrouillonsValeur.Name = "lblBrouillonsValeur";
            this.lblBrouillonsValeur.Size = new Size(26, 30);
            this.lblBrouillonsValeur.TabIndex = 0;
            this.lblBrouillonsValeur.Text = "0";

            // 
            // lblBrouillons
            // 
            this.lblBrouillons.AutoSize = true;
            this.lblBrouillons.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblBrouillons.Location = new Point(12, 6);
            this.lblBrouillons.Name = "lblBrouillons";
            this.lblBrouillons.Size = new Size(80, 20);
            this.lblBrouillons.TabIndex = 1;
            this.lblBrouillons.Text = "Brouillons";

            // 
            // pnlFinalisees
            // 
            this.pnlFinalisees.Controls.Add(this.lblFinaliseesValeur);
            this.pnlFinalisees.Controls.Add(this.lblFinalisees);
            this.pnlFinalisees.Dock = DockStyle.Fill;
            this.pnlFinalisees.Location = new Point(499, 3);
            this.pnlFinalisees.Name = "pnlFinalisees";
            this.pnlFinalisees.Padding = new Padding(12, 8, 12, 8);
            this.pnlFinalisees.Size = new Size(242, 58);
            this.pnlFinalisees.TabIndex = 2;

            // 
            // lblFinaliseesValeur
            // 
            this.lblFinaliseesValeur.AutoSize = true;
            this.lblFinaliseesValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblFinaliseesValeur.Location = new Point(12, 24);
            this.lblFinaliseesValeur.Name = "lblFinaliseesValeur";
            this.lblFinaliseesValeur.Size = new Size(26, 30);
            this.lblFinaliseesValeur.TabIndex = 0;
            this.lblFinaliseesValeur.Text = "0";

            // 
            // lblFinalisees
            // 
            this.lblFinalisees.AutoSize = true;
            this.lblFinalisees.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblFinalisees.Location = new Point(12, 6);
            this.lblFinalisees.Name = "lblFinalisees";
            this.lblFinalisees.Size = new Size(76, 20);
            this.lblFinalisees.TabIndex = 1;
            this.lblFinalisees.Text = "Finalisées";

            // 
            // pnlAnnulees
            // 
            this.pnlAnnulees.Controls.Add(this.lblAnnuleesValeur);
            this.pnlAnnulees.Controls.Add(this.lblAnnulees);
            this.pnlAnnulees.Dock = DockStyle.Fill;
            this.pnlAnnulees.Location = new Point(747, 3);
            this.pnlAnnulees.Name = "pnlAnnulees";
            this.pnlAnnulees.Padding = new Padding(12, 8, 12, 8);
            this.pnlAnnulees.Size = new Size(242, 58);
            this.pnlAnnulees.TabIndex = 3;

            // 
            // lblAnnuleesValeur
            // 
            this.lblAnnuleesValeur.AutoSize = true;
            this.lblAnnuleesValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblAnnuleesValeur.Location = new Point(12, 24);
            this.lblAnnuleesValeur.Name = "lblAnnuleesValeur";
            this.lblAnnuleesValeur.Size = new Size(26, 30);
            this.lblAnnuleesValeur.TabIndex = 0;
            this.lblAnnuleesValeur.Text = "0";

            // 
            // lblAnnulees
            // 
            this.lblAnnulees.AutoSize = true;
            this.lblAnnulees.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblAnnulees.Location = new Point(12, 6);
            this.lblAnnulees.Name = "lblAnnulees";
            this.lblAnnulees.Size = new Size(74, 20);
            this.lblAnnulees.TabIndex = 1;
            this.lblAnnulees.Text = "Annulées";

            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.dgvOrdonnances);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new Point(19, 246);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new Size(1242, 298);
            this.pnlGridHost.TabIndex = 3;

            // 
            // dgvOrdonnances
            // 
            this.dgvOrdonnances.AllowUserToAddRows = false;
            this.dgvOrdonnances.AllowUserToDeleteRows = false;
            this.dgvOrdonnances.AllowUserToResizeRows = false;
            this.dgvOrdonnances.ColumnHeadersHeight = 29;
            this.dgvOrdonnances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrdonnances.Columns.AddRange(new DataGridViewColumn[] {
                this.colId,
                this.colDate,
                this.colPatient,
                this.colModeleId,
                this.colStatut,
                this.colResume});
            this.dgvOrdonnances.Dock = DockStyle.Fill;
            this.dgvOrdonnances.Location = new Point(1, 1);
            this.dgvOrdonnances.MultiSelect = false;
            this.dgvOrdonnances.Name = "dgvOrdonnances";
            this.dgvOrdonnances.ReadOnly = true;
            this.dgvOrdonnances.RowHeadersVisible = false;
            this.dgvOrdonnances.RowHeadersWidth = 51;
            this.dgvOrdonnances.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrdonnances.Size = new Size(1240, 296);
            this.dgvOrdonnances.TabIndex = 0;

            // 
            // colId
            // 
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Id";
            this.colId.MinimumWidth = 6;
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;
            this.colId.Width = 125;

            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "DateCreation";
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            this.colDate.Width = 110;

            // 
            // colPatient
            // 
            this.colPatient.DataPropertyName = "PatientNom";
            this.colPatient.HeaderText = "Patient";
            this.colPatient.MinimumWidth = 220;
            this.colPatient.Name = "colPatient";
            this.colPatient.ReadOnly = true;
            this.colPatient.Width = 250;

            // 
            // colModeleId
            // 
            this.colModeleId.DataPropertyName = "ModeleId";
            this.colModeleId.HeaderText = "Modèle ID";
            this.colModeleId.MinimumWidth = 6;
            this.colModeleId.Name = "colModeleId";
            this.colModeleId.ReadOnly = true;
            this.colModeleId.Width = 125;

            // 
            // colStatut
            // 
            this.colStatut.DataPropertyName = "Statut";
            this.colStatut.HeaderText = "Statut";
            this.colStatut.MinimumWidth = 6;
            this.colStatut.Name = "colStatut";
            this.colStatut.ReadOnly = true;
            this.colStatut.Width = 130;

            // 
            // colResume
            // 
            this.colResume.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.colResume.DataPropertyName = "ContenuResume";
            this.colResume.HeaderText = "Résumé";
            this.colResume.MinimumWidth = 260;
            this.colResume.Name = "colResume";
            this.colResume.ReadOnly = true;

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
            this.tlpFooter.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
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
            this.btnNext.TabIndex = 0;
            this.btnNext.Text = "Suivant";
            this.btnNext.Click += new EventHandler(this.BtnNext_Click);

            // 
            // btnPrev
            // 
            this.btnPrev.Location = new Point(20, 3);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new Size(90, 24);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "Précédent";
            this.btnPrev.Click += new EventHandler(this.BtnPrev_Click);

            // 
            // lblPageInfo
            // 
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Location = new Point(226, 5);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new Size(119, 16);
            this.lblPageInfo.TabIndex = 2;
            this.lblPageInfo.Text = "Page 1 - 0 à 0 sur 0";

            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnAnnuler);
            this.flpActions.Controls.Add(this.btnModifier);
            this.flpActions.Controls.Add(this.btnNouveau);
            this.flpActions.Dock = DockStyle.Fill;
            this.flpActions.FlowDirection = FlowDirection.RightToLeft;
            this.flpActions.Location = new Point(686, 3);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new Size(553, 36);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;

            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new Point(455, 3);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new Size(95, 26);
            this.btnAnnuler.TabIndex = 0;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new EventHandler(this.btnAnnuler_Click);

            // 
            // btnModifier
            // 
            this.btnModifier.Location = new Point(354, 3);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new Size(95, 26);
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new EventHandler(this.btnModifier_Click);

            // 
            // btnNouveau
            // 
            this.btnNouveau.Location = new Point(107, 3);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new Size(241, 26);
            this.btnNouveau.TabIndex = 2;
            this.btnNouveau.Text = "Nouvelle ordonnance";
            this.btnNouveau.Click += new EventHandler(this.btnNouveau_Click);

            // 
            // OrdonnanceListForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new Size(1080, 544);
            this.Name = "OrdonnanceListForm";
            this.Text = "Ordonnances";
            this.Load += new EventHandler(this.OrdonnanceListForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalOrdonnances.ResumeLayout(false);
            this.pnlTotalOrdonnances.PerformLayout();
            this.pnlBrouillon.ResumeLayout(false);
            this.pnlBrouillon.PerformLayout();
            this.pnlFinalisees.ResumeLayout(false);
            this.pnlFinalisees.PerformLayout();
            this.pnlAnnulees.ResumeLayout(false);
            this.pnlAnnulees.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvOrdonnances)).EndInit();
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