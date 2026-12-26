using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class LogsForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot;

        private Panel pnlHeader;
        private Label lblTitre;
        private Label lblSousTitre;

        private Panel pnlFiltres;
        private TableLayoutPanel tlpFiltres;
        private Label lblRecherche;
        private TextBox txtSearch;
        private CheckBox chkDateFilter;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;

        private Panel pnlGridHost;
        private DataGridView dgvLogs;

        private DataGridViewTextBoxColumn colLogDate;
        private DataGridViewTextBoxColumn colEntity;
        private DataGridViewTextBoxColumn colOperation;
        private DataGridViewTextBoxColumn colDetails;
        private DataGridViewTextBoxColumn colUsername;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Button btnPrev;
        private Button btnNext;
        private Label lblPageInfo;
        private FlowLayoutPanel flpActions;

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
            this.txtSearch = new TextBox();
            this.chkDateFilter = new CheckBox();
            this.dtpFrom = new DateTimePicker();
            this.lblTo = new Label();
            this.dtpTo = new DateTimePicker();
            this.pnlGridHost = new Panel();
            this.dgvLogs = new DataGridView();
            this.colLogDate = new DataGridViewTextBoxColumn();
            this.colEntity = new DataGridViewTextBoxColumn();
            this.colOperation = new DataGridViewTextBoxColumn();
            this.colDetails = new DataGridViewTextBoxColumn();
            this.colUsername = new DataGridViewTextBoxColumn();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.panelPagination = new Panel();
            this.btnNext = new Button();
            this.btnPrev = new Button();
            this.lblPageInfo = new Label();
            this.flpActions = new FlowLayoutPanel();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.panelPagination.SuspendLayout();
            this.SuspendLayout();

            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlFiltres, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlGridHost, 0, 2);
            this.tlpRoot.Controls.Add(this.pnlFooter, 0, 3);
            this.tlpRoot.Dock = DockStyle.Fill;
            this.tlpRoot.Location = new Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new Padding(16, 13, 16, 13);
            this.tlpRoot.RowCount = 4;
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 61F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 94F));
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
            this.lblSousTitre.Size = new Size(536, 20);
            this.lblSousTitre.TabIndex = 0;
            this.lblSousTitre.Text = "Consultez les événements de sécurité et les opérations réalisées dans le cabinet.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblTitre.Location = new Point(0, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new Size(190, 35);
            this.lblTitre.TabIndex = 1;
            this.lblTitre.Text = "Journal d’audit";

            // 
            // pnlFiltres
            // 
            this.pnlFiltres.Controls.Add(this.tlpFiltres);
            this.pnlFiltres.Dock = DockStyle.Fill;
            this.pnlFiltres.Location = new Point(19, 77);
            this.pnlFiltres.Name = "pnlFiltres";
            this.pnlFiltres.Padding = new Padding(12, 10, 12, 10);
            this.pnlFiltres.Size = new Size(1242, 88);
            this.pnlFiltres.TabIndex = 1;

            // 
            // tlpFiltres
            // 
            this.tlpFiltres.ColumnCount = 5;
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.tlpFiltres.Controls.Add(this.lblRecherche, 0, 0);
            this.tlpFiltres.Controls.Add(this.txtSearch, 1, 0);
            this.tlpFiltres.Controls.Add(this.chkDateFilter, 0, 1);
            this.tlpFiltres.Controls.Add(this.dtpTo, 4, 1);
            this.tlpFiltres.Controls.Add(this.lblTo, 3, 1);
            this.tlpFiltres.Controls.Add(this.dtpFrom, 2, 1);
            this.tlpFiltres.Dock = DockStyle.Fill;
            this.tlpFiltres.Location = new Point(12, 10);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.RowCount = 2;
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tlpFiltres.Size = new Size(1218, 68);
            this.tlpFiltres.TabIndex = 0;

            // 
            // lblRecherche
            // 
            this.lblRecherche.Anchor = AnchorStyles.Left;
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRecherche.Location = new Point(0, 5);
            this.lblRecherche.Margin = new Padding(0, 0, 8, 0);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new Size(81, 20);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Recherche";

            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.txtSearch.Location = new Point(110, 4);
            this.txtSearch.Margin = new Padding(0, 3, 8, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new Size(760, 22);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new EventHandler(this.TxtSearch_TextChanged);

            // 
            // chkDateFilter
            // 
            this.chkDateFilter.Anchor = AnchorStyles.Left;
            this.chkDateFilter.AutoSize = true;
            this.chkDateFilter.CheckAlign = ContentAlignment.MiddleRight;
            this.tlpFiltres.SetColumnSpan(this.chkDateFilter, 2);
            this.chkDateFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.chkDateFilter.Location = new Point(0, 37);
            this.chkDateFilter.Margin = new Padding(0, 0, 8, 0);
            this.chkDateFilter.Name = "chkDateFilter";
            this.chkDateFilter.Size = new Size(157, 24);
            this.chkDateFilter.TabIndex = 4;
            this.chkDateFilter.Text = "Filtrer par période";
            this.chkDateFilter.UseVisualStyleBackColor = true;
            this.chkDateFilter.CheckedChanged += new EventHandler(this.chkDateFilter_CheckedChanged);

            // 
            // dtpFrom
            // 
            this.dtpFrom.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.dtpFrom.Format = DateTimePickerFormat.Short;
            this.dtpFrom.Location = new Point(878, 38);
            this.dtpFrom.Margin = new Padding(0, 3, 8, 3);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new Size(122, 22);
            this.dtpFrom.TabIndex = 6;
            this.dtpFrom.ValueChanged += new EventHandler(this.dtpFrom_ValueChanged);

            // 
            // lblTo
            // 
            this.lblTo.Anchor = AnchorStyles.Left;
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTo.Location = new Point(1016, 39);
            this.lblTo.Margin = new Padding(8, 0, 6, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new Size(29, 20);
            this.lblTo.TabIndex = 7;
            this.lblTo.Text = "Au";

            // 
            // dtpTo
            // 
            this.dtpTo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.dtpTo.Format = DateTimePickerFormat.Short;
            this.dtpTo.Location = new Point(1088, 38);
            this.dtpTo.Margin = new Padding(0, 3, 8, 3);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new Size(122, 22);
            this.dtpTo.TabIndex = 8;
            this.dtpTo.ValueChanged += new EventHandler(this.dtpTo_ValueChanged);

            // 
            // pnlGridHost
            // 
            this.pnlGridHost.Controls.Add(this.dgvLogs);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new Point(19, 171);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new Size(1242, 373);
            this.pnlGridHost.TabIndex = 2;

            // 
            // dgvLogs
            // 
            this.dgvLogs.AllowUserToAddRows = false;
            this.dgvLogs.AllowUserToDeleteRows = false;
            this.dgvLogs.AllowUserToResizeRows = false;
            this.dgvLogs.ColumnHeadersHeight = 29;
            this.dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLogs.Columns.AddRange(new DataGridViewColumn[] {
                this.colLogDate,
                this.colEntity,
                this.colOperation,
                this.colDetails,
                this.colUsername});
            this.dgvLogs.Dock = DockStyle.Fill;
            this.dgvLogs.Location = new Point(1, 1);
            this.dgvLogs.MultiSelect = false;
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.ReadOnly = true;
            this.dgvLogs.RowHeadersVisible = false;
            this.dgvLogs.RowHeadersWidth = 51;
            this.dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvLogs.Size = new Size(1240, 371);
            this.dgvLogs.TabIndex = 0;
            this.dgvLogs.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvLogs_CellDoubleClick);

            // 
            // colLogDate
            // 
            this.colLogDate.DataPropertyName = "LogDateAffichage";
            this.colLogDate.HeaderText = "Date / heure";
            this.colLogDate.MinimumWidth = 130;
            this.colLogDate.Name = "colLogDate";
            this.colLogDate.ReadOnly = true;
            this.colLogDate.Width = 130;

            // 
            // colEntity
            // 
            this.colEntity.DataPropertyName = "Entity";
            this.colEntity.HeaderText = "Entité";
            this.colEntity.MinimumWidth = 130;
            this.colEntity.Name = "colEntity";
            this.colEntity.ReadOnly = true;
            this.colEntity.Width = 140;

            // 
            // colOperation
            // 
            this.colOperation.DataPropertyName = "Operation";
            this.colOperation.HeaderText = "Opération";
            this.colOperation.MinimumWidth = 120;
            this.colOperation.Name = "colOperation";
            this.colOperation.ReadOnly = true;
            this.colOperation.Width = 120;

            // 
            // colDetails
            // 
            this.colDetails.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.colDetails.DataPropertyName = "Details";
            this.colDetails.HeaderText = "Détails";
            this.colDetails.MinimumWidth = 300;
            this.colDetails.Name = "colDetails";
            this.colDetails.ReadOnly = true;

            // 
            // colUsername
            // 
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.HeaderText = "Utilisateur";
            this.colUsername.MinimumWidth = 150;
            this.colUsername.Name = "colUsername";
            this.colUsername.ReadOnly = true;
            this.colUsername.Width = 160;

            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = DockStyle.Fill;
            this.pnlFooter.Location = new Point(19, 550);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new Size(1242, 42);
            this.pnlFooter.TabIndex = 3;

            // 
            // tlpFooter
            // 
            this.tlpFooter.ColumnCount = 2;
            this.tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            this.tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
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
            this.panelPagination.Size = new Size(801, 36);
            this.panelPagination.TabIndex = 0;

            // 
            // btnNext
            // 
            this.btnNext.Location = new Point(116, 3);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new Size(90, 24);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "Suivant";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new EventHandler(this.BtnNext_Click);

            // 
            // btnPrev
            // 
            this.btnPrev.Location = new Point(20, 3);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new Size(90, 24);
            this.btnPrev.TabIndex = 0;
            this.btnPrev.Text = "Précédent";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new EventHandler(this.BtnPrev_Click);

            // 
            // lblPageInfo
            // 
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Location = new Point(226, 5);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new Size(105, 16);
            this.lblPageInfo.TabIndex = 2;
            this.lblPageInfo.Text = "Page 1 - 0 à 0 / 0";

            // 
            // flpActions
            // 
            this.flpActions.Dock = DockStyle.Fill;
            this.flpActions.FlowDirection = FlowDirection.RightToLeft;
            this.flpActions.Location = new Point(810, 3);
            this.flpActions.Name = "flpActions";
            this.flpActions.Padding = new Padding(0, 1, 0, 0);
            this.flpActions.Size = new Size(429, 36);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;

            // 
            // LogsForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new Size(1080, 544);
            this.Name = "LogsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "MedDeskPRO - Journal d’audit";
            this.Load += new EventHandler(this.LogsForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvLogs)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.panelPagination.ResumeLayout(false);
            this.panelPagination.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}