using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class UtilisateurListForm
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

        private Panel pnlStats;
        private TableLayoutPanel tlpStats;
        private Panel pnlTotalUtilisateurs;
        private Label lblTotalUtilisateursValeur;
        private Label lblTotalUtilisateurs;
        private Panel pnlAdministrateurs;
        private Label lblAdministrateursValeur;
        private Label lblAdministrateurs;
        private Panel pnlRolesDistincts;
        private Label lblRolesDistinctsValeur;
        private Label lblRolesDistincts;
        private Panel pnlAccesRenseignes;
        private Label lblAccesRenseignesValeur;
        private Label lblAccesRenseignes;

        private Panel pnlGridHost;
        private DataGridView dgvUtilisateurs;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Button btnNext;
        private Button btnPrev;
        private Label lblPageInfo;
        private FlowLayoutPanel flpActions;
        private Button btnAjouter;
        private Button btnSupprimer;
        private Button btnModifier;

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colLastAccess;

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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();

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
            this.pnlTotalUtilisateurs = new Panel();
            this.lblTotalUtilisateursValeur = new Label();
            this.lblTotalUtilisateurs = new Label();
            this.pnlAdministrateurs = new Panel();
            this.lblAdministrateursValeur = new Label();
            this.lblAdministrateurs = new Label();
            this.pnlRolesDistincts = new Panel();
            this.lblRolesDistinctsValeur = new Label();
            this.lblRolesDistincts = new Label();
            this.pnlAccesRenseignes = new Panel();
            this.lblAccesRenseignesValeur = new Label();
            this.lblAccesRenseignes = new Label();
            this.pnlGridHost = new Panel();
            this.dgvUtilisateurs = new DataGridView();
            this.colId = new DataGridViewTextBoxColumn();
            this.colUsername = new DataGridViewTextBoxColumn();
            this.colRole = new DataGridViewTextBoxColumn();
            this.colLastAccess = new DataGridViewTextBoxColumn();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.panelPagination = new Panel();
            this.btnNext = new Button();
            this.btnPrev = new Button();
            this.lblPageInfo = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnModifier = new Button();
            this.btnSupprimer = new Button();
            this.btnAjouter = new Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalUtilisateurs.SuspendLayout();
            this.pnlAdministrateurs.SuspendLayout();
            this.pnlRolesDistincts.SuspendLayout();
            this.pnlAccesRenseignes.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((ISupportInitialize)(this.dgvUtilisateurs)).BeginInit();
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
            this.lblSousTitre.Text = "Consultez et gérez les comptes, rôles et accès des utilisateurs du cabinet.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblTitre.Location = new Point(0, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new Size(289, 35);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Gestion des utilisateurs";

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
            this.tlpFiltres.ColumnCount = 2;
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpFiltres.Controls.Add(this.lblRecherche, 0, 0);
            this.tlpFiltres.Controls.Add(this.txtRecherche, 1, 0);
            this.tlpFiltres.Dock = DockStyle.Fill;
            this.tlpFiltres.Location = new Point(12, 10);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.RowCount = 1;
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            this.tlpFiltres.Size = new Size(1218, 73);
            this.tlpFiltres.TabIndex = 0;

            // 
            // lblRecherche
            // 
            this.lblRecherche.Anchor = AnchorStyles.Left;
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRecherche.Location = new Point(3, 26);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new Size(81, 20);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Recherche";

            // 
            // txtRecherche
            // 
            this.txtRecherche.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtRecherche.Location = new Point(113, 25);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new Size(1102, 22);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new EventHandler(this.txtRecherche_TextChanged);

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
            this.tlpStats.Controls.Add(this.pnlTotalUtilisateurs, 0, 0);
            this.tlpStats.Controls.Add(this.pnlAdministrateurs, 1, 0);
            this.tlpStats.Controls.Add(this.pnlRolesDistincts, 2, 0);
            this.tlpStats.Controls.Add(this.pnlAccesRenseignes, 3, 0);
            this.tlpStats.Dock = DockStyle.Fill;
            this.tlpStats.Location = new Point(0, 0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpStats.Size = new Size(1242, 64);
            this.tlpStats.TabIndex = 0;

            // 
            // pnlTotalUtilisateurs
            // 
            this.pnlTotalUtilisateurs.Controls.Add(this.lblTotalUtilisateursValeur);
            this.pnlTotalUtilisateurs.Controls.Add(this.lblTotalUtilisateurs);
            this.pnlTotalUtilisateurs.Dock = DockStyle.Fill;
            this.pnlTotalUtilisateurs.Location = new Point(3, 3);
            this.pnlTotalUtilisateurs.Name = "pnlTotalUtilisateurs";
            this.pnlTotalUtilisateurs.Padding = new Padding(12, 8, 12, 8);
            this.pnlTotalUtilisateurs.Size = new Size(304, 58);
            this.pnlTotalUtilisateurs.TabIndex = 0;

            // 
            // lblTotalUtilisateursValeur
            // 
            this.lblTotalUtilisateursValeur.AutoSize = true;
            this.lblTotalUtilisateursValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTotalUtilisateursValeur.Location = new Point(12, 24);
            this.lblTotalUtilisateursValeur.Name = "lblTotalUtilisateursValeur";
            this.lblTotalUtilisateursValeur.Size = new Size(26, 30);
            this.lblTotalUtilisateursValeur.TabIndex = 1;
            this.lblTotalUtilisateursValeur.Text = "0";

            // 
            // lblTotalUtilisateurs
            // 
            this.lblTotalUtilisateurs.AutoSize = true;
            this.lblTotalUtilisateurs.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTotalUtilisateurs.Location = new Point(12, 6);
            this.lblTotalUtilisateurs.Name = "lblTotalUtilisateurs";
            this.lblTotalUtilisateurs.Size = new Size(89, 20);
            this.lblTotalUtilisateurs.TabIndex = 0;
            this.lblTotalUtilisateurs.Text = "Utilisateurs";

            // 
            // pnlAdministrateurs
            // 
            this.pnlAdministrateurs.Controls.Add(this.lblAdministrateursValeur);
            this.pnlAdministrateurs.Controls.Add(this.lblAdministrateurs);
            this.pnlAdministrateurs.Dock = DockStyle.Fill;
            this.pnlAdministrateurs.Location = new Point(313, 3);
            this.pnlAdministrateurs.Name = "pnlAdministrateurs";
            this.pnlAdministrateurs.Padding = new Padding(12, 8, 12, 8);
            this.pnlAdministrateurs.Size = new Size(304, 58);
            this.pnlAdministrateurs.TabIndex = 1;

            // 
            // lblAdministrateursValeur
            // 
            this.lblAdministrateursValeur.AutoSize = true;
            this.lblAdministrateursValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblAdministrateursValeur.Location = new Point(12, 24);
            this.lblAdministrateursValeur.Name = "lblAdministrateursValeur";
            this.lblAdministrateursValeur.Size = new Size(26, 30);
            this.lblAdministrateursValeur.TabIndex = 1;
            this.lblAdministrateursValeur.Text = "0";

            // 
            // lblAdministrateurs
            // 
            this.lblAdministrateurs.AutoSize = true;
            this.lblAdministrateurs.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblAdministrateurs.Location = new Point(12, 6);
            this.lblAdministrateurs.Name = "lblAdministrateurs";
            this.lblAdministrateurs.Size = new Size(123, 20);
            this.lblAdministrateurs.TabIndex = 0;
            this.lblAdministrateurs.Text = "Administrateurs";

            // 
            // pnlRolesDistincts
            // 
            this.pnlRolesDistincts.Controls.Add(this.lblRolesDistinctsValeur);
            this.pnlRolesDistincts.Controls.Add(this.lblRolesDistincts);
            this.pnlRolesDistincts.Dock = DockStyle.Fill;
            this.pnlRolesDistincts.Location = new Point(623, 3);
            this.pnlRolesDistincts.Name = "pnlRolesDistincts";
            this.pnlRolesDistincts.Padding = new Padding(12, 8, 12, 8);
            this.pnlRolesDistincts.Size = new Size(304, 58);
            this.pnlRolesDistincts.TabIndex = 2;

            // 
            // lblRolesDistinctsValeur
            // 
            this.lblRolesDistinctsValeur.AutoSize = true;
            this.lblRolesDistinctsValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblRolesDistinctsValeur.Location = new Point(12, 24);
            this.lblRolesDistinctsValeur.Name = "lblRolesDistinctsValeur";
            this.lblRolesDistinctsValeur.Size = new Size(26, 30);
            this.lblRolesDistinctsValeur.TabIndex = 1;
            this.lblRolesDistinctsValeur.Text = "0";

            // 
            // lblRolesDistincts
            // 
            this.lblRolesDistincts.AutoSize = true;
            this.lblRolesDistincts.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblRolesDistincts.Location = new Point(12, 6);
            this.lblRolesDistincts.Name = "lblRolesDistincts";
            this.lblRolesDistincts.Size = new Size(131, 20);
            this.lblRolesDistincts.TabIndex = 0;
            this.lblRolesDistincts.Text = "Utilisateurs actifs";

            // 
            // pnlAccesRenseignes
            // 
            this.pnlAccesRenseignes.Controls.Add(this.lblAccesRenseignesValeur);
            this.pnlAccesRenseignes.Controls.Add(this.lblAccesRenseignes);
            this.pnlAccesRenseignes.Dock = DockStyle.Fill;
            this.pnlAccesRenseignes.Location = new Point(933, 3);
            this.pnlAccesRenseignes.Name = "pnlAccesRenseignes";
            this.pnlAccesRenseignes.Padding = new Padding(12, 8, 12, 8);
            this.pnlAccesRenseignes.Size = new Size(306, 58);
            this.pnlAccesRenseignes.TabIndex = 3;

            // 
            // lblAccesRenseignesValeur
            // 
            this.lblAccesRenseignesValeur.AutoSize = true;
            this.lblAccesRenseignesValeur.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblAccesRenseignesValeur.Location = new Point(12, 24);
            this.lblAccesRenseignesValeur.Name = "lblAccesRenseignesValeur";
            this.lblAccesRenseignesValeur.Size = new Size(26, 30);
            this.lblAccesRenseignesValeur.TabIndex = 1;
            this.lblAccesRenseignesValeur.Text = "0";

            // 
            // lblAccesRenseignes
            // 
            this.lblAccesRenseignes.AutoSize = true;
            this.lblAccesRenseignes.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblAccesRenseignes.Location = new Point(12, 6);
            this.lblAccesRenseignes.Name = "lblAccesRenseignes";
            this.lblAccesRenseignes.Size = new Size(128, 20);
            this.lblAccesRenseignes.TabIndex = 0;
            this.lblAccesRenseignes.Text = "Accès renseignés";

            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.dgvUtilisateurs);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new Point(19, 246);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new Size(1242, 298);
            this.pnlGridHost.TabIndex = 3;

            // 
            // dgvUtilisateurs
            // 
            this.dgvUtilisateurs.AllowUserToAddRows = false;
            this.dgvUtilisateurs.AllowUserToDeleteRows = false;
            this.dgvUtilisateurs.AllowUserToResizeRows = false;
            this.dgvUtilisateurs.ColumnHeadersHeight = 29;
            this.dgvUtilisateurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUtilisateurs.Columns.AddRange(new DataGridViewColumn[] {
                this.colId,
                this.colUsername,
                this.colRole,
                this.colLastAccess});
            this.dgvUtilisateurs.Dock = DockStyle.Fill;
            this.dgvUtilisateurs.Location = new Point(1, 1);
            this.dgvUtilisateurs.MultiSelect = false;
            this.dgvUtilisateurs.Name = "dgvUtilisateurs";
            this.dgvUtilisateurs.ReadOnly = true;
            this.dgvUtilisateurs.RowHeadersVisible = false;
            this.dgvUtilisateurs.RowHeadersWidth = 51;
            this.dgvUtilisateurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUtilisateurs.Size = new Size(1240, 296);
            this.dgvUtilisateurs.TabIndex = 0;
            this.dgvUtilisateurs.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvUtilisateurs_CellDoubleClick);
            this.dgvUtilisateurs.SelectionChanged += new EventHandler(this.DgvUtilisateurs_SelectionChanged);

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
            // colUsername
            // 
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.HeaderText = "Utilisateur";
            this.colUsername.MinimumWidth = 220;
            this.colUsername.Name = "colUsername";
            this.colUsername.ReadOnly = true;
            this.colUsername.Width = 300;

            // 
            // colRole
            // 
            this.colRole.DataPropertyName = "Role";
            this.colRole.HeaderText = "Rôle";
            this.colRole.MinimumWidth = 150;
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            this.colRole.Width = 170;

            // 
            // colLastAccess
            // 
            this.colLastAccess.DataPropertyName = "LastAccessAffichage";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.colLastAccess.DefaultCellStyle = dataGridViewCellStyle3;
            this.colLastAccess.HeaderText = "Dernier accès";
            this.colLastAccess.MinimumWidth = 170;
            this.colLastAccess.Name = "colLastAccess";
            this.colLastAccess.ReadOnly = true;
            this.colLastAccess.Width = 190;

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
            this.lblPageInfo.Size = new Size(143, 16);
            this.lblPageInfo.TabIndex = 0;
            this.lblPageInfo.Text = "Aucun utilisateur trouvé";

            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnModifier);
            this.flpActions.Controls.Add(this.btnSupprimer);
            this.flpActions.Controls.Add(this.btnAjouter);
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
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new Point(279, 3);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new Size(140, 26);
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new EventHandler(this.BtnSupprimer_Click);

            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new Point(80, 3);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new Size(193, 26);
            this.btnAjouter.TabIndex = 1;
            this.btnAjouter.Text = "Nouvel utilisateur";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new EventHandler(this.BtnAjouter_Click);

            // 
            // UtilisateurListForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new Size(1080, 544);
            this.Name = "UtilisateurListForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestion des utilisateurs";
            this.Load += new EventHandler(this.UtilisateurListForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalUtilisateurs.ResumeLayout(false);
            this.pnlTotalUtilisateurs.PerformLayout();
            this.pnlAdministrateurs.ResumeLayout(false);
            this.pnlAdministrateurs.PerformLayout();
            this.pnlRolesDistincts.ResumeLayout(false);
            this.pnlRolesDistincts.PerformLayout();
            this.pnlAccesRenseignes.ResumeLayout(false);
            this.pnlAccesRenseignes.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvUtilisateurs)).EndInit();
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