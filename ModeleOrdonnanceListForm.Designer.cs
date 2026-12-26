using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class ModeleOrdonnanceListForm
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
        private CheckBox chkActifsSeuls;

        private Panel pnlStats;
        private TableLayoutPanel tlpStats;
        private Panel pnlTotalModeles;
        private Label lblTotalModelesValeur;
        private Label lblTotalModeles;
        private Panel pnlModelesActifs;
        private Label lblModelesActifsValeur;
        private Label lblModelesActifs;
        private Panel pnlModelesInactifs;
        private Label lblModelesInactifsValeur;
        private Label lblModelesInactifs;
        private Panel pnlModelesAvecLogo;
        private Label lblModelesAvecLogoValeur;
        private Label lblModelesAvecLogo;

        private Panel pnlGridHost;
        private DataGridView dgvModeles;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Button btnNext;
        private Button btnPrev;
        private Label lblPageInfo;
        private FlowLayoutPanel flpActions;
        private Button btnNouveau;
        private Button btnToggleActif;
        private Button btnModifier;

        private DataGridViewTextBoxColumn colId;
        private DataGridViewCheckBoxColumn colActif;
        private DataGridViewTextBoxColumn colLogopath;
        private DataGridViewTextBoxColumn colTexteEntete;
        private DataGridViewTextBoxColumn colTextePied;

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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();

            this.tlpRoot = new TableLayoutPanel();
            this.pnlHeader = new Panel();
            this.lblSousTitre = new Label();
            this.lblTitre = new Label();
            this.pnlFiltres = new Panel();
            this.tlpFiltres = new TableLayoutPanel();
            this.lblRecherche = new Label();
            this.txtRecherche = new TextBox();
            this.lblEtat = new Label();
            this.chkActifsSeuls = new CheckBox();
            this.pnlStats = new Panel();
            this.tlpStats = new TableLayoutPanel();
            this.pnlTotalModeles = new Panel();
            this.lblTotalModelesValeur = new Label();
            this.lblTotalModeles = new Label();
            this.pnlModelesActifs = new Panel();
            this.lblModelesActifsValeur = new Label();
            this.lblModelesActifs = new Label();
            this.pnlModelesInactifs = new Panel();
            this.lblModelesInactifsValeur = new Label();
            this.lblModelesInactifs = new Label();
            this.pnlModelesAvecLogo = new Panel();
            this.lblModelesAvecLogoValeur = new Label();
            this.lblModelesAvecLogo = new Label();
            this.pnlGridHost = new Panel();
            this.dgvModeles = new DataGridView();
            this.colId = new DataGridViewTextBoxColumn();
            this.colActif = new DataGridViewCheckBoxColumn();
            this.colLogopath = new DataGridViewTextBoxColumn();
            this.colTexteEntete = new DataGridViewTextBoxColumn();
            this.colTextePied = new DataGridViewTextBoxColumn();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.panelPagination = new Panel();
            this.btnNext = new Button();
            this.btnPrev = new Button();
            this.lblPageInfo = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnModifier = new Button();
            this.btnToggleActif = new Button();
            this.btnNouveau = new Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalModeles.SuspendLayout();
            this.pnlModelesActifs.SuspendLayout();
            this.pnlModelesInactifs.SuspendLayout();
            this.pnlModelesAvecLogo.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((ISupportInitialize)(this.dgvModeles)).BeginInit();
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
            this.lblSousTitre.Size = new Size(564, 20);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Consultez, recherchez et gérez les modèles utilisés pour les prescriptions du cabinet.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblTitre.Location = new Point(0, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new Size(283, 35);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Modèles d’ordonnance";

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
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 77F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 203F));
            this.tlpFiltres.Controls.Add(this.lblRecherche, 0, 0);
            this.tlpFiltres.Controls.Add(this.txtRecherche, 1, 0);
            this.tlpFiltres.Controls.Add(this.lblEtat, 0, 1);
            this.tlpFiltres.Controls.Add(this.chkActifsSeuls, 1, 1);
            this.tlpFiltres.Controls.Add(this.btnToggleActif, 4, 1);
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
            // chkActifsSeuls
            // 
            this.chkActifsSeuls.Anchor = AnchorStyles.Left;
            this.chkActifsSeuls.AutoSize = true;
            this.chkActifsSeuls.CheckAlign = ContentAlignment.MiddleRight;
            this.chkActifsSeuls.Font = new Font("Segoe UI", 9F);
            this.chkActifsSeuls.Location = new Point(113, 38);
            this.chkActifsSeuls.Name = "chkActifsSeuls";
            this.chkActifsSeuls.Size = new Size(140, 24);
            this.chkActifsSeuls.TabIndex = 2;
            this.chkActifsSeuls.Text = "Actifs seulement";
            this.chkActifsSeuls.UseVisualStyleBackColor = true;
            this.chkActifsSeuls.CheckedChanged += new EventHandler(this.chkActifsSeuls_CheckedChanged);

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
            this.tlpStats.Controls.Add(this.pnlTotalModeles, 0, 0);
            this.tlpStats.Controls.Add(this.pnlModelesActifs, 1, 0);
            this.tlpStats.Controls.Add(this.pnlModelesInactifs, 2, 0);
            this.tlpStats.Controls.Add(this.pnlModelesAvecLogo, 3, 0);
            this.tlpStats.Dock = DockStyle.Fill;
            this.tlpStats.Location = new Point(0, 0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpStats.Size = new Size(1242, 64);
            this.tlpStats.TabIndex = 0;

            // 
            // pnlTotalModeles
            // 
            this.pnlTotalModeles.Controls.Add(this.lblTotalModelesValeur);
            this.pnlTotalModeles.Controls.Add(this.lblTotalModeles);
            this.pnlTotalModeles.Dock = DockStyle.Fill;
            this.pnlTotalModeles.Location = new Point(3, 3);
            this.pnlTotalModeles.Name = "pnlTotalModeles";
            this.pnlTotalModeles.Padding = new Padding(12, 8, 12, 8);
            this.pnlTotalModeles.Size = new Size(304, 58);
            this.pnlTotalModeles.TabIndex = 0;

            // 
            // lblTotalModelesValeur
            // 
            this.lblTotalModelesValeur.AutoSize = true;
            this.lblTotalModelesValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTotalModelesValeur.Location = new Point(12, 24);
            this.lblTotalModelesValeur.Name = "lblTotalModelesValeur";
            this.lblTotalModelesValeur.Size = new Size(26, 30);
            this.lblTotalModelesValeur.TabIndex = 1;
            this.lblTotalModelesValeur.Text = "0";

            // 
            // lblTotalModeles
            // 
            this.lblTotalModeles.AutoSize = true;
            this.lblTotalModeles.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTotalModeles.Location = new Point(12, 6);
            this.lblTotalModeles.Name = "lblTotalModeles";
            this.lblTotalModeles.Size = new Size(68, 20);
            this.lblTotalModeles.TabIndex = 0;
            this.lblTotalModeles.Text = "Modèles";

            // 
            // pnlModelesActifs
            // 
            this.pnlModelesActifs.Controls.Add(this.lblModelesActifsValeur);
            this.pnlModelesActifs.Controls.Add(this.lblModelesActifs);
            this.pnlModelesActifs.Dock = DockStyle.Fill;
            this.pnlModelesActifs.Location = new Point(313, 3);
            this.pnlModelesActifs.Name = "pnlModelesActifs";
            this.pnlModelesActifs.Padding = new Padding(12, 8, 12, 8);
            this.pnlModelesActifs.Size = new Size(304, 58);
            this.pnlModelesActifs.TabIndex = 1;

            // 
            // lblModelesActifsValeur
            // 
            this.lblModelesActifsValeur.AutoSize = true;
            this.lblModelesActifsValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblModelesActifsValeur.Location = new Point(12, 24);
            this.lblModelesActifsValeur.Name = "lblModelesActifsValeur";
            this.lblModelesActifsValeur.Size = new Size(26, 30);
            this.lblModelesActifsValeur.TabIndex = 1;
            this.lblModelesActifsValeur.Text = "0";

            // 
            // lblModelesActifs
            // 
            this.lblModelesActifs.AutoSize = true;
            this.lblModelesActifs.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblModelesActifs.Location = new Point(12, 6);
            this.lblModelesActifs.Name = "lblModelesActifs";
            this.lblModelesActifs.Size = new Size(110, 20);
            this.lblModelesActifs.TabIndex = 0;
            this.lblModelesActifs.Text = "Modèles actifs";

            // 
            // pnlModelesInactifs
            // 
            this.pnlModelesInactifs.Controls.Add(this.lblModelesInactifsValeur);
            this.pnlModelesInactifs.Controls.Add(this.lblModelesInactifs);
            this.pnlModelesInactifs.Dock = DockStyle.Fill;
            this.pnlModelesInactifs.Location = new Point(623, 3);
            this.pnlModelesInactifs.Name = "pnlModelesInactifs";
            this.pnlModelesInactifs.Padding = new Padding(12, 8, 12, 8);
            this.pnlModelesInactifs.Size = new Size(304, 58);
            this.pnlModelesInactifs.TabIndex = 2;

            // 
            // lblModelesInactifsValeur
            // 
            this.lblModelesInactifsValeur.AutoSize = true;
            this.lblModelesInactifsValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblModelesInactifsValeur.Location = new Point(12, 24);
            this.lblModelesInactifsValeur.Name = "lblModelesInactifsValeur";
            this.lblModelesInactifsValeur.Size = new Size(26, 30);
            this.lblModelesInactifsValeur.TabIndex = 1;
            this.lblModelesInactifsValeur.Text = "0";

            // 
            // lblModelesInactifs
            // 
            this.lblModelesInactifs.AutoSize = true;
            this.lblModelesInactifs.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblModelesInactifs.Location = new Point(12, 6);
            this.lblModelesInactifs.Name = "lblModelesInactifs";
            this.lblModelesInactifs.Size = new Size(110, 20);
            this.lblModelesInactifs.TabIndex = 0;
            this.lblModelesInactifs.Text = "Modèles inactifs";

            // 
            // pnlModelesAvecLogo
            // 
            this.pnlModelesAvecLogo.Controls.Add(this.lblModelesAvecLogoValeur);
            this.pnlModelesAvecLogo.Controls.Add(this.lblModelesAvecLogo);
            this.pnlModelesAvecLogo.Dock = DockStyle.Fill;
            this.pnlModelesAvecLogo.Location = new Point(933, 3);
            this.pnlModelesAvecLogo.Name = "pnlModelesAvecLogo";
            this.pnlModelesAvecLogo.Padding = new Padding(12, 8, 12, 8);
            this.pnlModelesAvecLogo.Size = new Size(306, 58);
            this.pnlModelesAvecLogo.TabIndex = 3;

            // 
            // lblModelesAvecLogoValeur
            // 
            this.lblModelesAvecLogoValeur.AutoSize = true;
            this.lblModelesAvecLogoValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblModelesAvecLogoValeur.Location = new Point(12, 24);
            this.lblModelesAvecLogoValeur.Name = "lblModelesAvecLogoValeur";
            this.lblModelesAvecLogoValeur.Size = new Size(26, 30);
            this.lblModelesAvecLogoValeur.TabIndex = 1;
            this.lblModelesAvecLogoValeur.Text = "0";

            // 
            // lblModelesAvecLogo
            // 
            this.lblModelesAvecLogo.AutoSize = true;
            this.lblModelesAvecLogo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblModelesAvecLogo.Location = new Point(12, 6);
            this.lblModelesAvecLogo.Name = "lblModelesAvecLogo";
            this.lblModelesAvecLogo.Size = new Size(78, 20);
            this.lblModelesAvecLogo.TabIndex = 0;
            this.lblModelesAvecLogo.Text = "Avec logo";

            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.dgvModeles);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new Point(19, 246);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new Size(1242, 298);
            this.pnlGridHost.TabIndex = 3;

            // 
            // dgvModeles
            // 
            this.dgvModeles.AllowUserToAddRows = false;
            this.dgvModeles.AllowUserToDeleteRows = false;
            this.dgvModeles.AllowUserToResizeRows = false;
            this.dgvModeles.ColumnHeadersHeight = 29;
            this.dgvModeles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvModeles.Columns.AddRange(new DataGridViewColumn[] {
                this.colId,
                this.colActif,
                this.colLogopath,
                this.colTexteEntete,
                this.colTextePied});
            this.dgvModeles.Dock = DockStyle.Fill;
            this.dgvModeles.Location = new Point(1, 1);
            this.dgvModeles.MultiSelect = false;
            this.dgvModeles.Name = "dgvModeles";
            this.dgvModeles.ReadOnly = true;
            this.dgvModeles.RowHeadersVisible = false;
            this.dgvModeles.RowHeadersWidth = 51;
            this.dgvModeles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvModeles.Size = new Size(1240, 296);
            this.dgvModeles.TabIndex = 0;
            this.dgvModeles.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvModeles_CellDoubleClick);
            this.dgvModeles.SelectionChanged += new EventHandler(this.DgvModeles_SelectionChanged);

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
            // colActif
            // 
            this.colActif.DataPropertyName = "Actif";
            this.colActif.HeaderText = "Actif";
            this.colActif.MinimumWidth = 65;
            this.colActif.Name = "colActif";
            this.colActif.ReadOnly = true;
            this.colActif.Width = 85;

            // 
            // colLogopath
            // 
            this.colLogopath.DataPropertyName = "Logopath";
            this.colLogopath.HeaderText = "Chemin logo";
            this.colLogopath.MinimumWidth = 220;
            this.colLogopath.Name = "colLogopath";
            this.colLogopath.ReadOnly = true;
            this.colLogopath.Width = 300;

            // 
            // colTexteEntete
            // 
            this.colTexteEntete.DataPropertyName = "TexteEntete";
            this.colTexteEntete.HeaderText = "Texte entête";
            this.colTexteEntete.MinimumWidth = 260;
            this.colTexteEntete.Name = "colTexteEntete";
            this.colTexteEntete.ReadOnly = true;
            this.colTexteEntete.Width = 300;

            // 
            // colTextePied
            // 
            this.colTextePied.DataPropertyName = "TextePied";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.colTextePied.DefaultCellStyle = dataGridViewCellStyle2;
            this.colTextePied.HeaderText = "Texte pied";
            this.colTextePied.MinimumWidth = 260;
            this.colTextePied.Name = "colTextePied";
            this.colTextePied.ReadOnly = true;
            this.colTextePied.Width = 300;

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
            // btnModifier
            // 
            this.btnModifier.Location = new Point(425, 3);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new Size(125, 26);
            this.btnModifier.TabIndex = 3;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new EventHandler(this.BtnModifier_Click);

            // 
            // btnToggleActif
            // 
            this.btnToggleActif.Dock = DockStyle.Right;
            this.btnToggleActif.Location = new Point(1020, 31);
            this.btnToggleActif.Name = "btnToggleActif";
            this.btnToggleActif.Size = new Size(195, 39);
            this.btnToggleActif.TabIndex = 2;
            this.btnToggleActif.Text = "Activer / Désactiver";
            this.btnToggleActif.UseVisualStyleBackColor = true;
            this.btnToggleActif.Click += new EventHandler(this.BtnToggleActif_Click);

            // 
            // btnNouveau
            // 
            this.btnNouveau.Location = new Point(212, 3);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new Size(207, 26);
            this.btnNouveau.TabIndex = 1;
            this.btnNouveau.Text = "Nouveau modèle";
            this.btnNouveau.UseVisualStyleBackColor = true;
            this.btnNouveau.Click += new EventHandler(this.BtnNouveau_Click);

            // 
            // ModeleOrdonnanceListForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new Size(1080, 544);
            this.Name = "ModeleOrdonnanceListForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Modèles d’ordonnance";
            this.Load += new EventHandler(this.ModeleOrdonnanceListForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalModeles.ResumeLayout(false);
            this.pnlTotalModeles.PerformLayout();
            this.pnlModelesActifs.ResumeLayout(false);
            this.pnlModelesActifs.PerformLayout();
            this.pnlModelesInactifs.ResumeLayout(false);
            this.pnlModelesInactifs.PerformLayout();
            this.pnlModelesAvecLogo.ResumeLayout(false);
            this.pnlModelesAvecLogo.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvModeles)).EndInit();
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