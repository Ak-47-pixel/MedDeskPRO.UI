
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class ActeFactureEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.TableLayoutPanel tlpContent;
        private System.Windows.Forms.Panel pnlSection1;
        private System.Windows.Forms.TableLayoutPanel tlpSection1;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.TextBox txtPatientNom;
        private System.Windows.Forms.Label lblCin;
        private System.Windows.Forms.TextBox txtPatientCin;
        private System.Windows.Forms.Panel pnlSection2;
        private System.Windows.Forms.TableLayoutPanel tlpSection2;
        private System.Windows.Forms.Label lblPraticien;
        private System.Windows.Forms.ComboBox cboPraticien;
        private System.Windows.Forms.Label lblDateActe;
        private System.Windows.Forms.DateTimePicker dtpDateActe;
        private System.Windows.Forms.Label lblTypeSoins;
        private System.Windows.Forms.TextBox txtTypeSoins;
        private System.Windows.Forms.Label lblCout;
        private System.Windows.Forms.NumericUpDown nudCout;
        private System.Windows.Forms.Label lblFactureGlobale;
        private System.Windows.Forms.ComboBox cboFactureGlobale;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnEnregistrerPaiement;
        private System.Windows.Forms.Button btnAnnuler;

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
            this.txtPatientNom = new System.Windows.Forms.TextBox();
            this.lblCin = new System.Windows.Forms.Label();
            this.txtPatientCin = new System.Windows.Forms.TextBox();
            this.pnlSection2 = new System.Windows.Forms.Panel();
            this.tlpSection2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblPraticien = new System.Windows.Forms.Label();
            this.cboPraticien = new System.Windows.Forms.ComboBox();
            this.lblDateActe = new System.Windows.Forms.Label();
            this.dtpDateActe = new System.Windows.Forms.DateTimePicker();
            this.lblTypeSoins = new System.Windows.Forms.Label();
            this.txtTypeSoins = new System.Windows.Forms.TextBox();
            this.lblCout = new System.Windows.Forms.Label();
            this.nudCout = new System.Windows.Forms.NumericUpDown();
            this.lblFactureGlobale = new System.Windows.Forms.Label();
            this.cboFactureGlobale = new System.Windows.Forms.ComboBox();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrerPaiement = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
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
            ((System.ComponentModel.ISupportInitialize)(this.nudCout)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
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
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpRoot.Size = new System.Drawing.Size(1075, 520);
            this.tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(15, 8, 15, 6);
            this.pnlHeader.Size = new System.Drawing.Size(1075, 60);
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
            this.tlpHeader.Location = new System.Drawing.Point(15, 8);
            this.tlpHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 2;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(1045, 46);
            this.tlpHeader.TabIndex = 0;
            // 
            // lblTitre
            // 
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.Location = new System.Drawing.Point(0, 0);
            this.lblTitre.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(1045, 24);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Création d’un acte";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoEllipsis = true;
            this.lblSousTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSousTitre.Location = new System.Drawing.Point(0, 26);
            this.lblSousTitre.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(1045, 20);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Saisie d’un acte patient avec praticien, date, type de soins et coût.";
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.tlpBody);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 60);
            this.pnlBody.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlBody.Size = new System.Drawing.Size(1075, 408);
            this.pnlBody.TabIndex = 1;
            // 
            // tlpBody
            // 
            this.tlpBody.BackColor = System.Drawing.Color.Transparent;
            this.tlpBody.ColumnCount = 1;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.pnlContent, 0, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(15, 10);
            this.tlpBody.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Size = new System.Drawing.Size(1045, 388);
            this.tlpBody.TabIndex = 0;
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.tlpContent);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1045, 388);
            this.pnlContent.TabIndex = 0;
            // 
            // tlpContent
            // 
            this.tlpContent.BackColor = System.Drawing.Color.Transparent;
            this.tlpContent.ColumnCount = 1;
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Controls.Add(this.pnlSection1, 0, 0);
            this.tlpContent.Controls.Add(this.pnlSection2, 0, 1);
            this.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContent.Location = new System.Drawing.Point(0, 0);
            this.tlpContent.Margin = new System.Windows.Forms.Padding(0);
            this.tlpContent.Name = "tlpContent";
            this.tlpContent.RowCount = 2;
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Size = new System.Drawing.Size(1045, 388);
            this.tlpContent.TabIndex = 0;
            // 
            // pnlSection1
            // 
            this.pnlSection1.Controls.Add(this.tlpSection1);
            this.pnlSection1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection1.Location = new System.Drawing.Point(0, 0);
            this.pnlSection1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlSection1.Name = "pnlSection1";
            this.pnlSection1.Padding = new System.Windows.Forms.Padding(15, 8, 15, 10);
            this.pnlSection1.Size = new System.Drawing.Size(1045, 108);
            this.pnlSection1.TabIndex = 0;
            // 
            // tlpSection1
            // 
            this.tlpSection1.BackColor = System.Drawing.Color.Transparent;
            this.tlpSection1.ColumnCount = 2;
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection1.Controls.Add(this.lblPatient, 0, 0);
            this.tlpSection1.Controls.Add(this.txtPatientNom, 1, 0);
            this.tlpSection1.Controls.Add(this.lblCin, 0, 1);
            this.tlpSection1.Controls.Add(this.txtPatientCin, 1, 1);
            this.tlpSection1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection1.Location = new System.Drawing.Point(15, 8);
            this.tlpSection1.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSection1.Name = "tlpSection1";
            this.tlpSection1.RowCount = 2;
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSection1.Size = new System.Drawing.Size(1015, 90);
            this.tlpSection1.TabIndex = 1;
            // 
            // lblPatient
            // 
            this.lblPatient.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(75, 12);
            this.lblPatient.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(65, 20);
            this.lblPatient.TabIndex = 0;
            this.lblPatient.Text = "Patient : ";
            this.lblPatient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPatientNom
            // 
            this.txtPatientNom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPatientNom.Location = new System.Drawing.Point(150, 9);
            this.txtPatientNom.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtPatientNom.Name = "txtPatientNom";
            this.txtPatientNom.Size = new System.Drawing.Size(865, 27);
            this.txtPatientNom.TabIndex = 1;
            // 
            // lblCin
            // 
            this.lblCin.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCin.AutoSize = true;
            this.lblCin.Location = new System.Drawing.Point(96, 57);
            this.lblCin.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblCin.Name = "lblCin";
            this.lblCin.Size = new System.Drawing.Size(44, 20);
            this.lblCin.TabIndex = 2;
            this.lblCin.Text = "CIN : ";
            this.lblCin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPatientCin
            // 
            this.txtPatientCin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPatientCin.Location = new System.Drawing.Point(150, 54);
            this.txtPatientCin.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtPatientCin.Name = "txtPatientCin";
            this.txtPatientCin.Size = new System.Drawing.Size(865, 27);
            this.txtPatientCin.TabIndex = 3;
            // 
            // pnlSection2
            // 
            this.pnlSection2.Controls.Add(this.tlpSection2);
            this.pnlSection2.Controls.Add(this.lblRemarque);
            this.pnlSection2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection2.Location = new System.Drawing.Point(0, 118);
            this.pnlSection2.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSection2.Name = "pnlSection2";
            this.pnlSection2.Padding = new System.Windows.Forms.Padding(15, 8, 15, 10);
            this.pnlSection2.Size = new System.Drawing.Size(1045, 270);
            this.pnlSection2.TabIndex = 1;
            // 
            // tlpSection2
            // 
            this.tlpSection2.BackColor = System.Drawing.Color.Transparent;
            this.tlpSection2.ColumnCount = 4;
            this.tlpSection2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpSection2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSection2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpSection2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSection2.Controls.Add(this.lblPraticien, 0, 0);
            this.tlpSection2.Controls.Add(this.cboPraticien, 1, 0);
            this.tlpSection2.Controls.Add(this.lblDateActe, 2, 0);
            this.tlpSection2.Controls.Add(this.dtpDateActe, 3, 0);
            this.tlpSection2.Controls.Add(this.lblTypeSoins, 0, 1);
            this.tlpSection2.Controls.Add(this.txtTypeSoins, 1, 1);
            this.tlpSection2.Controls.Add(this.lblCout, 0, 2);
            this.tlpSection2.Controls.Add(this.nudCout, 1, 2);
            this.tlpSection2.Controls.Add(this.lblFactureGlobale, 0, 3);
            this.tlpSection2.Controls.Add(this.cboFactureGlobale, 1, 3);
            this.tlpSection2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection2.Location = new System.Drawing.Point(15, 8);
            this.tlpSection2.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSection2.Name = "tlpSection2";
            this.tlpSection2.RowCount = 4;
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSection2.Size = new System.Drawing.Size(1015, 232);
            this.tlpSection2.TabIndex = 1;
            // 
            // lblPraticien
            // 
            this.lblPraticien.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblPraticien.AutoSize = true;
            this.lblPraticien.Location = new System.Drawing.Point(63, 19);
            this.lblPraticien.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblPraticien.Name = "lblPraticien";
            this.lblPraticien.Size = new System.Drawing.Size(77, 20);
            this.lblPraticien.TabIndex = 0;
            this.lblPraticien.Text = "Praticien : ";
            this.lblPraticien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboPraticien
            // 
            this.cboPraticien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPraticien.FormattingEnabled = true;
            this.cboPraticien.Location = new System.Drawing.Point(150, 15);
            this.cboPraticien.Margin = new System.Windows.Forms.Padding(0, 6, 15, 6);
            this.cboPraticien.Name = "cboPraticien";
            this.cboPraticien.Size = new System.Drawing.Size(342, 28);
            this.cboPraticien.TabIndex = 1;
            // 
            // lblDateActe
            // 
            this.lblDateActe.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDateActe.AutoSize = true;
            this.lblDateActe.Location = new System.Drawing.Point(546, 19);
            this.lblDateActe.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblDateActe.Name = "lblDateActe";
            this.lblDateActe.Size = new System.Drawing.Size(101, 20);
            this.lblDateActe.TabIndex = 2;
            this.lblDateActe.Text = "Date de l’acte";
            this.lblDateActe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpDateActe
            // 
            this.dtpDateActe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpDateActe.Enabled = false;
            this.dtpDateActe.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateActe.Location = new System.Drawing.Point(657, 15);
            this.dtpDateActe.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.dtpDateActe.Name = "dtpDateActe";
            this.dtpDateActe.Size = new System.Drawing.Size(358, 27);
            this.dtpDateActe.TabIndex = 3;
            // 
            // lblTypeSoins
            // 
            this.lblTypeSoins.AutoSize = true;
            this.lblTypeSoins.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTypeSoins.Location = new System.Drawing.Point(15, 73);
            this.lblTypeSoins.Margin = new System.Windows.Forms.Padding(15, 15, 10, 0);
            this.lblTypeSoins.Name = "lblTypeSoins";
            this.lblTypeSoins.Size = new System.Drawing.Size(125, 20);
            this.lblTypeSoins.TabIndex = 4;
            this.lblTypeSoins.Text = "Type de soins : ";
            this.lblTypeSoins.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTypeSoins
            // 
            this.txtTypeSoins.AutoCompleteCustomSource.AddRange(new string[] {
            "Détartrage et polissage",
            "Examens et radiographies",
            "Scellement de sillons",
            "Autres soins préventifs",
            "Traitement des caries (plombages/composites)",
            "Dévitalisation (traitement de canal)",
            "Autres soins conservateurs/restaurateurs",
            "Traitement de la gingivite et de la parodontite",
            "Autres parodontie (soins des gencives)",
            "Couronnes",
            "Bridges (ponts) et implants",
            "Prothèses amovibles",
            "Autres prothèses et réparations dentisterie restauratrice avancée",
            "Extraction dentaire",
            "Orthodontie",
            "Dentisterie esthétique",
            "Autres chirurgie buccale et orthodontie"});
            this.txtTypeSoins.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtTypeSoins.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.HistoryList;
            this.tlpSection2.SetColumnSpan(this.txtTypeSoins, 3);
            this.txtTypeSoins.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtTypeSoins.Location = new System.Drawing.Point(150, 70);
            this.txtTypeSoins.Margin = new System.Windows.Forms.Padding(0, 12, 10, 6);
            this.txtTypeSoins.Name = "txtTypeSoins";
            this.txtTypeSoins.Size = new System.Drawing.Size(855, 27);
            this.txtTypeSoins.TabIndex = 5;
            // 
            // lblCout
            // 
            this.lblCout.AutoSize = true;
            this.lblCout.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCout.Location = new System.Drawing.Point(9, 121);
            this.lblCout.Margin = new System.Windows.Forms.Padding(9, 5, 10, 0);
            this.lblCout.Name = "lblCout";
            this.lblCout.Size = new System.Drawing.Size(131, 20);
            this.lblCout.TabIndex = 6;
            this.lblCout.Text = "Coût de l’acte : ";
            this.lblCout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudCout
            // 
            this.nudCout.Dock = System.Windows.Forms.DockStyle.Top;
            this.nudCout.Location = new System.Drawing.Point(150, 122);
            this.nudCout.Margin = new System.Windows.Forms.Padding(0, 6, 15, 6);
            this.nudCout.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudCout.Name = "nudCout";
            this.nudCout.Size = new System.Drawing.Size(342, 27);
            this.nudCout.TabIndex = 7;
            this.nudCout.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblFactureGlobale
            // 
            this.lblFactureGlobale.AutoSize = true;
            this.lblFactureGlobale.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFactureGlobale.Location = new System.Drawing.Point(0, 188);
            this.lblFactureGlobale.Margin = new System.Windows.Forms.Padding(0, 14, 10, 0);
            this.lblFactureGlobale.Name = "lblFactureGlobale";
            this.lblFactureGlobale.Size = new System.Drawing.Size(140, 20);
            this.lblFactureGlobale.TabIndex = 8;
            this.lblFactureGlobale.Text = "Facture globale : ";
            this.lblFactureGlobale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboFactureGlobale
            // 
            this.tlpSection2.SetColumnSpan(this.cboFactureGlobale, 3);
            this.cboFactureGlobale.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboFactureGlobale.FormattingEnabled = true;
            this.cboFactureGlobale.Location = new System.Drawing.Point(150, 186);
            this.cboFactureGlobale.Margin = new System.Windows.Forms.Padding(0, 12, 10, 6);
            this.cboFactureGlobale.Name = "cboFactureGlobale";
            this.cboFactureGlobale.Size = new System.Drawing.Size(855, 28);
            this.cboFactureGlobale.TabIndex = 9;
            // 
            // lblRemarque
            // 
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRemarque.Location = new System.Drawing.Point(15, 240);
            this.lblRemarque.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(585, 20);
            this.lblRemarque.TabIndex = 2;
            this.lblRemarque.Text = "Remarque : dès qu’un paiement est enregistré, le coût de l’acte devient non modif" +
    "iable.";
            this.lblRemarque.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(0, 468);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.pnlFooter.Size = new System.Drawing.Size(1075, 52);
            this.pnlFooter.TabIndex = 2;
            // 
            // tlpFooter
            // 
            this.tlpFooter.BackColor = System.Drawing.Color.Transparent;
            this.tlpFooter.ColumnCount = 1;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Controls.Add(this.flpActions, 0, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(15, 8);
            this.tlpFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(1045, 36);
            this.tlpFooter.TabIndex = 0;
            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnAnnuler);
            this.flpActions.Controls.Add(this.btnEnregistrerPaiement);
            this.flpActions.Controls.Add(this.btnEnregistrer);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpActions.Location = new System.Drawing.Point(0, 0);
            this.flpActions.Margin = new System.Windows.Forms.Padding(0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(1045, 36);
            this.flpActions.TabIndex = 0;
            this.flpActions.WrapContents = false;
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnuler.Location = new System.Drawing.Point(885, 2);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(0, 2, 15, 2);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(145, 30);
            this.btnAnnuler.TabIndex = 2;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.BtnAnnuler_Click);
            // 
            // btnEnregistrerPaiement
            // 
            this.btnEnregistrerPaiement.Location = new System.Drawing.Point(630, 2);
            this.btnEnregistrerPaiement.Margin = new System.Windows.Forms.Padding(0, 2, 15, 2);
            this.btnEnregistrerPaiement.Name = "btnEnregistrerPaiement";
            this.btnEnregistrerPaiement.Size = new System.Drawing.Size(240, 30);
            this.btnEnregistrerPaiement.TabIndex = 1;
            this.btnEnregistrerPaiement.Text = "Enregistrer+paiement";
            this.btnEnregistrerPaiement.UseVisualStyleBackColor = true;
            this.btnEnregistrerPaiement.Click += new System.EventHandler(this.BtnEnregistrerPaiement_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(465, 2);
            this.btnEnregistrer.Margin = new System.Windows.Forms.Padding(0, 2, 15, 2);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(150, 30);
            this.btnEnregistrer.TabIndex = 0;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.BtnEnregistrer_Click);
            // 
            // ActeFactureEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1075, 520);
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1046, 499);
            this.Name = "ActeFactureEditForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Acte par Médecin";
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.tlpContent.ResumeLayout(false);
            this.pnlSection1.ResumeLayout(false);
            this.tlpSection1.ResumeLayout(false);
            this.tlpSection1.PerformLayout();
            this.pnlSection2.ResumeLayout(false);
            this.pnlSection2.PerformLayout();
            this.tlpSection2.ResumeLayout(false);
            this.tlpSection2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCout)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.flpActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
