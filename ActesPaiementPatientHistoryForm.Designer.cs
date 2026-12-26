using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MedDeskPRO.UI.Theming;

namespace MedDeskPRO.UI
{
    partial class ActesPaiementPatientHistoryForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot;
        private Panel pnlHeader;
        private Panel pnlHeaderTop;
        private Label lblTitre;
        private Label lblSousTitre;
        private Panel pnlPatientCard;
        private Label lblPatient;
        private Label lblPatientValeur;

        private Panel pnlBody;
        private TableLayoutPanel tlpBody;
        private Panel pnlContent;
        private TableLayoutPanel tlpContent;

        private Panel pnlSection1;
        private TableLayoutPanel tlpSection1;

        private Panel pnlSection2;
        private TableLayoutPanel tlpSection2;
        private Panel pnlFiltres;
        private TableLayoutPanel tlpFiltres;
        private CheckBox chkFiltreDate;
        private Label lblDu;
        private DateTimePicker dtpDu;
        private Label lblAu;
        private DateTimePicker dtpAu;
        private Button btnRechercher;

        private Panel pnlSection3;
        private TableLayoutPanel tlpSection3;
        private Panel pnlGridHost;
        private DataGridView dgvActes;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private FlowLayoutPanel flpFooterLeft;
        private Label lblCount;
        private Label lblTotalCout;
        private Label lblTotalPaye;
        private Label lblTotalReste;
        private FlowLayoutPanel flpActions;
        private Button btnNouveauPaiement;
        private Button btnFermer;

        private DataGridViewTextBoxColumn colActeId;
        private DataGridViewTextBoxColumn colDateActe;
        private DataGridViewTextBoxColumn colTypeSoins;
        private DataGridViewTextBoxColumn colCoutActe;
        private DataGridViewTextBoxColumn colTotalPaye;
        private DataGridViewTextBoxColumn colReste;
        private DataGridViewButtonColumn colPayer;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();

            this.tlpRoot = new TableLayoutPanel();
            this.pnlHeader = new Panel();
            this.pnlHeaderTop = new Panel();
            this.lblSousTitre = new Label();
            this.lblTitre = new Label();
            this.pnlPatientCard = new Panel();
            this.lblPatientValeur = new Label();
            this.lblPatient = new Label();
            this.pnlBody = new Panel();
            this.tlpBody = new TableLayoutPanel();
            this.pnlContent = new Panel();
            this.tlpContent = new TableLayoutPanel();
            this.pnlSection1 = new Panel();
            this.tlpSection1 = new TableLayoutPanel();
            this.pnlSection2 = new Panel();
            this.tlpSection2 = new TableLayoutPanel();
            this.pnlFiltres = new Panel();
            this.tlpFiltres = new TableLayoutPanel();
            this.chkFiltreDate = new CheckBox();
            this.lblDu = new Label();
            this.dtpDu = new DateTimePicker();
            this.lblAu = new Label();
            this.dtpAu = new DateTimePicker();
            this.btnRechercher = new Button();
            this.pnlSection3 = new Panel();
            this.tlpSection3 = new TableLayoutPanel();
            this.pnlGridHost = new Panel();
            this.dgvActes = new DataGridView();
            this.colActeId = new DataGridViewTextBoxColumn();
            this.colDateActe = new DataGridViewTextBoxColumn();
            this.colTypeSoins = new DataGridViewTextBoxColumn();
            this.colCoutActe = new DataGridViewTextBoxColumn();
            this.colTotalPaye = new DataGridViewTextBoxColumn();
            this.colReste = new DataGridViewTextBoxColumn();
            this.colPayer = new DataGridViewButtonColumn();
            this.pnlFooter = new Panel();
            this.tlpFooter = new TableLayoutPanel();
            this.flpFooterLeft = new FlowLayoutPanel();
            this.lblCount = new Label();
            this.lblTotalCout = new Label();
            this.lblTotalPaye = new Label();
            this.lblTotalReste = new Label();
            this.flpActions = new FlowLayoutPanel();
            this.btnNouveauPaiement = new Button();
            this.btnFermer = new Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderTop.SuspendLayout();
            this.pnlPatientCard.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tlpContent.SuspendLayout();
            this.pnlSection1.SuspendLayout();
            this.tlpSection1.SuspendLayout();
            this.pnlSection2.SuspendLayout();
            this.tlpSection2.SuspendLayout();
            this.pnlFiltres.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.pnlSection3.SuspendLayout();
            this.tlpSection3.SuspendLayout();
            this.pnlGridHost.SuspendLayout();
            ((ISupportInitialize)(this.dgvActes)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.flpFooterLeft.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.SuspendLayout();

            //
            // tlpRoot
            //
            this.tlpRoot.BackColor = Color.Transparent;
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlBody, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlFooter, 0, 2);
            this.tlpRoot.Dock = DockStyle.Fill;
            this.tlpRoot.Location = new Point(0, 0);
            this.tlpRoot.Margin = new Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new Padding(
                UiMetrics.PagePadding,
                UiMetrics.ContentPadding,
                UiMetrics.PagePadding,
                UiMetrics.ContentPadding);
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            this.tlpRoot.Size = new Size(1120, 697);
            this.tlpRoot.TabIndex = 0;

            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.tlpHeaderPlaceholder());
            this.pnlHeader.Dock = DockStyle.Fill;
            this.pnlHeader.Location = new Point(16, 13);
            this.pnlHeader.Margin = new Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new Padding(0);
            this.pnlHeader.Size = new Size(1088, 104);
            this.pnlHeader.TabIndex = 0;

            //
            // pnlHeaderTop
            //
            this.pnlHeaderTop.Controls.Add(this.lblSousTitre);
            this.pnlHeaderTop.Controls.Add(this.lblTitre);
            this.pnlHeaderTop.Dock = DockStyle.Fill;
            this.pnlHeaderTop.Location = new Point(0, 0);
            this.pnlHeaderTop.Margin = new Padding(0);
            this.pnlHeaderTop.Name = "pnlHeaderTop";
            this.pnlHeaderTop.Padding = new Padding(0, 2, UiMetrics.ControlSpacing, 0);
            this.pnlHeaderTop.Size = new Size(720, 104);
            this.pnlHeaderTop.TabIndex = 0;

            //
            // lblSousTitre
            //
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Dock = DockStyle.Bottom;
            this.lblSousTitre.Location = new Point(0, 78);
            this.lblSousTitre.Margin = new Padding(0, 4, 0, 0);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new Size(706, 26);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Consultez les actes restant à régler et déclenchez rapidement un paiement ciblé.";
            this.lblSousTitre.TextAlign = ContentAlignment.MiddleLeft;

            //
            // lblTitre
            //
            this.lblTitre.AutoSize = true;
            this.lblTitre.Dock = DockStyle.Top;
            this.lblTitre.Location = new Point(0, 0);
            this.lblTitre.Margin = new Padding(0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new Size(706, 36);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Actes impayés du patient";
            this.lblTitre.TextAlign = ContentAlignment.MiddleLeft;

            //
            // pnlPatientCard
            //
            this.pnlPatientCard.Controls.Add(this.lblPatientValeur);
            this.pnlPatientCard.Controls.Add(this.lblPatient);
            this.pnlPatientCard.Dock = DockStyle.Fill;
            this.pnlPatientCard.Location = new Point(728, 0);
            this.pnlPatientCard.Margin = new Padding(0);
            this.pnlPatientCard.Name = "pnlPatientCard";
            this.pnlPatientCard.Padding = new Padding(
                UiMetrics.Card.PaddingHorizontal,
                UiMetrics.Card.PaddingVertical,
                UiMetrics.Card.PaddingHorizontal,
                UiMetrics.Card.PaddingVertical);
            this.pnlPatientCard.Size = new Size(360, 104);
            this.pnlPatientCard.TabIndex = 1;

            //
            // lblPatientValeur
            //
            this.lblPatientValeur.AutoEllipsis = true;
            this.lblPatientValeur.Dock = DockStyle.Bottom;
            this.lblPatientValeur.Location = new Point(9, 38);
            this.lblPatientValeur.Margin = new Padding(0);
            this.lblPatientValeur.Name = "lblPatientValeur";
            this.lblPatientValeur.Size = new Size(342, 26);
            this.lblPatientValeur.TabIndex = 1;
            this.lblPatientValeur.Text = "-";
            this.lblPatientValeur.TextAlign = ContentAlignment.MiddleLeft;

            //
            // lblPatient
            //
            this.lblPatient.AutoSize = true;
            this.lblPatient.Dock = DockStyle.Top;
            this.lblPatient.Location = new Point(9, 6);
            this.lblPatient.Margin = new Padding(0);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new Size(342, 24);
            this.lblPatient.TabIndex = 0;
            this.lblPatient.Text = "Patient courant";
            this.lblPatient.TextAlign = ContentAlignment.MiddleLeft;

            //
            // pnlBody
            //
            this.pnlBody.Controls.Add(this.tlpBody);
            this.pnlBody.Dock = DockStyle.Fill;
            this.pnlBody.Location = new Point(16, 121);
            this.pnlBody.Margin = new Padding(0);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new Padding(0);
            this.pnlBody.Size = new Size(1088, 472);
            this.pnlBody.TabIndex = 1;

            //
            // tlpBody
            //
            this.tlpBody.BackColor = Color.Transparent;
            this.tlpBody.ColumnCount = 1;
            this.tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.pnlContent, 0, 0);
            this.tlpBody.Dock = DockStyle.Fill;
            this.tlpBody.Location = new Point(0, 0);
            this.tlpBody.Margin = new Padding(0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpBody.Size = new Size(1088, 472);
            this.tlpBody.TabIndex = 0;

            //
            // pnlContent
            //
            this.pnlContent.Controls.Add(this.tlpContent);
            this.pnlContent.Dock = DockStyle.Fill;
            this.pnlContent.Location = new Point(0, 0);
            this.pnlContent.Margin = new Padding(0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new Padding(0);
            this.pnlContent.Size = new Size(1088, 472);
            this.pnlContent.TabIndex = 0;

            //
            // tlpContent
            //
            this.tlpContent.BackColor = Color.Transparent;
            this.tlpContent.ColumnCount = 1;
            this.tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpContent.Controls.Add(this.pnlSection1, 0, 0);
            this.tlpContent.Controls.Add(this.pnlSection2, 0, 1);
            this.tlpContent.Controls.Add(this.pnlSection3, 0, 2);
            this.tlpContent.Dock = DockStyle.Fill;
            this.tlpContent.Location = new Point(0, 0);
            this.tlpContent.Margin = new Padding(0);
            this.tlpContent.Name = "tlpContent";
            this.tlpContent.RowCount = 3;
            this.tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            this.tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            this.tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpContent.Size = new Size(1088, 472);
            this.tlpContent.TabIndex = 0;

            //
            // pnlSection1
            //
            this.pnlSection1.Controls.Add(this.tlpSection1);
            this.pnlSection1.Dock = DockStyle.Fill;
            this.pnlSection1.Location = new Point(0, 0);
            this.pnlSection1.Margin = new Padding(0, 0, 0, UiMetrics.ControlSpacing);
            this.pnlSection1.Name = "pnlSection1";
            this.pnlSection1.Padding = new Padding(0);
            this.pnlSection1.Size = new Size(1088, 76);
            this.pnlSection1.TabIndex = 0;

            //
            // tlpSection1
            //
            this.tlpSection1.BackColor = Color.Transparent;
            this.tlpSection1.ColumnCount = 1;
            this.tlpSection1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpSection1.Controls.Add(this.pnlPatientCard, 0, 0);
            this.tlpSection1.Dock = DockStyle.Fill;
            this.tlpSection1.Location = new Point(0, 0);
            this.tlpSection1.Margin = new Padding(0);
            this.tlpSection1.Name = "tlpSection1";
            this.tlpSection1.RowCount = 1;
            this.tlpSection1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpSection1.Size = new Size(1088, 76);
            this.tlpSection1.TabIndex = 0;

            //
            // pnlSection2
            //
            this.pnlSection2.Controls.Add(this.tlpSection2);
            this.pnlSection2.Dock = DockStyle.Fill;
            this.pnlSection2.Location = new Point(0, 80);
            this.pnlSection2.Margin = new Padding(0, 0, 0, UiMetrics.ControlSpacing);
            this.pnlSection2.Name = "pnlSection2";
            this.pnlSection2.Padding = new Padding(0);
            this.pnlSection2.Size = new Size(1088, 68);
            this.pnlSection2.TabIndex = 1;

            //
            // tlpSection2
            //
            this.tlpSection2.BackColor = Color.Transparent;
            this.tlpSection2.ColumnCount = 1;
            this.tlpSection2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpSection2.Controls.Add(this.pnlFiltres, 0, 0);
            this.tlpSection2.Dock = DockStyle.Fill;
            this.tlpSection2.Location = new Point(0, 0);
            this.tlpSection2.Margin = new Padding(0);
            this.tlpSection2.Name = "tlpSection2";
            this.tlpSection2.RowCount = 1;
            this.tlpSection2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpSection2.Size = new Size(1088, 68);
            this.tlpSection2.TabIndex = 0;

            //
            // pnlFiltres
            //
            this.pnlFiltres.Controls.Add(this.tlpFiltres);
            this.pnlFiltres.Dock = DockStyle.Fill;
            this.pnlFiltres.Location = new Point(0, 0);
            this.pnlFiltres.Margin = new Padding(0);
            this.pnlFiltres.Name = "pnlFiltres";
            this.pnlFiltres.Padding = new Padding(
                UiMetrics.Panel.PaddingMedium,
                UiMetrics.Panel.PaddingSmall,
                UiMetrics.Panel.PaddingMedium,
                UiMetrics.Panel.PaddingSmall);
            this.pnlFiltres.Size = new Size(1088, 68);
            this.pnlFiltres.TabIndex = 0;

            //
            // tlpFiltres
            //
            this.tlpFiltres.BackColor = Color.Transparent;
            this.tlpFiltres.ColumnCount = 6;
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            this.tlpFiltres.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpFiltres.Controls.Add(this.chkFiltreDate, 0, 0);
            this.tlpFiltres.Controls.Add(this.lblDu, 1, 0);
            this.tlpFiltres.Controls.Add(this.dtpDu, 2, 0);
            this.tlpFiltres.Controls.Add(this.lblAu, 3, 0);
            this.tlpFiltres.Controls.Add(this.dtpAu, 4, 0);
            this.tlpFiltres.Controls.Add(this.btnRechercher, 5, 0);
            this.tlpFiltres.Dock = DockStyle.Fill;
            this.tlpFiltres.Location = new Point(8, 6);
            this.tlpFiltres.Margin = new Padding(0);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.RowCount = 1;
            this.tlpFiltres.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpFiltres.Size = new Size(1072, 56);
            this.tlpFiltres.TabIndex = 0;

            //
            // chkFiltreDate
            //
            this.chkFiltreDate.Anchor = AnchorStyles.Left;
            this.chkFiltreDate.AutoSize = true;
            this.chkFiltreDate.Location = new Point(3, 18);
            this.chkFiltreDate.Margin = new Padding(3, 0, 3, 0);
            this.chkFiltreDate.Name = "chkFiltreDate";
            this.chkFiltreDate.Size = new Size(136, 24);
            this.chkFiltreDate.TabIndex = 0;
            this.chkFiltreDate.Text = "Filtrer par période";
            this.chkFiltreDate.UseVisualStyleBackColor = true;
            this.chkFiltreDate.CheckedChanged += new EventHandler(this.ChkFiltreDateCheckedChanged);

            //
            // lblDu
            //
            this.lblDu.Anchor = AnchorStyles.Right;
            this.lblDu.AutoSize = true;
            this.lblDu.Location = new Point(154, 21);
            this.lblDu.Margin = new Padding(0, 0, UiMetrics.ControlSpacing, 0);
            this.lblDu.Name = "lblDu";
            this.lblDu.Size = new Size(27, 20);
            this.lblDu.TabIndex = 1;
            this.lblDu.Text = "Du";
            this.lblDu.TextAlign = ContentAlignment.MiddleLeft;

            //
            // dtpDu
            //
            this.dtpDu.Anchor = ((AnchorStyles)((AnchorStyles.Left | AnchorStyles.Right)));
            this.dtpDu.Format = DateTimePickerFormat.Short;
            this.dtpDu.Location = new Point(187, 17);
            this.dtpDu.Margin = new Padding(0, 6, UiMetrics.ControlSpacing, 6);
            this.dtpDu.Name = "dtpDu";
            this.dtpDu.Size = new Size(130, 27);
            this.dtpDu.TabIndex = 2;

            //
            // lblAu
            //
            this.lblAu.Anchor = AnchorStyles.Right;
            this.lblAu.AutoSize = true;
            this.lblAu.Location = new Point(361, 21);
            this.lblAu.Margin = new Padding(0, 0, UiMetrics.ControlSpacing, 0);
            this.lblAu.Name = "lblAu";
            this.lblAu.Size = new Size(30, 20);
            this.lblAu.TabIndex = 3;
            this.lblAu.Text = "Au";
            this.lblAu.TextAlign = ContentAlignment.MiddleLeft;

            //
            // dtpAu
            //
            this.dtpAu.Anchor = ((AnchorStyles)((AnchorStyles.Left | AnchorStyles.Right)));
            this.dtpAu.Format = DateTimePickerFormat.Short;
            this.dtpAu.Location = new Point(397, 17);
            this.dtpAu.Margin = new Padding(0, 6, UiMetrics.ControlSpacing, 6);
            this.dtpAu.Name = "dtpAu";
            this.dtpAu.Size = new Size(130, 27);
            this.dtpAu.TabIndex = 4;

            //
            // btnRechercher
            //
            this.btnRechercher.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.btnRechercher.Location = new Point(935, 14);
            this.btnRechercher.Margin = new Padding(0, 0, 0, 0);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new Size(137, UiMetrics.ControlHeight.ButtonSecondary);
            this.btnRechercher.TabIndex = 5;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.UseVisualStyleBackColor = true;
            this.btnRechercher.Click += new EventHandler(this.BtnRechercherClick);

            //
            // pnlSection3
            //
            this.pnlSection3.Controls.Add(this.tlpSection3);
            this.pnlSection3.Dock = DockStyle.Fill;
            this.pnlSection3.Location = new Point(0, 154);
            this.pnlSection3.Margin = new Padding(0);
            this.pnlSection3.Name = "pnlSection3";
            this.pnlSection3.Padding = new Padding(0);
            this.pnlSection3.Size = new Size(1088, 318);
            this.pnlSection3.TabIndex = 2;

            //
            // tlpSection3
            //
            this.tlpSection3.BackColor = Color.Transparent;
            this.tlpSection3.ColumnCount = 1;
            this.tlpSection3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpSection3.Controls.Add(this.pnlGridHost, 0, 0);
            this.tlpSection3.Dock = DockStyle.Fill;
            this.tlpSection3.Location = new Point(0, 0);
            this.tlpSection3.Margin = new Padding(0);
            this.tlpSection3.Name = "tlpSection3";
            this.tlpSection3.RowCount = 1;
            this.tlpSection3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpSection3.Size = new Size(1088, 318);
            this.tlpSection3.TabIndex = 0;

            //
            // pnlGridHost
            //
            this.pnlGridHost.Controls.Add(this.dgvActes);
            this.pnlGridHost.Dock = DockStyle.Fill;
            this.pnlGridHost.Location = new Point(0, 0);
            this.pnlGridHost.Margin = new Padding(0);
            this.pnlGridHost.Name = "pnlGridHost";
            this.pnlGridHost.Padding = new Padding(1);
            this.pnlGridHost.Size = new Size(1088, 318);
            this.pnlGridHost.TabIndex = 0;

            //
            // dgvActes
            //
            this.dgvActes.AllowUserToAddRows = false;
            this.dgvActes.AllowUserToDeleteRows = false;
            this.dgvActes.AllowUserToResizeRows = false;
            this.dgvActes.BorderStyle = BorderStyle.None;
            this.dgvActes.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            this.dgvActes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvActes.Columns.AddRange(new DataGridViewColumn[] {
                this.colActeId,
                this.colDateActe,
                this.colTypeSoins,
                this.colCoutActe,
                this.colTotalPaye,
                this.colReste,
                this.colPayer});
            this.dgvActes.Dock = DockStyle.Fill;
            this.dgvActes.Location = new Point(1, 1);
            this.dgvActes.MultiSelect = false;
            this.dgvActes.Name = "dgvActes";
            this.dgvActes.ReadOnly = true;
            this.dgvActes.RowHeadersVisible = false;
            this.dgvActes.RowHeadersWidth = 51;
            this.dgvActes.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            this.dgvActes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvActes.Size = new Size(1086, 316);
            this.dgvActes.TabIndex = 0;
            this.dgvActes.CellContentClick += new DataGridViewCellEventHandler(this.DgvActesCellContentClick);
            this.dgvActes.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvActesCellDoubleClick);

            //
            // colActeId
            //
            this.colActeId.DataPropertyName = "ActeId";
            this.colActeId.HeaderText = "Acte";
            this.colActeId.MinimumWidth = 60;
            this.colActeId.Name = "colActeId";
            this.colActeId.ReadOnly = true;
            this.colActeId.Width = 70;

            //
            // colDateActe
            //
            this.colDateActe.DataPropertyName = "DateActe";
            this.colDateActe.HeaderText = "Date acte";
            this.colDateActe.MinimumWidth = 95;
            this.colDateActe.Name = "colDateActe";
            this.colDateActe.ReadOnly = true;
            this.colDateActe.Width = 95;

            //
            // colTypeSoins
            //
            this.colTypeSoins.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.colTypeSoins.DataPropertyName = "TypedeSoins";
            this.colTypeSoins.HeaderText = "Type de soins";
            this.colTypeSoins.MinimumWidth = 220;
            this.colTypeSoins.Name = "colTypeSoins";
            this.colTypeSoins.ReadOnly = true;

            //
            // colCoutActe
            //
            this.colCoutActe.DataPropertyName = "CoutActe";
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.NullValue = null;
            this.colCoutActe.DefaultCellStyle = dataGridViewCellStyle1;
            this.colCoutActe.HeaderText = "Coût";
            this.colCoutActe.MinimumWidth = 90;
            this.colCoutActe.Name = "colCoutActe";
            this.colCoutActe.ReadOnly = true;
            this.colCoutActe.Width = 90;

            //
            // colTotalPaye
            //
            this.colTotalPaye.DataPropertyName = "TotalPaye";
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.NullValue = null;
            this.colTotalPaye.DefaultCellStyle = dataGridViewCellStyle2;
            this.colTotalPaye.HeaderText = "Déjà payé";
            this.colTotalPaye.MinimumWidth = 95;
            this.colTotalPaye.Name = "colTotalPaye";
            this.colTotalPaye.ReadOnly = true;
            this.colTotalPaye.Width = 95;

            //
            // colReste
            //
            this.colReste.DataPropertyName = "Reste";
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.colReste.DefaultCellStyle = dataGridViewCellStyle3;
            this.colReste.HeaderText = "Reste";
            this.colReste.MinimumWidth = 90;
            this.colReste.Name = "colReste";
            this.colReste.ReadOnly = true;
            this.colReste.Width = 90;

            //
            // colPayer
            //
            this.colPayer.HeaderText = "Action";
            this.colPayer.MinimumWidth = 90;
            this.colPayer.Name = "colPayer";
            this.colPayer.ReadOnly = true;
            this.colPayer.Text = "Payer";
            this.colPayer.UseColumnTextForButtonValue = true;
            this.colPayer.Width = 90;

            //
            // pnlFooter
            //
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = DockStyle.Fill;
            this.pnlFooter.Location = new Point(16, 601);
            this.pnlFooter.Margin = new Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new Padding(0);
            this.pnlFooter.Size = new Size(1088, 80);
            this.pnlFooter.TabIndex = 2;

            //
            // tlpFooter
            //
            this.tlpFooter.BackColor = Color.Transparent;
            this.tlpFooter.ColumnCount = 2;
            this.tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            this.tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            this.tlpFooter.Controls.Add(this.flpFooterLeft, 0, 0);
            this.tlpFooter.Controls.Add(this.flpActions, 1, 0);
            this.tlpFooter.Dock = DockStyle.Fill;
            this.tlpFooter.Location = new Point(0, 0);
            this.tlpFooter.Margin = new Padding(0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpFooter.Size = new Size(1088, 80);
            this.tlpFooter.TabIndex = 0;

            //
            // flpFooterLeft
            //
            this.flpFooterLeft.Controls.Add(this.lblCount);
            this.flpFooterLeft.Controls.Add(this.lblTotalCout);
            this.flpFooterLeft.Controls.Add(this.lblTotalPaye);
            this.flpFooterLeft.Controls.Add(this.lblTotalReste);
            this.flpFooterLeft.Dock = DockStyle.Fill;
            this.flpFooterLeft.Location = new Point(0, 0);
            this.flpFooterLeft.Margin = new Padding(0);
            this.flpFooterLeft.Name = "flpFooterLeft";
            this.flpFooterLeft.Padding = new Padding(0, UiMetrics.ControlSpacing, 0, 0);
            this.flpFooterLeft.Size = new Size(669, 80);
            this.flpFooterLeft.TabIndex = 0;
            this.flpFooterLeft.WrapContents = true;

            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new Point(3, 6);
            this.lblCount.Margin = new Padding(3, 0, UiMetrics.ControlSpacing * 3, 0);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new Size(96, 20);
            this.lblCount.TabIndex = 0;
            this.lblCount.Text = "0 acte impayé";

            //
            // lblTotalCout
            //
            this.lblTotalCout.AutoSize = true;
            this.lblTotalCout.Location = new Point(117, 6);
            this.lblTotalCout.Margin = new Padding(3, 0, UiMetrics.ControlSpacing * 3, 0);
            this.lblTotalCout.Name = "lblTotalCout";
            this.lblTotalCout.Size = new Size(90, 20);
            this.lblTotalCout.TabIndex = 1;
            this.lblTotalCout.Text = "Coûts 0,00";

            //
            // lblTotalPaye
            //
            this.lblTotalPaye.AutoSize = true;
            this.lblTotalPaye.Location = new Point(225, 6);
            this.lblTotalPaye.Margin = new Padding(3, 0, UiMetrics.ControlSpacing * 3, 0);
            this.lblTotalPaye.Name = "lblTotalPaye";
            this.lblTotalPaye.Size = new Size(117, 20);
            this.lblTotalPaye.TabIndex = 2;
            this.lblTotalPaye.Text = "Déjà payé 0,00";

            //
            // lblTotalReste
            //
            this.lblTotalReste.AutoSize = true;
            this.lblTotalReste.Location = new Point(360, 6);
            this.lblTotalReste.Margin = new Padding(3, 0, UiMetrics.ControlSpacing * 3, 0);
            this.lblTotalReste.Name = "lblTotalReste";
            this.lblTotalReste.Size = new Size(95, 20);
            this.lblTotalReste.TabIndex = 3;
            this.lblTotalReste.Text = "Reste 0,00";

            //
            // flpActions
            //
            this.flpActions.Controls.Add(this.btnNouveauPaiement);
            this.flpActions.Controls.Add(this.btnFermer);
            this.flpActions.Dock = DockStyle.Fill;
            this.flpActions.FlowDirection = FlowDirection.RightToLeft;
            this.flpActions.Location = new Point(675, 0);
            this.flpActions.Margin = new Padding(0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Padding = new Padding(0, UiMetrics.ControlSpacing, 0, 0);
            this.flpActions.Size = new Size(413, 80);
            this.flpActions.TabIndex = 1;
            this.flpActions.WrapContents = false;

            //
            // btnNouveauPaiement
            //
            this.btnNouveauPaiement.Location = new Point(255, 6);
            this.btnNouveauPaiement.Margin = new Padding(0, 3, UiMetrics.ControlSpacing + 4, 3);
            this.btnNouveauPaiement.Name = "btnNouveauPaiement";
            this.btnNouveauPaiement.Size = new Size(158, UiMetrics.ControlHeight.ButtonSecondary);
            this.btnNouveauPaiement.TabIndex = 0;
            this.btnNouveauPaiement.Text = "Nouveau paiement";
            this.btnNouveauPaiement.UseVisualStyleBackColor = true;
            this.btnNouveauPaiement.Click += new EventHandler(this.BtnNouveauPaiementClick);

            //
            // btnFermer
            //
            this.btnFermer.Location = new Point(140, 6);
            this.btnFermer.Margin = new Padding(0, 3, UiMetrics.ControlSpacing + 4, 3);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new Size(105, UiMetrics.ControlHeight.ButtonSecondary);
            this.btnFermer.TabIndex = 1;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new EventHandler(this.BtnFermerClick);

            //
            // ActesPaiementPatientHistoryForm
            //
            // CORRECTIF (même famille de bug que les écrans précédents) : le Designer générait
            // par défaut le couple historique AutoScaleMode.Font / SizeF(8F, 16F), basé sur le
            // ratio de la police système. Or ActesPaiementPatientHistoryForm hérite maintenant
            // de ThemedForm, dont le constructeur impose AutoScaleMode = AutoScaleMode.Dpi.
            // Comme InitializeComponent() s'exécute APRÈS le constructeur de la classe de base,
            // les deux lignes ci-dessous écrasaient ce réglage et ramenaient la Form en mode
            // Font — avec une base 8F,16F incohérente avec le mode Dpi utilisé partout ailleurs
            // dans la bibliothèque de thème (UiDpi.Scale, base DPI standard 96F,96F).
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1120, 697);
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new Size(1026, 616);
            this.Name = "ActesPaiementPatientHistoryForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Paiements patient";

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeaderTop.ResumeLayout(false);
            this.pnlHeaderTop.PerformLayout();
            this.pnlPatientCard.ResumeLayout(false);
            this.pnlPatientCard.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.tlpContent.ResumeLayout(false);
            this.pnlSection1.ResumeLayout(false);
            this.tlpSection1.ResumeLayout(false);
            this.pnlSection2.ResumeLayout(false);
            this.tlpSection2.ResumeLayout(false);
            this.pnlFiltres.ResumeLayout(false);
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.pnlSection3.ResumeLayout(false);
            this.tlpSection3.ResumeLayout(false);
            this.pnlGridHost.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvActes)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.flpFooterLeft.ResumeLayout(false);
            this.flpFooterLeft.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Panel tlpHeaderPlaceholder()
        {
            TableLayoutPanel header = new TableLayoutPanel();
            header.Name = "tlpHeader";
            header.ColumnCount = 2;
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            header.Controls.Add(this.pnlHeaderTop, 0, 0);
            header.Controls.Add(this.pnlPatientCard, 1, 0);
            header.Dock = DockStyle.Fill;
            header.Margin = new Padding(0);
            header.RowCount = 1;
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            return header;
        }

        #endregion
    }
}
