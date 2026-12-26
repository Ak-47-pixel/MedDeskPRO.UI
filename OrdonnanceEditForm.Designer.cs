using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class OrdonnanceEditForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpRoot;
        private Panel pnlHeader;
        private TableLayoutPanel tlpHeader;
        private Label lblTitre;
        private Label lblSousTitre;

        private Panel pnlBody;
        private TableLayoutPanel tlpBody;
        private Panel pnlContent;
        private TableLayoutPanel tlpContent;

        private Panel pnlSection1;
        private TableLayoutPanel tlpSection1;
        private Label lblPatient;
        private TextBox txtPatient;
        private Button btnChoisirPatient;
        private Label lblCin;
        private TextBox txtCin;
        private Label lblMedecin;
        private TextBox txtMedecin;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblModele;
        private TextBox txtModeleId;
        private Button btnChoisirModele;
        private Label lblStatutTitre;
        private Label lblStatut;

        private Panel pnlSection2;
        private TableLayoutPanel tlpSection2;
        private Label lblContenu;
        private TextBox txtContenu;

        private Panel pnlSection3;
        private TableLayoutPanel tlpSection3;
        private Label lblTexteEntete;
        private TextBox txtTexteEntete;
        private Label lblTextePied;
        private TextBox txtTextePied;

        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private FlowLayoutPanel flptActions;
        private Button btnSauvegarder;
        private Button btnFinaliser;
        private Button btnImprimer;
        private Button btnAnnulerDoc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tlpContent = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSection1 = new System.Windows.Forms.Panel();
            this.tlpSection1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblPatient = new System.Windows.Forms.Label();
            this.txtPatient = new System.Windows.Forms.TextBox();
            this.btnChoisirPatient = new System.Windows.Forms.Button();
            this.lblCin = new System.Windows.Forms.Label();
            this.txtCin = new System.Windows.Forms.TextBox();
            this.lblMedecin = new System.Windows.Forms.Label();
            this.txtMedecin = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblModele = new System.Windows.Forms.Label();
            this.txtModeleId = new System.Windows.Forms.TextBox();
            this.btnChoisirModele = new System.Windows.Forms.Button();
            this.lblStatutTitre = new System.Windows.Forms.Label();
            this.lblStatut = new System.Windows.Forms.Label();
            this.pnlSection2 = new System.Windows.Forms.Panel();
            this.tlpSection2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblContenu = new System.Windows.Forms.Label();
            this.txtContenu = new System.Windows.Forms.TextBox();
            this.pnlSection3 = new System.Windows.Forms.Panel();
            this.tlpSection3 = new System.Windows.Forms.TableLayoutPanel();
            this.lblTexteEntete = new System.Windows.Forms.Label();
            this.txtTexteEntete = new System.Windows.Forms.TextBox();
            this.lblTextePied = new System.Windows.Forms.Label();
            this.txtTextePied = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.flptActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSauvegarder = new System.Windows.Forms.Button();
            this.btnFinaliser = new System.Windows.Forms.Button();
            this.btnImprimer = new System.Windows.Forms.Button();
            this.btnAnnulerDoc = new System.Windows.Forms.Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tlpContent.SuspendLayout();
            this.pnlSection1.SuspendLayout();
            this.tlpSection1.SuspendLayout();
            this.pnlSection2.SuspendLayout();
            this.tlpSection2.SuspendLayout();
            this.pnlSection3.SuspendLayout();
            this.tlpSection3.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.flptActions.SuspendLayout();
            this.SuspendLayout();

            // 
            // tlpRoot
            // 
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
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpRoot.Size = new System.Drawing.Size(1002, 653);
            this.tlpRoot.TabIndex = 0;

            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
            this.pnlHeader.Size = new System.Drawing.Size(1002, 64);
            this.pnlHeader.TabIndex = 0;

            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 1;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Controls.Add(this.lblTitre, 0, 0);
            this.tlpHeader.Controls.Add(this.lblSousTitre, 0, 1);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(14, 8);
            this.tlpHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 2;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHeader.Size = new System.Drawing.Size(974, 48);
            this.tlpHeader.TabIndex = 0;

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.Location = new System.Drawing.Point(0, 0);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblTitre.Size = new System.Drawing.Size(974, 26);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Ordonnance";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSousTitre.Location = new System.Drawing.Point(0, 26);
            this.lblSousTitre.Margin = new System.Windows.Forms.Padding(0);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(974, 22);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Création, modification et suivi de l'ordonnance";
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.tlpBody);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 64);
            this.pnlBody.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlBody.Size = new System.Drawing.Size(1002, 525);
            this.pnlBody.TabIndex = 1;

            // 
            // tlpBody
            // 
            this.tlpBody.ColumnCount = 1;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.pnlContent, 0, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(14, 10);
            this.tlpBody.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Size = new System.Drawing.Size(974, 505);
            this.tlpBody.TabIndex = 0;

            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.tlpContent);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(0);
            this.pnlContent.Size = new System.Drawing.Size(974, 505);
            this.pnlContent.TabIndex = 0;

            // 
            // tlpContent
            // 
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
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpContent.Size = new System.Drawing.Size(974, 505);
            this.tlpContent.TabIndex = 0;

            // 
            // pnlSection1
            // 
            this.pnlSection1.Controls.Add(this.tlpSection1);
            this.pnlSection1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection1.Location = new System.Drawing.Point(0, 0);
            this.pnlSection1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlSection1.Name = "pnlSection1";
            this.pnlSection1.Padding = new System.Windows.Forms.Padding(0);
            this.pnlSection1.Size = new System.Drawing.Size(974, 130);
            this.pnlSection1.TabIndex = 0;

            // 
            // tlpSection1
            // 
            this.tlpSection1.ColumnCount = 5;
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpSection1.Controls.Add(this.lblPatient, 0, 0);
            this.tlpSection1.Controls.Add(this.txtPatient, 1, 0);
            this.tlpSection1.Controls.Add(this.lblCin, 2, 0);
            this.tlpSection1.Controls.Add(this.txtCin, 3, 0);
            this.tlpSection1.Controls.Add(this.btnChoisirPatient, 4, 0);
            this.tlpSection1.Controls.Add(this.lblMedecin, 0, 1);
            this.tlpSection1.Controls.Add(this.txtMedecin, 1, 1);
            this.tlpSection1.Controls.Add(this.lblDate, 2, 1);
            this.tlpSection1.Controls.Add(this.dtpDate, 3, 1);
            this.tlpSection1.Controls.Add(this.lblModele, 0, 2);
            this.tlpSection1.Controls.Add(this.txtModeleId, 1, 2);
            this.tlpSection1.Controls.Add(this.lblStatutTitre, 2, 2);
            this.tlpSection1.Controls.Add(this.lblStatut, 3, 2);
            this.tlpSection1.Controls.Add(this.btnChoisirModele, 4, 2);
            this.tlpSection1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection1.Location = new System.Drawing.Point(0, 0);
            this.tlpSection1.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSection1.Name = "tlpSection1";
            this.tlpSection1.RowCount = 3;
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSection1.Size = new System.Drawing.Size(974, 130);
            this.tlpSection1.TabIndex = 0;

            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPatient.Location = new System.Drawing.Point(0, 0);
            this.lblPatient.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(102, 43);
            this.lblPatient.TabIndex = 0;
            this.lblPatient.Text = "Patient :";
            this.lblPatient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtPatient
            // 
            this.txtPatient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPatient.Location = new System.Drawing.Point(110, 9);
            this.txtPatient.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.txtPatient.Name = "txtPatient";
            this.txtPatient.Size = new System.Drawing.Size(288, 23);
            this.txtPatient.TabIndex = 1;

            // 
            // btnChoisirPatient
            // 
            this.btnChoisirPatient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChoisirPatient.Location = new System.Drawing.Point(844, 6);
            this.btnChoisirPatient.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnChoisirPatient.Name = "btnChoisirPatient";
            this.btnChoisirPatient.Size = new System.Drawing.Size(130, 28);
            this.btnChoisirPatient.TabIndex = 2;
            this.btnChoisirPatient.Text = "Choisir...";
            this.btnChoisirPatient.Click += new System.EventHandler(this.BtnChoisirPatientClick);

            // 
            // lblCin
            // 
            this.lblCin.AutoSize = true;
            this.lblCin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCin.Location = new System.Drawing.Point(406, 0);
            this.lblCin.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCin.Name = "lblCin";
            this.lblCin.Size = new System.Drawing.Size(102, 43);
            this.lblCin.TabIndex = 3;
            this.lblCin.Text = "CIN :";
            this.lblCin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtCin
            // 
            this.txtCin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCin.Location = new System.Drawing.Point(516, 9);
            this.txtCin.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.txtCin.Name = "txtCin";
            this.txtCin.Size = new System.Drawing.Size(320, 23);
            this.txtCin.TabIndex = 4;

            // 
            // lblMedecin
            // 
            this.lblMedecin.AutoSize = true;
            this.lblMedecin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMedecin.Location = new System.Drawing.Point(0, 43);
            this.lblMedecin.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblMedecin.Name = "lblMedecin";
            this.lblMedecin.Size = new System.Drawing.Size(102, 43);
            this.lblMedecin.TabIndex = 5;
            this.lblMedecin.Text = "Médecin :";
            this.lblMedecin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtMedecin
            // 
            this.txtMedecin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMedecin.Location = new System.Drawing.Point(110, 52);
            this.txtMedecin.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.txtMedecin.Name = "txtMedecin";
            this.txtMedecin.Size = new System.Drawing.Size(288, 23);
            this.txtMedecin.TabIndex = 6;

            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDate.Location = new System.Drawing.Point(406, 43);
            this.lblDate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(102, 43);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "Date :";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dtpDate
            // 
            this.dtpDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(516, 50);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(320, 27);
            this.dtpDate.TabIndex = 8;

            // 
            // lblModele
            // 
            this.lblModele.AutoSize = true;
            this.lblModele.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblModele.Location = new System.Drawing.Point(0, 86);
            this.lblModele.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblModele.Name = "lblModele";
            this.lblModele.Size = new System.Drawing.Size(102, 44);
            this.lblModele.TabIndex = 9;
            this.lblModele.Text = "Modèle :";
            this.lblModele.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtModeleId
            // 
            this.txtModeleId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtModeleId.Location = new System.Drawing.Point(110, 96);
            this.txtModeleId.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.txtModeleId.Name = "txtModeleId";
            this.txtModeleId.Size = new System.Drawing.Size(288, 23);
            this.txtModeleId.TabIndex = 10;

            // 
            // lblStatutTitre
            // 
            this.lblStatutTitre.AutoSize = true;
            this.lblStatutTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatutTitre.Location = new System.Drawing.Point(406, 86);
            this.lblStatutTitre.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblStatutTitre.Name = "lblStatutTitre";
            this.lblStatutTitre.Size = new System.Drawing.Size(102, 44);
            this.lblStatutTitre.TabIndex = 11;
            this.lblStatutTitre.Text = "Statut :";
            this.lblStatutTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatut.Location = new System.Drawing.Point(516, 86);
            this.lblStatut.Margin = new System.Windows.Forms.Padding(0);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(320, 44);
            this.lblStatut.TabIndex = 12;
            this.lblStatut.Text = "Brouillon";
            this.lblStatut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // btnChoisirModele
            // 
            this.btnChoisirModele.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChoisirModele.Location = new System.Drawing.Point(844, 92);
            this.btnChoisirModele.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnChoisirModele.Name = "btnChoisirModele";
            this.btnChoisirModele.Size = new System.Drawing.Size(130, 28);
            this.btnChoisirModele.TabIndex = 13;
            this.btnChoisirModele.Text = "Choisir...";
            this.btnChoisirModele.Click += new System.EventHandler(this.BtnChoisirModeleClick);

            // 
            // pnlSection2
            // 
            this.pnlSection2.Controls.Add(this.tlpSection2);
            this.pnlSection2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection2.Location = new System.Drawing.Point(0, 140);
            this.pnlSection2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlSection2.Name = "pnlSection2";
            this.pnlSection2.Padding = new System.Windows.Forms.Padding(0);
            this.pnlSection2.Size = new System.Drawing.Size(974, 194);
            this.pnlSection2.TabIndex = 1;

            // 
            // tlpSection2
            // 
            this.tlpSection2.ColumnCount = 1;
            this.tlpSection2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection2.Controls.Add(this.lblContenu, 0, 0);
            this.tlpSection2.Controls.Add(this.txtContenu, 0, 1);
            this.tlpSection2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection2.Location = new System.Drawing.Point(0, 0);
            this.tlpSection2.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSection2.Name = "tlpSection2";
            this.tlpSection2.RowCount = 2;
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection2.Size = new System.Drawing.Size(974, 194);
            this.tlpSection2.TabIndex = 0;

            // 
            // lblContenu
            // 
            this.lblContenu.AutoSize = true;
            this.lblContenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContenu.Location = new System.Drawing.Point(0, 0);
            this.lblContenu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblContenu.Name = "lblContenu";
            this.lblContenu.Size = new System.Drawing.Size(974, 22);
            this.lblContenu.TabIndex = 0;
            this.lblContenu.Text = "Contenu";
            this.lblContenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtContenu
            // 
            this.txtContenu.AcceptsReturn = true;
            this.txtContenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContenu.Location = new System.Drawing.Point(0, 26);
            this.txtContenu.Margin = new System.Windows.Forms.Padding(0);
            this.txtContenu.Multiline = true;
            this.txtContenu.Name = "txtContenu";
            this.txtContenu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContenu.Size = new System.Drawing.Size(974, 168);
            this.txtContenu.TabIndex = 1;
            this.txtContenu.TextChanged += new System.EventHandler(this.TxtContenuTextChanged);

            // 
            // pnlSection3
            // 
            this.pnlSection3.Controls.Add(this.tlpSection3);
            this.pnlSection3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection3.Location = new System.Drawing.Point(0, 344);
            this.pnlSection3.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSection3.Name = "pnlSection3";
            this.pnlSection3.Padding = new System.Windows.Forms.Padding(0);
            this.pnlSection3.Size = new System.Drawing.Size(974, 161);
            this.pnlSection3.TabIndex = 2;

            // 
            // tlpSection3
            // 
            this.tlpSection3.ColumnCount = 2;
            this.tlpSection3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSection3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSection3.Controls.Add(this.lblTexteEntete, 0, 0);
            this.tlpSection3.Controls.Add(this.txtTexteEntete, 0, 1);
            this.tlpSection3.Controls.Add(this.lblTextePied, 1, 0);
            this.tlpSection3.Controls.Add(this.txtTextePied, 1, 1);
            this.tlpSection3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection3.Location = new System.Drawing.Point(0, 0);
            this.tlpSection3.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSection3.Name = "tlpSection3";
            this.tlpSection3.RowCount = 2;
            this.tlpSection3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpSection3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection3.Size = new System.Drawing.Size(974, 161);
            this.tlpSection3.TabIndex = 0;

            // 
            // lblTexteEntete
            // 
            this.lblTexteEntete.AutoSize = true;
            this.lblTexteEntete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTexteEntete.Location = new System.Drawing.Point(0, 0);
            this.lblTexteEntete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.lblTexteEntete.Name = "lblTexteEntete";
            this.lblTexteEntete.Size = new System.Drawing.Size(479, 22);
            this.lblTexteEntete.TabIndex = 0;
            this.lblTexteEntete.Text = "Texte entête";
            this.lblTexteEntete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtTexteEntete
            // 
            this.txtTexteEntete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTexteEntete.Location = new System.Drawing.Point(0, 26);
            this.txtTexteEntete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtTexteEntete.Multiline = true;
            this.txtTexteEntete.Name = "txtTexteEntete";
            this.txtTexteEntete.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTexteEntete.Size = new System.Drawing.Size(479, 135);
            this.txtTexteEntete.TabIndex = 1;

            // 
            // lblTextePied
            // 
            this.lblTextePied.AutoSize = true;
            this.lblTextePied.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTextePied.Location = new System.Drawing.Point(495, 0);
            this.lblTextePied.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.lblTextePied.Name = "lblTextePied";
            this.lblTextePied.Size = new System.Drawing.Size(479, 22);
            this.lblTextePied.TabIndex = 2;
            this.lblTextePied.Text = "Texte pied";
            this.lblTextePied.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // txtTextePied
            // 
            this.txtTextePied.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTextePied.Location = new System.Drawing.Point(495, 26);
            this.txtTextePied.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.txtTextePied.Multiline = true;
            this.txtTextePied.Name = "txtTextePied";
            this.txtTextePied.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTextePied.Size = new System.Drawing.Size(479, 135);
            this.txtTextePied.TabIndex = 3;

            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(0, 589);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
            this.pnlFooter.Size = new System.Drawing.Size(1002, 64);
            this.pnlFooter.TabIndex = 2;

            // 
            // tlpFooter
            // 
            this.tlpFooter.ColumnCount = 1;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Controls.Add(this.flptActions, 0, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(14, 8);
            this.tlpFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(974, 48);
            this.tlpFooter.TabIndex = 0;

            // 
            // flptActions
            // 
            this.flptActions.AutoSize = true;
            this.flptActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flptActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flptActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flptActions.Location = new System.Drawing.Point(0, 0);
            this.flptActions.Margin = new System.Windows.Forms.Padding(0);
            this.flptActions.Name = "flptActions";
            this.flptActions.Padding = new System.Windows.Forms.Padding(0);
            this.flptActions.Size = new System.Drawing.Size(974, 48);
            this.flptActions.TabIndex = 0;
            this.flptActions.WrapContents = false;
            this.flptActions.Controls.Add(this.btnAnnulerDoc);
            this.flptActions.Controls.Add(this.btnImprimer);
            this.flptActions.Controls.Add(this.btnFinaliser);
            this.flptActions.Controls.Add(this.btnSauvegarder);

            // 
            // btnSauvegarder
            // 
            this.btnSauvegarder.Location = new System.Drawing.Point(821, 10);
            this.btnSauvegarder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSauvegarder.Name = "btnSauvegarder";
            this.btnSauvegarder.Size = new System.Drawing.Size(145, 28);
            this.btnSauvegarder.TabIndex = 0;
            this.btnSauvegarder.Text = "Enregistrer";
            this.btnSauvegarder.Click += new System.EventHandler(this.BtnSauvegarderClick);

            // 
            // btnFinaliser
            // 
            this.btnFinaliser.Location = new System.Drawing.Point(668, 10);
            this.btnFinaliser.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnFinaliser.Name = "btnFinaliser";
            this.btnFinaliser.Size = new System.Drawing.Size(145, 28);
            this.btnFinaliser.TabIndex = 1;
            this.btnFinaliser.Text = "Finaliser";
            this.btnFinaliser.Click += new System.EventHandler(this.BtnFinaliserClick);

            // 
            // btnImprimer
            // 
            this.btnImprimer.Location = new System.Drawing.Point(515, 10);
            this.btnImprimer.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnImprimer.Name = "btnImprimer";
            this.btnImprimer.Size = new System.Drawing.Size(145, 28);
            this.btnImprimer.TabIndex = 2;
            this.btnImprimer.Text = "Imprimer";
            this.btnImprimer.Click += new System.EventHandler(this.BtnImprimerClick);

            // 
            // btnAnnulerDoc
            // 
            this.btnAnnulerDoc.Location = new System.Drawing.Point(362, 10);
            this.btnAnnulerDoc.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAnnulerDoc.Name = "btnAnnulerDoc";
            this.btnAnnulerDoc.Size = new System.Drawing.Size(145, 28);
            this.btnAnnulerDoc.TabIndex = 3;
            this.btnAnnulerDoc.Text = "Annuler";
            this.btnAnnulerDoc.Click += new System.EventHandler(this.BtnAnnulerDocClick);

            // 
            // OrdonnanceEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1002, 653);
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(980, 680);
            this.Name = "OrdonnanceEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ordonnance";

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
            this.tlpSection1.PerformLayout();
            this.pnlSection2.ResumeLayout(false);
            this.tlpSection2.ResumeLayout(false);
            this.tlpSection2.PerformLayout();
            this.pnlSection3.ResumeLayout(false);
            this.tlpSection3.ResumeLayout(false);
            this.tlpSection3.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.flptActions.ResumeLayout(false);
            this.flptActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}