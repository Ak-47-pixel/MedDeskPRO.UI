using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MedDeskPRO.UI.Theming;

namespace MedDeskPRO.UI
{
    partial class ActeFactureListForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot;
        private Panel pnlHeader;
        private Label lblTitre;
        private Label lblSousTitre;

        private Panel pnlFiltres;
        private TableLayoutPanel tlpFiltres;
        private Label lblPatient;
        private Label lblPatientValeur;
        private Button btnChangerPatient;
        private Label lblPraticien;
        private ComboBox cboPraticien;

        private Panel pnlStats;
        private TableLayoutPanel tlpStats;
        private Panel pnlTotalActes;
        private Label lblTotalActes;
        private Label lblTotalActesValeur;
        private Panel pnlTotalCout;
        private Label lblTotalCout;
        private Label lblTotalCoutValeur;
        private Panel pnlTotalPaye;
        private Label lblTotalPaye;
        private Label lblTotalPayeValeur;
        private Panel pnlTotalReste;
        private Label lblTotalReste;
        private Label lblTotalResteValeur;

        private Panel pnlGridHost;
        private DataGridView dgvActes;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel panelPagination;
        private Label lblPageInfo;
        private Button btnPrecedent;
        private Button btnSuivant;
        private FlowLayoutPanel flpActions;
        private Button btnNouveauActe;

        private DataGridViewTextBoxColumn colActeId;
        private DataGridViewTextBoxColumn colDateActe;
        private DataGridViewTextBoxColumn colTypeSoins;
        private DataGridViewImageColumn colStatutPaiement;
        private DataGridViewTextBoxColumn colCoutActe;
        private DataGridViewTextBoxColumn colTotalPaye;
        private DataGridViewTextBoxColumn colReste;
        private DataGridViewTextBoxColumn colMedecinNom;
        private DataGridViewButtonColumn colPayer;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlFiltres = new System.Windows.Forms.Panel();
            this.tlpFiltres = new System.Windows.Forms.TableLayoutPanel();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblPatientValeur = new System.Windows.Forms.Label();
            this.btnChangerPatient = new System.Windows.Forms.Button();
            this.lblPraticien = new System.Windows.Forms.Label();
            this.cboPraticien = new System.Windows.Forms.ComboBox();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTotalActes = new System.Windows.Forms.Panel();
            this.lblTotalActesValeur = new System.Windows.Forms.Label();
            this.lblTotalActes = new System.Windows.Forms.Label();
            this.pnlTotalCout = new System.Windows.Forms.Panel();
            this.lblTotalCoutValeur = new System.Windows.Forms.Label();
            this.lblTotalCout = new System.Windows.Forms.Label();
            this.pnlTotalPaye = new System.Windows.Forms.Panel();
            this.lblTotalPayeValeur = new System.Windows.Forms.Label();
            this.lblTotalPaye = new System.Windows.Forms.Label();
            this.pnlTotalReste = new System.Windows.Forms.Panel();
            this.lblTotalResteValeur = new System.Windows.Forms.Label();
            this.lblTotalReste = new System.Windows.Forms.Label();
            this.pnlGridHost = new System.Windows.Forms.Panel();
            this.dgvActes = new System.Windows.Forms.DataGridView();
            this.colActeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDateActe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeSoins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatutPaiement = new System.Windows.Forms.DataGridViewImageColumn();
            this.colCoutActe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalPaye = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReste = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedecinNom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayer = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.panelPagination = new System.Windows.Forms.Panel();
            this.btnSuivant = new System.Windows.Forms.Button();
            this.btnPrecedent = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNouveauActe = new System.Windows.Forms.Button();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalActes.SuspendLayout();
            this.pnlTotalCout.SuspendLayout();
            this.pnlTotalPaye.SuspendLayout();
            this.pnlTotalReste.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActes)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.panelPagination.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpRoot
            //
            this.tlpRoot.BackColor = System.Drawing.Color.Transparent;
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
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(16, 13, 16, 13);
            this.tlpRoot.RowCount = 5;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpRoot.Size = new System.Drawing.Size(1280, 608);
            this.tlpRoot.TabIndex = 0;
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblSousTitre);
            this.pnlHeader.Controls.Add(this.lblTitre);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(16, 13);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1248, 62);
            this.pnlHeader.TabIndex = 0;
            //
            // lblSousTitre
            //
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSousTitre.Location = new System.Drawing.Point(0, 46);
            this.lblSousTitre.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(444, 16);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Consultez les actes, filtrez par praticien, et gérez les règlements du patient.";
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTitre
            //
            this.lblTitre.AutoSize = true;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitre.Location = new System.Drawing.Point(0, 0);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTitre.Size = new System.Drawing.Size(119, 26);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Actes et facturation";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlFiltres
            //
            this.pnlFiltres.Controls.Add(this.tlpFiltres);
            this.pnlFiltres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFiltres.Location = new System.Drawing.Point(16, 79);
            this.pnlFiltres.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlFiltres.Name = "pnlFiltres";
            this.pnlFiltres.Size = new System.Drawing.Size(1248, 76);
            this.pnlFiltres.TabIndex = 1;
            //
            // tlpFiltres
            //
            this.tlpFiltres.BackColor = System.Drawing.Color.Transparent;
            this.tlpFiltres.ColumnCount = 3;
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 552F));
            this.tlpFiltres.Controls.Add(this.lblPatient, 0, 0);
            this.tlpFiltres.Controls.Add(this.lblPatientValeur, 1, 0);
            this.tlpFiltres.Controls.Add(this.btnChangerPatient, 2, 0);
            this.tlpFiltres.Controls.Add(this.lblPraticien, 0, 1);
            this.tlpFiltres.Controls.Add(this.cboPraticien, 1, 1);
            this.tlpFiltres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFiltres.Location = new System.Drawing.Point(0, 0);
            this.tlpFiltres.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.RowCount = 2;
            this.tlpFiltres.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFiltres.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFiltres.Size = new System.Drawing.Size(1248, 76);
            this.tlpFiltres.TabIndex = 0;
            //
            // lblPatient
            //
            this.lblPatient.AutoSize = true;
            this.lblPatient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPatient.Location = new System.Drawing.Point(0, 0);
            this.lblPatient.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(184, 38);
            this.lblPatient.TabIndex = 0;
            this.lblPatient.Text = "Patient actuel";
            this.lblPatient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPatientValeur
            //
            this.lblPatientValeur.AutoSize = true;
            this.lblPatientValeur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPatientValeur.Location = new System.Drawing.Point(190, 0);
            this.lblPatientValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblPatientValeur.Name = "lblPatientValeur";
            this.lblPatientValeur.Size = new System.Drawing.Size(506, 38);
            this.lblPatientValeur.TabIndex = 1;
            this.lblPatientValeur.Text = "Aucun patient sélectionné";
            this.lblPatientValeur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnChangerPatient
            //
            this.btnChangerPatient.Location = new System.Drawing.Point(696, 6);
            this.btnChangerPatient.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnChangerPatient.Name = "btnChangerPatient";
            this.btnChangerPatient.Size = new System.Drawing.Size(220, 36);
            this.btnChangerPatient.TabIndex = 2;
            this.btnChangerPatient.Text = "Changer patient";
            this.btnChangerPatient.UseVisualStyleBackColor = true;
            this.btnChangerPatient.Click += new System.EventHandler(this.BtnChangerPatient_Click);
            //
            // lblPraticien
            //
            this.lblPraticien.AutoSize = true;
            this.lblPraticien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPraticien.Location = new System.Drawing.Point(0, 38);
            this.lblPraticien.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblPraticien.Name = "lblPraticien";
            this.lblPraticien.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblPraticien.Size = new System.Drawing.Size(184, 38);
            this.lblPraticien.TabIndex = 3;
            this.lblPraticien.Text = "Praticien";
            this.lblPraticien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboPraticien
            //
            this.cboPraticien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPraticien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPraticien.FormattingEnabled = true;
            this.cboPraticien.Location = new System.Drawing.Point(190, 45);
            this.cboPraticien.Margin = new System.Windows.Forms.Padding(0, 6, 6, 6);
            this.cboPraticien.MaxDropDownItems = 20;
            this.cboPraticien.Name = "cboPraticien";
            this.cboPraticien.Size = new System.Drawing.Size(500, 34);
            this.cboPraticien.TabIndex = 4;
            this.cboPraticien.SelectedIndexChanged += new System.EventHandler(this.CboPraticien_SelectedIndexChanged);
            //
            // pnlStats
            //
            this.pnlStats.Controls.Add(this.tlpStats);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStats.Location = new System.Drawing.Point(16, 159);
            this.pnlStats.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(1248, 66);
            this.pnlStats.TabIndex = 2;
            //
            // tlpStats
            //
            this.tlpStats.BackColor = System.Drawing.Color.Transparent;
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.pnlTotalActes, 0, 0);
            this.tlpStats.Controls.Add(this.pnlTotalCout, 1, 0);
            this.tlpStats.Controls.Add(this.pnlTotalPaye, 2, 0);
            this.tlpStats.Controls.Add(this.pnlTotalReste, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStats.Location = new System.Drawing.Point(0, 0);
            this.tlpStats.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1248, 66);
            this.tlpStats.TabIndex = 0;
            //
            // pnlTotalActes
            //
            this.pnlTotalActes.Controls.Add(this.lblTotalActesValeur);
            this.pnlTotalActes.Controls.Add(this.lblTotalActes);
            this.pnlTotalActes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalActes.Location = new System.Drawing.Point(3, 3);
            this.pnlTotalActes.Name = "pnlTotalActes";
            this.pnlTotalActes.Padding = new System.Windows.Forms.Padding(9, 6, 9, 6);
            this.pnlTotalActes.Size = new System.Drawing.Size(306, 60);
            this.pnlTotalActes.TabIndex = 0;
            //
            // lblTotalActesValeur
            //
            this.lblTotalActesValeur.AutoSize = true;
            this.lblTotalActesValeur.Location = new System.Drawing.Point(9, 24);
            this.lblTotalActesValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalActesValeur.Name = "lblTotalActesValeur";
            this.lblTotalActesValeur.Size = new System.Drawing.Size(14, 16);
            this.lblTotalActesValeur.TabIndex = 1;
            this.lblTotalActesValeur.Text = "0";
            //
            // lblTotalActes
            //
            this.lblTotalActes.AutoSize = true;
            this.lblTotalActes.Location = new System.Drawing.Point(9, 6);
            this.lblTotalActes.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalActes.Name = "lblTotalActes";
            this.lblTotalActes.Size = new System.Drawing.Size(92, 16);
            this.lblTotalActes.TabIndex = 0;
            this.lblTotalActes.Text = "Nombre actes";
            //
            // pnlTotalCout
            //
            this.pnlTotalCout.Controls.Add(this.lblTotalCoutValeur);
            this.pnlTotalCout.Controls.Add(this.lblTotalCout);
            this.pnlTotalCout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalCout.Location = new System.Drawing.Point(315, 3);
            this.pnlTotalCout.Name = "pnlTotalCout";
            this.pnlTotalCout.Padding = new System.Windows.Forms.Padding(9, 6, 9, 6);
            this.pnlTotalCout.Size = new System.Drawing.Size(306, 60);
            this.pnlTotalCout.TabIndex = 1;
            //
            // lblTotalCoutValeur
            //
            this.lblTotalCoutValeur.AutoSize = true;
            this.lblTotalCoutValeur.Location = new System.Drawing.Point(9, 24);
            this.lblTotalCoutValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalCoutValeur.Name = "lblTotalCoutValeur";
            this.lblTotalCoutValeur.Size = new System.Drawing.Size(31, 16);
            this.lblTotalCoutValeur.TabIndex = 1;
            this.lblTotalCoutValeur.Text = "0,00";
            //
            // lblTotalCout
            //
            this.lblTotalCout.AutoSize = true;
            this.lblTotalCout.Location = new System.Drawing.Point(9, 6);
            this.lblTotalCout.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalCout.Name = "lblTotalCout";
            this.lblTotalCout.Size = new System.Drawing.Size(66, 16);
            this.lblTotalCout.TabIndex = 0;
            this.lblTotalCout.Text = "Total coût";
            //
            // pnlTotalPaye
            //
            this.pnlTotalPaye.Controls.Add(this.lblTotalPayeValeur);
            this.pnlTotalPaye.Controls.Add(this.lblTotalPaye);
            this.pnlTotalPaye.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalPaye.Location = new System.Drawing.Point(627, 3);
            this.pnlTotalPaye.Name = "pnlTotalPaye";
            this.pnlTotalPaye.Padding = new System.Windows.Forms.Padding(9, 6, 9, 6);
            this.pnlTotalPaye.Size = new System.Drawing.Size(306, 60);
            this.pnlTotalPaye.TabIndex = 2;
            //
            // lblTotalPayeValeur
            //
            this.lblTotalPayeValeur.AutoSize = true;
            this.lblTotalPayeValeur.Location = new System.Drawing.Point(9, 24);
            this.lblTotalPayeValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalPayeValeur.Name = "lblTotalPayeValeur";
            this.lblTotalPayeValeur.Size = new System.Drawing.Size(31, 16);
            this.lblTotalPayeValeur.TabIndex = 1;
            this.lblTotalPayeValeur.Text = "0,00";
            //
            // lblTotalPaye
            //
            this.lblTotalPaye.AutoSize = true;
            this.lblTotalPaye.Location = new System.Drawing.Point(9, 6);
            this.lblTotalPaye.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalPaye.Name = "lblTotalPaye";
            this.lblTotalPaye.Size = new System.Drawing.Size(72, 16);
            this.lblTotalPaye.TabIndex = 0;
            this.lblTotalPaye.Text = "Total payé";
            //
            // pnlTotalReste
            //
            this.pnlTotalReste.Controls.Add(this.lblTotalResteValeur);
            this.pnlTotalReste.Controls.Add(this.lblTotalReste);
            this.pnlTotalReste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalReste.Location = new System.Drawing.Point(939, 3);
            this.pnlTotalReste.Name = "pnlTotalReste";
            this.pnlTotalReste.Padding = new System.Windows.Forms.Padding(9, 6, 9, 6);
            this.pnlTotalReste.Size = new System.Drawing.Size(306, 60);
            this.pnlTotalReste.TabIndex = 3;
            //
            // lblTotalResteValeur
            //
            this.lblTotalResteValeur.AutoSize = true;
            this.lblTotalResteValeur.Location = new System.Drawing.Point(9, 24);
            this.lblTotalResteValeur.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalResteValeur.Name = "lblTotalResteValeur";
            this.lblTotalResteValeur.Size = new System.Drawing.Size(31, 16);
            this.lblTotalResteValeur.TabIndex = 1;
            this.lblTotalResteValeur.Text = "0,00";
            //
            // lblTotalReste
            //
            this.lblTotalReste.AutoSize = true;
            this.lblTotalReste.Location = new System.Drawing.Point(9, 6);
            this.lblTotalReste.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalReste.Name = "lblTotalReste";
            this.lblTotalReste.Size = new System.Drawing.Size(71, 16);
            this.lblTotalReste.TabIndex = 0;
            this.lblTotalReste.Text = "Total reste";
            //
            // pnlGridHost
            //
            this.pnlGridHost.Controls.Add(this.dgvActes);
            this.pnlGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridHost.Location = new System.Drawing.Point(16, 231);
            this.pnlGridHost.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridHost.Size = new System.Drawing.Size(1248, 324);
            this.pnlGridHost.TabIndex = 3;
            //
            // dgvActes
            //
            this.dgvActes.AllowUserToAddRows = false;
            this.dgvActes.AllowUserToDeleteRows = false;
            this.dgvActes.AllowUserToResizeRows = false;
            this.dgvActes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvActes.ColumnHeadersHeight = 32;
            this.dgvActes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvActes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colActeId,
            this.colDateActe,
            this.colTypeSoins,
            this.colStatutPaiement,
            this.colCoutActe,
            this.colTotalPaye,
            this.colReste,
            this.colMedecinNom,
            this.colPayer});
            this.dgvActes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvActes.Location = new System.Drawing.Point(1, 1);
            this.dgvActes.MultiSelect = false;
            this.dgvActes.Name = "dgvActes";
            this.dgvActes.ReadOnly = true;
            this.dgvActes.RowHeadersVisible = false;
            this.dgvActes.RowHeadersWidth = 51;
            this.dgvActes.RowTemplate.Height = 27;
            this.dgvActes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActes.Size = new System.Drawing.Size(1246, 322);
            this.dgvActes.TabIndex = 0;
            this.dgvActes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvActes_CellContentClick);
            this.dgvActes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvActes_CellDoubleClick);
            this.dgvActes.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvActes_CellFormatting);
            this.dgvActes.SelectionChanged += new System.EventHandler(this.DgvActes_SelectionChanged);
            this.dgvActes.Resize += new System.EventHandler(this.DgvActes_Resize);
            //
            // colActeId
            //
            this.colActeId.DataPropertyName = "ActeId";
            this.colActeId.HeaderText = "Acte";
            this.colActeId.MinimumWidth = 58;
            this.colActeId.Name = "colActeId";
            this.colActeId.ReadOnly = true;
            this.colActeId.Visible = false;
            this.colActeId.Width = 60;
            //
            // colDateActe
            //
            this.colDateActe.DataPropertyName = "DateAffichage";
            this.colDateActe.HeaderText = "Date acte";
            this.colDateActe.MinimumWidth = 90;
            this.colDateActe.Name = "colDateActe";
            this.colDateActe.ReadOnly = true;
            this.colDateActe.Width = 95;
            //
            // colTypeSoins
            //
            this.colTypeSoins.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTypeSoins.DataPropertyName = "TypedeSoins";
            this.colTypeSoins.FillWeight = 60F;
            this.colTypeSoins.HeaderText = "Type de soins";
            this.colTypeSoins.MinimumWidth = 180;
            this.colTypeSoins.Name = "colTypeSoins";
            this.colTypeSoins.ReadOnly = true;
            //
            // colStatutPaiement
            //
            this.colStatutPaiement.HeaderText = "Statut";
            this.colStatutPaiement.MinimumWidth = 64;
            this.colStatutPaiement.Name = "colStatutPaiement";
            this.colStatutPaiement.ReadOnly = true;
            this.colStatutPaiement.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colStatutPaiement.Width = 65;
            //
            // colCoutActe
            //
            this.colCoutActe.DataPropertyName = "CoutActe";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N2";
            this.colCoutActe.DefaultCellStyle = dataGridViewCellStyle1;
            this.colCoutActe.HeaderText = "Coût";
            this.colCoutActe.MinimumWidth = 100;
            this.colCoutActe.Name = "colCoutActe";
            this.colCoutActe.ReadOnly = true;
            this.colCoutActe.Width = 125;
            //
            // colTotalPaye
            //
            this.colTotalPaye.DataPropertyName = "TotalPaye";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            this.colTotalPaye.DefaultCellStyle = dataGridViewCellStyle2;
            this.colTotalPaye.HeaderText = "Déjà payé";
            this.colTotalPaye.MinimumWidth = 100;
            this.colTotalPaye.Name = "colTotalPaye";
            this.colTotalPaye.ReadOnly = true;
            this.colTotalPaye.Width = 125;
            //
            // colReste
            //
            this.colReste.DataPropertyName = "Reste";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            this.colReste.DefaultCellStyle = dataGridViewCellStyle3;
            this.colReste.HeaderText = "Reste";
            this.colReste.MinimumWidth = 100;
            this.colReste.Name = "colReste";
            this.colReste.ReadOnly = true;
            this.colReste.Width = 125;
            //
            // colMedecinNom
            //
            this.colMedecinNom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMedecinNom.DataPropertyName = "MedecinNom";
            this.colMedecinNom.FillWeight = 40F;
            this.colMedecinNom.HeaderText = "Médecin";
            this.colMedecinNom.MinimumWidth = 130;
            this.colMedecinNom.Name = "colMedecinNom";
            this.colMedecinNom.ReadOnly = true;
            //
            // colPayer
            //
            this.colPayer.HeaderText = "Action";
            this.colPayer.MinimumWidth = 78;
            this.colPayer.Name = "colPayer";
            this.colPayer.ReadOnly = true;
            this.colPayer.Text = "Payer";
            this.colPayer.UseColumnTextForButtonValue = true;
            this.colPayer.Width = 85;
            //
            // pnlFooter
            //
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(16, 555);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1248, 40);
            this.pnlFooter.TabIndex = 4;
            //
            // tlpFooter
            //
            this.tlpFooter.BackColor = System.Drawing.Color.Transparent;
            this.tlpFooter.ColumnCount = 2;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpFooter.Controls.Add(this.panelPagination, 0, 0);
            this.tlpFooter.Controls.Add(this.flpActions, 1, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(0, 0);
            this.tlpFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(1248, 40);
            this.tlpFooter.TabIndex = 0;
            //
            // panelPagination
            //
            this.panelPagination.Controls.Add(this.btnSuivant);
            this.panelPagination.Controls.Add(this.btnPrecedent);
            this.panelPagination.Controls.Add(this.lblPageInfo);
            this.panelPagination.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPagination.Location = new System.Drawing.Point(0, 0);
            this.panelPagination.Margin = new System.Windows.Forms.Padding(0);
            this.panelPagination.Name = "panelPagination";
            this.panelPagination.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.panelPagination.Size = new System.Drawing.Size(873, 40);
            this.panelPagination.TabIndex = 0;
            //
            // btnSuivant
            //
            this.btnSuivant.Location = new System.Drawing.Point(114, 3);
            this.btnSuivant.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.btnSuivant.Name = "btnSuivant";
            this.btnSuivant.Size = new System.Drawing.Size(100, 26);
            this.btnSuivant.TabIndex = 2;
            this.btnSuivant.Text = "Suivant";
            this.btnSuivant.UseVisualStyleBackColor = true;
            this.btnSuivant.Click += new System.EventHandler(this.BtnSuivant_Click);
            //
            // btnPrecedent
            //
            this.btnPrecedent.Location = new System.Drawing.Point(6, 3);
            this.btnPrecedent.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.btnPrecedent.Name = "btnPrecedent";
            this.btnPrecedent.Size = new System.Drawing.Size(100, 26);
            this.btnPrecedent.TabIndex = 1;
            this.btnPrecedent.Text = "Précédent";
            this.btnPrecedent.UseVisualStyleBackColor = true;
            this.btnPrecedent.Click += new System.EventHandler(this.BtnPrecedent_Click);
            //
            // lblPageInfo
            //
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Location = new System.Drawing.Point(249, 8);
            this.lblPageInfo.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(50, 16);
            this.lblPageInfo.TabIndex = 0;
            this.lblPageInfo.Text = "Page 0";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flpActions
            //
            this.flpActions.Controls.Add(this.btnNouveauActe);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpActions.Location = new System.Drawing.Point(873, 0);
            this.flpActions.Margin = new System.Windows.Forms.Padding(0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.flpActions.Size = new System.Drawing.Size(375, 40);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;
            //
            // btnNouveauActe
            //
            this.btnNouveauActe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNouveauActe.Location = new System.Drawing.Point(191, 8);
            this.btnNouveauActe.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.btnNouveauActe.Name = "btnNouveauActe";
            this.btnNouveauActe.Size = new System.Drawing.Size(184, 26);
            this.btnNouveauActe.TabIndex = 0;
            this.btnNouveauActe.Text = "Nouvel acte";
            this.btnNouveauActe.UseVisualStyleBackColor = true;
            this.btnNouveauActe.Click += new System.EventHandler(this.BtnNouveauActe_Click);
            //
            // ActeFactureListForm
            //
            // CORRECTIF (même famille de bug que MainForm / ActeFactureEditForm) : le Designer
            // générait par défaut le couple historique AutoScaleMode.Font / SizeF(8F, 16F), basé
            // sur le ratio de la police système. Or ActeFactureListForm hérite maintenant de
            // ThemedForm, dont le constructeur impose AutoScaleMode = AutoScaleMode.Dpi. Comme
            // InitializeComponent() s'exécute APRÈS le constructeur de la classe de base, les
            // deux lignes ci-dessous écrasaient ce réglage et ramenaient la Form en mode Font —
            // avec une base 8F,16F incohérente avec le mode Dpi utilisé partout ailleurs dans la
            // bibliothèque de thème (UiDpi.Scale, base DPI standard 96F,96F). Particulièrement
            // sensible ici : cet écran héberge une DataGridView dont les largeurs de colonnes et
            // la hauteur des lignes sont recalculées par code (AppliquerLargeursColonnesSelonResolution,
            // ConfigurerGrilleStructure) via UiDpi.Scale — un contexte DPI incohérent au niveau de
            // la Form aurait faussé ces calculs sur tout poste à DPI non standard (125 %, 150 %, etc.).
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1280, 608);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(0);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1080, 544);
            this.Name = "ActeFactureListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Actes";
            this.Load += new System.EventHandler(this.ActeFactureListForm_Load);
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalActes.ResumeLayout(false);
            this.pnlTotalActes.PerformLayout();
            this.pnlTotalCout.ResumeLayout(false);
            this.pnlTotalCout.PerformLayout();
            this.pnlTotalPaye.ResumeLayout(false);
            this.pnlTotalPaye.PerformLayout();
            this.pnlTotalReste.ResumeLayout(false);
            this.pnlTotalReste.PerformLayout();
            this.pnlGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActes)).EndInit();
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
