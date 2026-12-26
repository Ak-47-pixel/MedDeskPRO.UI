using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MedDeskPRO.UI.Theming;

namespace MedDeskPRO.UI
{
    partial class FactureGlobaleManagementForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot;
        private Panel pnlHeader;
        private TableLayoutPanel tlpHeader;
        private Label lblTitre;
        private Label lblSousTitre;
        private Panel pnlHeaderDivider;

        private Panel pnlBody;
        private TableLayoutPanel tlpBody;
        private Panel pnlContent;
        private TableLayoutPanel tlpContent;

        private Panel pnlSection1;
        private TableLayoutPanel tlpSection1;
        private GroupBox grpContext;
        private TableLayoutPanel tableLayoutPanelContext;
        private Label lblPatient;
        private TextBox txtPatient;

        private Panel pnlSection2;
        private TableLayoutPanel tlpSection2;
        private GroupBox grpDetails;
        private TableLayoutPanel tableLayoutPanelDetails;
        private Label lblLibelle;
        private TextBox txtLibelle;
        private Label lblStatut;
        private TextBox txtStatut;
        private Label lblDateCreation;
        private TextBox txtDateCreation;
        private Label lblTotalCout;
        private TextBox txtTotalCout;
        private Label lblTotalPayer;
        private TextBox txtTotalPayer;
        private Label lblTotalReste;
        private TextBox txtTotalReste;

        private Panel pnlSection3;
        private TableLayoutPanel tlpSection3;
        private GroupBox grpActes;
        private DataGridView dgvActes;
        private DataGridViewTextBoxColumn colActeDate;
        private DataGridViewTextBoxColumn colActeLibelle;
        private DataGridViewTextBoxColumn colActeMedecin;
        private DataGridViewTextBoxColumn colActeMontant;
        private DataGridViewTextBoxColumn colActePaye;
        private DataGridViewTextBoxColumn colActeReste;
        private DataGridViewTextBoxColumn colActeStatut;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Panel pnlBottomActions;
        private FlowLayoutPanel flpActions;
        private Button btnRenommer;
        private Button btnImprimer;
        private Button btnFermer;
        private Panel pnlFooterDivider;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                    components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();

            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlHeaderDivider = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tlpContent = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSection1 = new System.Windows.Forms.Panel();
            this.tlpSection1 = new System.Windows.Forms.TableLayoutPanel();
            this.grpContext = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelContext = new System.Windows.Forms.TableLayoutPanel();
            this.lblPatient = new System.Windows.Forms.Label();
            this.txtPatient = new System.Windows.Forms.TextBox();
            this.pnlSection2 = new System.Windows.Forms.Panel();
            this.tlpSection2 = new System.Windows.Forms.TableLayoutPanel();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelDetails = new System.Windows.Forms.TableLayoutPanel();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelle = new System.Windows.Forms.TextBox();
            this.lblStatut = new System.Windows.Forms.Label();
            this.txtStatut = new System.Windows.Forms.TextBox();
            this.lblDateCreation = new System.Windows.Forms.Label();
            this.txtDateCreation = new System.Windows.Forms.TextBox();
            this.lblTotalCout = new System.Windows.Forms.Label();
            this.txtTotalCout = new System.Windows.Forms.TextBox();
            this.lblTotalPayer = new System.Windows.Forms.Label();
            this.txtTotalPayer = new System.Windows.Forms.TextBox();
            this.lblTotalReste = new System.Windows.Forms.Label();
            this.txtTotalReste = new System.Windows.Forms.TextBox();
            this.pnlSection3 = new System.Windows.Forms.Panel();
            this.tlpSection3 = new System.Windows.Forms.TableLayoutPanel();
            this.grpActes = new System.Windows.Forms.GroupBox();
            this.dgvActes = new System.Windows.Forms.DataGridView();
            this.colActeDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActeLibelle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActeMedecin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActeMontant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActePaye = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActeReste = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActeStatut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBottomActions = new System.Windows.Forms.Panel();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRenommer = new System.Windows.Forms.Button();
            this.btnImprimer = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.pnlFooterDivider = new System.Windows.Forms.Panel();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tlpContent.SuspendLayout();
            this.pnlSection1.SuspendLayout();
            this.tlpSection1.SuspendLayout();
            this.grpContext.SuspendLayout();
            this.tableLayoutPanelContext.SuspendLayout();
            this.pnlSection2.SuspendLayout();
            this.tlpSection2.SuspendLayout();
            this.grpDetails.SuspendLayout();
            this.tableLayoutPanelDetails.SuspendLayout();
            this.pnlSection3.SuspendLayout();
            this.tlpSection3.SuspendLayout();
            this.grpActes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActes)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.pnlBottomActions.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.SuspendLayout();

            // 
            // tlpRoot
            // 
            this.tlpRoot.BackColor = System.Drawing.Color.Transparent;
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlBody, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlFooter, 0, 2);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpRoot.Size = new System.Drawing.Size(1262, 620);
            this.tlpRoot.TabIndex = 0;

            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Controls.Add(this.pnlHeaderDivider);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(12, 6, 12, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1262, 64);
            this.pnlHeader.TabIndex = 0;

            // 
            // tlpHeader
            // 
            this.tlpHeader.BackColor = System.Drawing.Color.Transparent;
            this.tlpHeader.ColumnCount = 1;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Controls.Add(this.lblTitre, 0, 0);
            this.tlpHeader.Controls.Add(this.lblSousTitre, 0, 1);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(12, 6);
            this.tlpHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 2;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(1238, 57);
            this.tlpHeader.TabIndex = 0;

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.Location = new System.Drawing.Point(0, 0);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(1238, 28);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Facture globale";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoEllipsis = true;
            this.lblSousTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSousTitre.Location = new System.Drawing.Point(0, 31);
            this.lblSousTitre.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(1238, 26);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Vue synthétique des actes, coûts et paiements.";
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlHeaderDivider
            // 
            this.pnlHeaderDivider.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeaderDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderDivider.Location = new System.Drawing.Point(12, 62);
            this.pnlHeaderDivider.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeaderDivider.Name = "pnlHeaderDivider";
            this.pnlHeaderDivider.Size = new System.Drawing.Size(1238, 1);
            this.pnlHeaderDivider.TabIndex = 1;

            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.tlpBody);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 64);
            this.pnlBody.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlBody.Size = new System.Drawing.Size(1262, 500);
            this.pnlBody.TabIndex = 1;

            // 
            // tlpBody
            // 
            this.tlpBody.BackColor = System.Drawing.Color.Transparent;
            this.tlpBody.ColumnCount = 1;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.pnlContent, 0, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(16, 12);
            this.tlpBody.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Size = new System.Drawing.Size(1230, 476);
            this.tlpBody.TabIndex = 0;

            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.tlpContent);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1230, 476);
            this.pnlContent.TabIndex = 0;

            // 
            // tlpContent
            // 
            this.tlpContent.BackColor = System.Drawing.Color.Transparent;
            this.tlpContent.ColumnCount = 1;
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Controls.Add(this.pnlSection1, 0, 0);
            this.tlpContent.Controls.Add(this.pnlSection2, 0, 1);
            this.tlpContent.Controls.Add(this.pnlSection3, 0, 2);
            this.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContent.Location = new System.Drawing.Point(0, 0);
            this.tlpContent.Margin = new System.Windows.Forms.Padding(0);
            this.tlpContent.Name = "tlpContent";
            this.tlpContent.RowCount = 3;
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Size = new System.Drawing.Size(1230, 476);
            this.tlpContent.TabIndex = 0;

            // 
            // pnlSection1
            // 
            this.pnlSection1.Controls.Add(this.tlpSection1);
            this.pnlSection1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection1.Location = new System.Drawing.Point(0, 0);
            this.pnlSection1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlSection1.Name = "pnlSection1";
            this.pnlSection1.Size = new System.Drawing.Size(1230, 90);
            this.pnlSection1.TabIndex = 0;

            // 
            // tlpSection1
            // 
            this.tlpSection1.BackColor = System.Drawing.Color.Transparent;
            this.tlpSection1.ColumnCount = 1;
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection1.Controls.Add(this.grpContext, 0, 0);
            this.tlpSection1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection1.Location = new System.Drawing.Point(0, 0);
            this.tlpSection1.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSection1.Name = "tlpSection1";
            this.tlpSection1.RowCount = 1;
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection1.Size = new System.Drawing.Size(1230, 90);
            this.tlpSection1.TabIndex = 0;

            // 
            // grpContext
            // 
            this.grpContext.Controls.Add(this.tableLayoutPanelContext);
            this.grpContext.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpContext.Location = new System.Drawing.Point(0, 0);
            this.grpContext.Margin = new System.Windows.Forms.Padding(0);
            this.grpContext.Name = "grpContext";
            this.grpContext.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.grpContext.Size = new System.Drawing.Size(1230, 90);
            this.grpContext.TabIndex = 0;
            this.grpContext.TabStop = false;
            this.grpContext.Text = "Contexte patient";

            // 
            // tableLayoutPanelContext
            // 
            this.tableLayoutPanelContext.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanelContext.ColumnCount = 2;
            this.tableLayoutPanelContext.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanelContext.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelContext.Controls.Add(this.lblPatient, 0, 0);
            this.tableLayoutPanelContext.Controls.Add(this.txtPatient, 1, 0);
            this.tableLayoutPanelContext.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelContext.Location = new System.Drawing.Point(10, 22);
            this.tableLayoutPanelContext.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanelContext.Name = "tableLayoutPanelContext";
            this.tableLayoutPanelContext.RowCount = 1;
            this.tableLayoutPanelContext.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelContext.Size = new System.Drawing.Size(1210, 58);
            this.tableLayoutPanelContext.TabIndex = 0;

            // 
            // lblPatient
            // 
            this.lblPatient.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(3, 21);
            this.lblPatient.Margin = new System.Windows.Forms.Padding(3, 0, 6, 0);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(48, 16);
            this.lblPatient.TabIndex = 0;
            this.lblPatient.Text = "Patient";
            this.lblPatient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtPatient
            // 
            this.txtPatient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPatient.Location = new System.Drawing.Point(130, 18);
            this.txtPatient.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.txtPatient.Name = "txtPatient";
            this.txtPatient.ReadOnly = true;
            this.txtPatient.Size = new System.Drawing.Size(1080, 22);
            this.txtPatient.TabIndex = 1;

            // 
            // pnlSection2
            // 
            this.pnlSection2.Controls.Add(this.tlpSection2);
            this.pnlSection2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection2.Location = new System.Drawing.Point(0, 100);
            this.pnlSection2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlSection2.Name = "pnlSection2";
            this.pnlSection2.Size = new System.Drawing.Size(1230, 130);
            this.pnlSection2.TabIndex = 1;

            // 
            // tlpSection2
            // 
            this.tlpSection2.BackColor = System.Drawing.Color.Transparent;
            this.tlpSection2.ColumnCount = 1;
            this.tlpSection2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection2.Controls.Add(this.grpDetails, 0, 0);
            this.tlpSection2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection2.Location = new System.Drawing.Point(0, 0);
            this.tlpSection2.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSection2.Name = "tlpSection2";
            this.tlpSection2.RowCount = 1;
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection2.Size = new System.Drawing.Size(1230, 130);
            this.tlpSection2.TabIndex = 0;

            // 
            // grpDetails
            // 
            this.grpDetails.Controls.Add(this.tableLayoutPanelDetails);
            this.grpDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetails.Location = new System.Drawing.Point(0, 0);
            this.grpDetails.Margin = new System.Windows.Forms.Padding(0);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Padding = new System.Windows.Forms.Padding(10, 4, 10, 8);
            this.grpDetails.Size = new System.Drawing.Size(1230, 130);
            this.grpDetails.TabIndex = 0;
            this.grpDetails.TabStop = false;

            // 
            // tableLayoutPanelDetails
            // 
            this.tableLayoutPanelDetails.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanelDetails.ColumnCount = 6;
            this.tableLayoutPanelDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanelDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanelDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanelDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tableLayoutPanelDetails.Controls.Add(this.lblLibelle, 0, 0);
            this.tableLayoutPanelDetails.Controls.Add(this.txtLibelle, 1, 0);
            this.tableLayoutPanelDetails.Controls.Add(this.lblStatut, 2, 0);
            this.tableLayoutPanelDetails.Controls.Add(this.txtStatut, 3, 0);
            this.tableLayoutPanelDetails.Controls.Add(this.lblDateCreation, 4, 0);
            this.tableLayoutPanelDetails.Controls.Add(this.txtDateCreation, 5, 0);
            this.tableLayoutPanelDetails.Controls.Add(this.lblTotalCout, 0, 1);
            this.tableLayoutPanelDetails.Controls.Add(this.txtTotalCout, 1, 1);
            this.tableLayoutPanelDetails.Controls.Add(this.lblTotalPayer, 2, 1);
            this.tableLayoutPanelDetails.Controls.Add(this.txtTotalPayer, 3, 1);
            this.tableLayoutPanelDetails.Controls.Add(this.lblTotalReste, 4, 1);
            this.tableLayoutPanelDetails.Controls.Add(this.txtTotalReste, 5, 1);
            this.tableLayoutPanelDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelDetails.Location = new System.Drawing.Point(10, 20);
            this.tableLayoutPanelDetails.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanelDetails.Name = "tableLayoutPanelDetails";
            this.tableLayoutPanelDetails.RowCount = 2;
            this.tableLayoutPanelDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelDetails.Size = new System.Drawing.Size(1210, 102);
            this.tableLayoutPanelDetails.TabIndex = 0;

            // 
            // lblLibelle
            // 
            this.lblLibelle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLibelle.AutoSize = true;
            this.lblLibelle.Location = new System.Drawing.Point(3, 11);
            this.lblLibelle.Margin = new System.Windows.Forms.Padding(3, 0, 6, 0);
            this.lblLibelle.Name = "lblLibelle";
            this.lblLibelle.Size = new System.Drawing.Size(47, 16);
            this.lblLibelle.TabIndex = 0;
            this.lblLibelle.Text = "Libellé";
            this.lblLibelle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtLibelle
            // 
            this.txtLibelle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLibelle.Location = new System.Drawing.Point(130, 8);
            this.txtLibelle.Margin = new System.Windows.Forms.Padding(0, 5, 8, 5);
            this.txtLibelle.Name = "txtLibelle";
            this.txtLibelle.Size = new System.Drawing.Size(324, 22);
            this.txtLibelle.TabIndex = 1;

            // 
            // lblStatut
            // 
            this.lblStatut.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblStatut.AutoSize = true;
            this.lblStatut.Location = new System.Drawing.Point(462, 11);
            this.lblStatut.Margin = new System.Windows.Forms.Padding(3, 0, 6, 0);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(40, 16);
            this.lblStatut.TabIndex = 2;
            this.lblStatut.Text = "Statut";
            this.lblStatut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtStatut
            // 
            this.txtStatut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStatut.Location = new System.Drawing.Point(592, 8);
            this.txtStatut.Margin = new System.Windows.Forms.Padding(0, 5, 8, 5);
            this.txtStatut.Name = "txtStatut";
            this.txtStatut.ReadOnly = true;
            this.txtStatut.Size = new System.Drawing.Size(324, 22);
            this.txtStatut.TabIndex = 3;

            // 
            // lblDateCreation
            // 
            this.lblDateCreation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDateCreation.AutoSize = true;
            this.lblDateCreation.Location = new System.Drawing.Point(924, 11);
            this.lblDateCreation.Margin = new System.Windows.Forms.Padding(3, 0, 6, 0);
            this.lblDateCreation.Name = "lblDateCreation";
            this.lblDateCreation.Size = new System.Drawing.Size(87, 16);
            this.lblDateCreation.TabIndex = 4;
            this.lblDateCreation.Text = "Date création";
            this.lblDateCreation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtDateCreation
            // 
            this.txtDateCreation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDateCreation.Location = new System.Drawing.Point(1020, 8);
            this.txtDateCreation.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtDateCreation.Name = "txtDateCreation";
            this.txtDateCreation.ReadOnly = true;
            this.txtDateCreation.Size = new System.Drawing.Size(190, 22);
            this.txtDateCreation.TabIndex = 5;

            // 
            // lblTotalCout
            // 
            this.lblTotalCout.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalCout.AutoSize = true;
            this.lblTotalCout.Location = new System.Drawing.Point(3, 62);
            this.lblTotalCout.Margin = new System.Windows.Forms.Padding(3, 0, 6, 0);
            this.lblTotalCout.Name = "lblTotalCout";
            this.lblTotalCout.Size = new System.Drawing.Size(66, 16);
            this.lblTotalCout.TabIndex = 6;
            this.lblTotalCout.Text = "Total coût";
            this.lblTotalCout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtTotalCout
            // 
            this.txtTotalCout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalCout.Location = new System.Drawing.Point(130, 59);
            this.txtTotalCout.Margin = new System.Windows.Forms.Padding(0, 5, 8, 5);
            this.txtTotalCout.Name = "txtTotalCout";
            this.txtTotalCout.ReadOnly = true;
            this.txtTotalCout.Size = new System.Drawing.Size(324, 22);
            this.txtTotalCout.TabIndex = 7;

            // 
            // lblTotalPayer
            // 
            this.lblTotalPayer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalPayer.AutoSize = true;
            this.lblTotalPayer.Location = new System.Drawing.Point(462, 62);
            this.lblTotalPayer.Margin = new System.Windows.Forms.Padding(3, 0, 6, 0);
            this.lblTotalPayer.Name = "lblTotalPayer";
            this.lblTotalPayer.Size = new System.Drawing.Size(72, 16);
            this.lblTotalPayer.TabIndex = 8;
            this.lblTotalPayer.Text = "Total payé";
            this.lblTotalPayer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtTotalPayer
            // 
            this.txtTotalPayer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalPayer.Location = new System.Drawing.Point(592, 59);
            this.txtTotalPayer.Margin = new System.Windows.Forms.Padding(0, 5, 8, 5);
            this.txtTotalPayer.Name = "txtTotalPayer";
            this.txtTotalPayer.ReadOnly = true;
            this.txtTotalPayer.Size = new System.Drawing.Size(324, 22);
            this.txtTotalPayer.TabIndex = 9;

            // 
            // lblTotalReste
            // 
            this.lblTotalReste.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalReste.AutoSize = true;
            this.lblTotalReste.Location = new System.Drawing.Point(924, 62);
            this.lblTotalReste.Margin = new System.Windows.Forms.Padding(3, 0, 6, 0);
            this.lblTotalReste.Name = "lblTotalReste";
            this.lblTotalReste.Size = new System.Drawing.Size(71, 16);
            this.lblTotalReste.TabIndex = 10;
            this.lblTotalReste.Text = "Total reste";
            this.lblTotalReste.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtTotalReste
            // 
            this.txtTotalReste.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalReste.Location = new System.Drawing.Point(1020, 59);
            this.txtTotalReste.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtTotalReste.Name = "txtTotalReste";
            this.txtTotalReste.ReadOnly = true;
            this.txtTotalReste.Size = new System.Drawing.Size(190, 22);
            this.txtTotalReste.TabIndex = 11;

            // 
            // pnlSection3
            // 
            this.pnlSection3.Controls.Add(this.tlpSection3);
            this.pnlSection3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection3.Location = new System.Drawing.Point(0, 250);
            this.pnlSection3.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSection3.Name = "pnlSection3";
            this.pnlSection3.Size = new System.Drawing.Size(1230, 226);
            this.pnlSection3.TabIndex = 2;

            // 
            // tlpSection3
            // 
            this.tlpSection3.BackColor = System.Drawing.Color.Transparent;
            this.tlpSection3.ColumnCount = 1;
            this.tlpSection3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection3.Controls.Add(this.grpActes, 0, 0);
            this.tlpSection3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection3.Location = new System.Drawing.Point(0, 0);
            this.tlpSection3.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSection3.Name = "tlpSection3";
            this.tlpSection3.RowCount = 1;
            this.tlpSection3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection3.Size = new System.Drawing.Size(1230, 226);
            this.tlpSection3.TabIndex = 0;

            // 
            // grpActes
            // 
            this.grpActes.Controls.Add(this.dgvActes);
            this.grpActes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpActes.Location = new System.Drawing.Point(0, 0);
            this.grpActes.Margin = new System.Windows.Forms.Padding(0);
            this.grpActes.Name = "grpActes";
            this.grpActes.Padding = new System.Windows.Forms.Padding(10, 4, 10, 8);
            this.grpActes.Size = new System.Drawing.Size(1230, 226);
            this.grpActes.TabIndex = 0;
            this.grpActes.TabStop = false;
            this.grpActes.Text = "Actes rattachés";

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
            this.colActeDate,
            this.colActeLibelle,
            this.colActeMedecin,
            this.colActeMontant,
            this.colActePaye,
            this.colActeReste,
            this.colActeStatut});
            this.dgvActes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvActes.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvActes.Location = new System.Drawing.Point(10, 22);
            this.dgvActes.Margin = new System.Windows.Forms.Padding(0);
            this.dgvActes.MultiSelect = false;
            this.dgvActes.Name = "dgvActes";
            this.dgvActes.ReadOnly = true;
            this.dgvActes.RowHeadersVisible = false;
            this.dgvActes.RowHeadersWidth = 51;
            this.dgvActes.RowTemplate.Height = 27;
            this.dgvActes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActes.Size = new System.Drawing.Size(1210, 196);
            this.dgvActes.TabIndex = 0;
            this.dgvActes.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvActesCellFormatting);
            this.dgvActes.SelectionChanged += new System.EventHandler(this.DgvActesSelectionChanged);

            // 
            // colActeDate
            // 
            this.colActeDate.DataPropertyName = "DateActe";
            dataGridViewCellStyle21.Format = "ddMMyyyy";
            this.colActeDate.DefaultCellStyle = dataGridViewCellStyle21;
            this.colActeDate.FillWeight = 95F;
            this.colActeDate.HeaderText = "Date";
            this.colActeDate.MinimumWidth = 85;
            this.colActeDate.Name = "colActeDate";
            this.colActeDate.ReadOnly = true;
            this.colActeDate.Width = 95;

            // 
            // colActeLibelle
            // 
            this.colActeLibelle.DataPropertyName = "TypedeSoins";
            this.colActeLibelle.FillWeight = 220F;
            this.colActeLibelle.HeaderText = "Type de soins";
            this.colActeLibelle.MinimumWidth = 150;
            this.colActeLibelle.Name = "colActeLibelle";
            this.colActeLibelle.ReadOnly = true;
            this.colActeLibelle.Width = 220;

            // 
            // colActeMedecin
            // 
            this.colActeMedecin.DataPropertyName = "MedecinNom";
            this.colActeMedecin.FillWeight = 180F;
            this.colActeMedecin.HeaderText = "Médecin";
            this.colActeMedecin.MinimumWidth = 140;
            this.colActeMedecin.Name = "colActeMedecin";
            this.colActeMedecin.ReadOnly = true;
            this.colActeMedecin.Width = 180;

            // 
            // colActeMontant
            // 
            this.colActeMontant.DataPropertyName = "CoutActe";
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle22.Format = "N2";
            this.colActeMontant.DefaultCellStyle = dataGridViewCellStyle22;
            this.colActeMontant.FillWeight = 95F;
            this.colActeMontant.HeaderText = "Coût";
            this.colActeMontant.MinimumWidth = 85;
            this.colActeMontant.Name = "colActeMontant";
            this.colActeMontant.ReadOnly = true;
            this.colActeMontant.Width = 95;

            // 
            // colActePaye
            // 
            this.colActePaye.DataPropertyName = "TotalPaye";
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle23.Format = "N2";
            this.colActePaye.DefaultCellStyle = dataGridViewCellStyle23;
            this.colActePaye.FillWeight = 95F;
            this.colActePaye.HeaderText = "Payé";
            this.colActePaye.MinimumWidth = 85;
            this.colActePaye.Name = "colActePaye";
            this.colActePaye.ReadOnly = true;
            this.colActePaye.Width = 95;

            // 
            // colActeReste
            // 
            this.colActeReste.DataPropertyName = "Reste";
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle24.Format = "N2";
            this.colActeReste.DefaultCellStyle = dataGridViewCellStyle24;
            this.colActeReste.FillWeight = 95F;
            this.colActeReste.HeaderText = "Reste";
            this.colActeReste.MinimumWidth = 85;
            this.colActeReste.Name = "colActeReste";
            this.colActeReste.ReadOnly = true;
            this.colActeReste.Width = 95;

            // 
            // colActeStatut
            // 
            this.colActeStatut.DataPropertyName = "StatutTexte";
            this.colActeStatut.FillWeight = 105F;
            this.colActeStatut.HeaderText = "Statut";
            this.colActeStatut.MinimumWidth = 90;
            this.colActeStatut.Name = "colActeStatut";
            this.colActeStatut.ReadOnly = true;
            this.colActeStatut.Width = 105;

            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Controls.Add(this.pnlFooterDivider);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(0, 564);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.pnlFooter.Size = new System.Drawing.Size(1262, 56);
            this.pnlFooter.TabIndex = 2;

            // 
            // tlpFooter
            // 
            this.tlpFooter.BackColor = System.Drawing.Color.Transparent;
            this.tlpFooter.ColumnCount = 1;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Controls.Add(this.pnlBottomActions, 0, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(16, 8);
            this.tlpFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(1230, 40);
            this.tlpFooter.TabIndex = 0;

            // 
            // pnlBottomActions
            // 
            this.pnlBottomActions.Controls.Add(this.flpActions);
            this.pnlBottomActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottomActions.Location = new System.Drawing.Point(0, 0);
            this.pnlBottomActions.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBottomActions.Name = "pnlBottomActions";
            this.pnlBottomActions.Size = new System.Drawing.Size(1230, 40);
            this.pnlBottomActions.TabIndex = 0;

            // 
            // flpActions
            // 
            this.flpActions.BackColor = System.Drawing.Color.Transparent;
            this.flpActions.Controls.Add(this.btnRenommer);
            this.flpActions.Controls.Add(this.btnImprimer);
            this.flpActions.Controls.Add(this.btnFermer);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpActions.Location = new System.Drawing.Point(0, 0);
            this.flpActions.Margin = new System.Windows.Forms.Padding(0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(1230, 40);
            this.flpActions.TabIndex = 0;
            this.flpActions.WrapContents = false;

            // 
            // btnRenommer
            // 
            this.btnRenommer.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRenommer.Location = new System.Drawing.Point(1052, 4);
            this.btnRenommer.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.btnRenommer.Name = "btnRenommer";
            this.btnRenommer.Size = new System.Drawing.Size(170, 28);
            this.btnRenommer.TabIndex = 0;
            this.btnRenommer.Text = "Enregistrer le libellé";
            this.btnRenommer.Click += new System.EventHandler(this.BtnRenommerClick);

            // 
            // btnImprimer
            // 
            this.btnImprimer.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnImprimer.Location = new System.Drawing.Point(924, 4);
            this.btnImprimer.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.btnImprimer.Name = "btnImprimer";
            this.btnImprimer.Size = new System.Drawing.Size(120, 28);
            this.btnImprimer.TabIndex = 1;
            this.btnImprimer.Text = "Imprimer";
            this.btnImprimer.Click += new System.EventHandler(this.BtnImprimerClick);

            // 
            // btnFermer
            // 
            this.btnFermer.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnFermer.Location = new System.Drawing.Point(796, 4);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(120, 28);
            this.btnFermer.TabIndex = 2;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.Click += new System.EventHandler(this.BtnFermerClick);

            // 
            // pnlFooterDivider
            // 
            this.pnlFooterDivider.BackColor = System.Drawing.Color.Transparent;
            this.pnlFooterDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFooterDivider.Location = new System.Drawing.Point(16, 8);
            this.pnlFooterDivider.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooterDivider.Name = "pnlFooterDivider";
            this.pnlFooterDivider.Size = new System.Drawing.Size(1230, 1);
            this.pnlFooterDivider.TabIndex = 1;

            // 
            // FactureGlobaleManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnFermer;
            this.ClientSize = new System.Drawing.Size(1262, 620);
            this.Controls.Add(this.tlpRoot);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MinimumSize = new System.Drawing.Size(1080, 600);
            this.Name = "FactureGlobaleManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Facture globale";

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.tlpContent.ResumeLayout(false);
            this.pnlSection1.ResumeLayout(false);
            this.tlpSection1.ResumeLayout(false);
            this.grpContext.ResumeLayout(false);
            this.tableLayoutPanelContext.ResumeLayout(false);
            this.tableLayoutPanelContext.PerformLayout();
            this.pnlSection2.ResumeLayout(false);
            this.tlpSection2.ResumeLayout(false);
            this.grpDetails.ResumeLayout(false);
            this.tableLayoutPanelDetails.ResumeLayout(false);
            this.tableLayoutPanelDetails.PerformLayout();
            this.pnlSection3.ResumeLayout(false);
            this.tlpSection3.ResumeLayout(false);
            this.grpActes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActes)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.pnlBottomActions.ResumeLayout(false);
            this.flpActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}