using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class PatientEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.tlpLeftColumn = new System.Windows.Forms.TableLayoutPanel();
            this.pnlIdentite = new System.Windows.Forms.Panel();
            this.tlpIdentite = new System.Windows.Forms.TableLayoutPanel();
            this.lblSectionIdentite = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.lblDateNaissance = new System.Windows.Forms.Label();
            this.dtpDateNaissance = new System.Windows.Forms.DateTimePicker();
            this.pnlContact = new System.Windows.Forms.Panel();
            this.tlpContact = new System.Windows.Forms.TableLayoutPanel();
            this.lblSectionContact = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.lblCin = new System.Windows.Forms.Label();
            this.txtCin = new System.Windows.Forms.TextBox();
            this.lblAdresse = new System.Windows.Forms.Label();
            this.txtAdresse = new System.Windows.Forms.TextBox();
            this.tlpRightColumn = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPhoto = new System.Windows.Forms.Panel();
            this.tlpPhoto = new System.Windows.Forms.TableLayoutPanel();
            this.lblSectionPhoto = new System.Windows.Forms.Label();
            this.pnlPhotoOuter = new System.Windows.Forms.Panel();
            this.pnlPhotoInner = new System.Windows.Forms.Panel();
            this.picPhoto = new System.Windows.Forms.PictureBox();
            this.flpPhotoActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBrowsePhoto = new System.Windows.Forms.Button();
            this.btnClearPhoto = new System.Windows.Forms.Button();
            this.pnlDossierMedical = new System.Windows.Forms.Panel();
            this.tlpDossierMedical = new System.Windows.Forms.TableLayoutPanel();
            this.lblSectionDossierMedical = new System.Windows.Forms.Label();
            this.lblAntecedents = new System.Windows.Forms.Label();
            this.txtAntecedents = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();

            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.tlpLeftColumn.SuspendLayout();
            this.pnlIdentite.SuspendLayout();
            this.tlpIdentite.SuspendLayout();
            this.pnlContact.SuspendLayout();
            this.tlpContact.SuspendLayout();
            this.tlpRightColumn.SuspendLayout();
            this.pnlPhoto.SuspendLayout();
            this.tlpPhoto.SuspendLayout();
            this.pnlPhotoOuter.SuspendLayout();
            this.pnlPhotoInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).BeginInit();
            this.flpPhotoActions.SuspendLayout();
            this.pnlDossierMedical.SuspendLayout();
            this.tlpDossierMedical.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.flpActions.SuspendLayout();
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
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tlpRoot.Size = new System.Drawing.Size(1020, 620);
            this.tlpRoot.TabIndex = 0;

            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblSousTitre);
            this.pnlHeader.Controls.Add(this.lblTitre);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 12, 20, 8);
            this.pnlHeader.Size = new System.Drawing.Size(1014, 62);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Location = new System.Drawing.Point(21, 36);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(317, 16);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Consultez et mettez à jour les informations du patient.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Location = new System.Drawing.Point(20, 12);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(85, 16);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Détail patient";

            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.tlpBody);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(3, 71);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.pnlBody.Size = new System.Drawing.Size(1014, 478);
            this.pnlBody.TabIndex = 1;

            // 
            // tlpBody
            // 
            this.tlpBody.ColumnCount = 2;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56.61914F));
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43.38086F));
            this.tlpBody.Controls.Add(this.tlpLeftColumn, 0, 0);
            this.tlpBody.Controls.Add(this.tlpRightColumn, 1, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(16, 0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Size = new System.Drawing.Size(982, 478);
            this.tlpBody.TabIndex = 0;

            // 
            // tlpLeftColumn
            // 
            this.tlpLeftColumn.ColumnCount = 1;
            this.tlpLeftColumn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeftColumn.Controls.Add(this.pnlIdentite, 0, 0);
            this.tlpLeftColumn.Controls.Add(this.pnlContact, 0, 1);
            this.tlpLeftColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLeftColumn.Location = new System.Drawing.Point(0, 0);
            this.tlpLeftColumn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.tlpLeftColumn.Name = "tlpLeftColumn";
            this.tlpLeftColumn.RowCount = 2;
            this.tlpLeftColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 176F));
            this.tlpLeftColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeftColumn.Size = new System.Drawing.Size(547, 478);
            this.tlpLeftColumn.TabIndex = 0;

            // 
            // pnlIdentite
            // 
            this.pnlIdentite.Controls.Add(this.tlpIdentite);
            this.pnlIdentite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIdentite.Location = new System.Drawing.Point(0, 0);
            this.pnlIdentite.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlIdentite.Name = "pnlIdentite";
            this.pnlIdentite.Padding = new System.Windows.Forms.Padding(14);
            this.pnlIdentite.Size = new System.Drawing.Size(547, 168);
            this.pnlIdentite.TabIndex = 0;

            // 
            // tlpIdentite
            // 
            this.tlpIdentite.ColumnCount = 2;
            this.tlpIdentite.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 144F));
            this.tlpIdentite.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIdentite.Controls.Add(this.lblSectionIdentite, 0, 0);
            this.tlpIdentite.Controls.Add(this.lblNom, 0, 1);
            this.tlpIdentite.Controls.Add(this.txtNom, 1, 1);
            this.tlpIdentite.Controls.Add(this.lblPrenom, 0, 2);
            this.tlpIdentite.Controls.Add(this.txtPrenom, 1, 2);
            this.tlpIdentite.Controls.Add(this.lblDateNaissance, 0, 3);
            this.tlpIdentite.Controls.Add(this.dtpDateNaissance, 1, 3);
            this.tlpIdentite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpIdentite.Location = new System.Drawing.Point(14, 14);
            this.tlpIdentite.Name = "tlpIdentite";
            this.tlpIdentite.RowCount = 4;
            this.tlpIdentite.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpIdentite.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpIdentite.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpIdentite.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIdentite.Size = new System.Drawing.Size(519, 140);
            this.tlpIdentite.TabIndex = 0;

            // 
            // lblSectionIdentite
            // 
            this.lblSectionIdentite.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSectionIdentite.AutoSize = true;
            this.tlpIdentite.SetColumnSpan(this.lblSectionIdentite, 2);
            this.lblSectionIdentite.Location = new System.Drawing.Point(3, 5);
            this.lblSectionIdentite.Name = "lblSectionIdentite";
            this.lblSectionIdentite.Size = new System.Drawing.Size(50, 16);
            this.lblSectionIdentite.TabIndex = 0;
            this.lblSectionIdentite.Text = "Identité";

            // 
            // lblNom
            // 
            this.lblNom.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(3, 35);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(42, 16);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Nom";

            // 
            // txtNom
            // 
            this.txtNom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNom.Location = new System.Drawing.Point(152, 32);
            this.txtNom.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(367, 22);
            this.txtNom.TabIndex = 2;

            // 
            // lblPrenom
            // 
            this.lblPrenom.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Location = new System.Drawing.Point(3, 69);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(60, 16);
            this.lblPrenom.TabIndex = 3;
            this.lblPrenom.Text = "Prénom";

            // 
            // txtPrenom
            // 
            this.txtPrenom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrenom.Location = new System.Drawing.Point(152, 66);
            this.txtPrenom.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(367, 22);
            this.txtPrenom.TabIndex = 4;

            // 
            // lblDateNaissance
            // 
            this.lblDateNaissance.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDateNaissance.AutoSize = true;
            this.lblDateNaissance.Location = new System.Drawing.Point(3, 109);
            this.lblDateNaissance.Name = "lblDateNaissance";
            this.lblDateNaissance.Size = new System.Drawing.Size(126, 16);
            this.lblDateNaissance.TabIndex = 5;
            this.lblDateNaissance.Text = "Date de naissance";

            // 
            // dtpDateNaissance
            // 
            this.dtpDateNaissance.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dtpDateNaissance.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateNaissance.Location = new System.Drawing.Point(152, 106);
            this.dtpDateNaissance.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.dtpDateNaissance.Name = "dtpDateNaissance";
            this.dtpDateNaissance.Size = new System.Drawing.Size(148, 22);
            this.dtpDateNaissance.TabIndex = 6;

            // 
            // pnlContact
            // 
            this.pnlContact.Controls.Add(this.tlpContact);
            this.pnlContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContact.Location = new System.Drawing.Point(0, 176);
            this.pnlContact.Margin = new System.Windows.Forms.Padding(0);
            this.pnlContact.Name = "pnlContact";
            this.pnlContact.Padding = new System.Windows.Forms.Padding(14);
            this.pnlContact.Size = new System.Drawing.Size(547, 302);
            this.pnlContact.TabIndex = 1;

            // 
            // tlpContact
            // 
            this.tlpContact.ColumnCount = 2;
            this.tlpContact.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tlpContact.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContact.Controls.Add(this.lblSectionContact, 0, 0);
            this.tlpContact.Controls.Add(this.lblTelephone, 0, 1);
            this.tlpContact.Controls.Add(this.txtTelephone, 1, 1);
            this.tlpContact.Controls.Add(this.lblCin, 0, 2);
            this.tlpContact.Controls.Add(this.txtCin, 1, 2);
            this.tlpContact.Controls.Add(this.lblAdresse, 0, 3);
            this.tlpContact.Controls.Add(this.txtAdresse, 1, 3);
            this.tlpContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContact.Location = new System.Drawing.Point(14, 14);
            this.tlpContact.Name = "tlpContact";
            this.tlpContact.RowCount = 4;
            this.tlpContact.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 71F));
            this.tlpContact.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tlpContact.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpContact.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContact.Size = new System.Drawing.Size(519, 274);
            this.tlpContact.TabIndex = 0;

            // 
            // lblSectionContact
            // 
            this.lblSectionContact.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSectionContact.AutoSize = true;
            this.tlpContact.SetColumnSpan(this.lblSectionContact, 2);
            this.lblSectionContact.Location = new System.Drawing.Point(3, 27);
            this.lblSectionContact.Name = "lblSectionContact";
            this.lblSectionContact.Size = new System.Drawing.Size(52, 16);
            this.lblSectionContact.TabIndex = 0;
            this.lblSectionContact.Text = "Contact";

            // 
            // lblTelephone
            // 
            this.lblTelephone.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Location = new System.Drawing.Point(3, 84);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(79, 16);
            this.lblTelephone.TabIndex = 1;
            this.lblTelephone.Text = "Téléphone";

            // 
            // txtTelephone
            // 
            this.txtTelephone.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTelephone.Location = new System.Drawing.Point(120, 81);
            this.txtTelephone.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(399, 22);
            this.txtTelephone.TabIndex = 2;

            // 
            // lblCin
            // 
            this.lblCin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCin.AutoSize = true;
            this.lblCin.Location = new System.Drawing.Point(3, 123);
            this.lblCin.Name = "lblCin";
            this.lblCin.Size = new System.Drawing.Size(35, 16);
            this.lblCin.TabIndex = 3;
            this.lblCin.Text = "CIN";

            // 
            // txtCin
            // 
            this.txtCin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCin.Location = new System.Drawing.Point(120, 120);
            this.txtCin.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.txtCin.Name = "txtCin";
            this.txtCin.Size = new System.Drawing.Size(399, 22);
            this.txtCin.TabIndex = 4;

            // 
            // lblAdresse
            // 
            this.lblAdresse.AutoSize = true;
            this.lblAdresse.Location = new System.Drawing.Point(3, 157);
            this.lblAdresse.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblAdresse.Name = "lblAdresse";
            this.lblAdresse.Size = new System.Drawing.Size(64, 16);
            this.lblAdresse.TabIndex = 5;
            this.lblAdresse.Text = "Adresse";

            // 
            // txtAdresse
            // 
            this.txtAdresse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAdresse.Location = new System.Drawing.Point(120, 152);
            this.txtAdresse.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.txtAdresse.Multiline = true;
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAdresse.Size = new System.Drawing.Size(399, 119);
            this.txtAdresse.TabIndex = 6;

            // 
            // tlpRightColumn
            // 
            this.tlpRightColumn.ColumnCount = 1;
            this.tlpRightColumn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightColumn.Controls.Add(this.pnlPhoto, 0, 0);
            this.tlpRightColumn.Controls.Add(this.pnlDossierMedical, 0, 1);
            this.tlpRightColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightColumn.Location = new System.Drawing.Point(563, 0);
            this.tlpRightColumn.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.tlpRightColumn.Name = "tlpRightColumn";
            this.tlpRightColumn.RowCount = 2;
            this.tlpRightColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 233F));
            this.tlpRightColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightColumn.Size = new System.Drawing.Size(419, 478);
            this.tlpRightColumn.TabIndex = 1;

            // 
            // pnlPhoto
            // 
            this.pnlPhoto.Controls.Add(this.tlpPhoto);
            this.pnlPhoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhoto.Location = new System.Drawing.Point(0, 0);
            this.pnlPhoto.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlPhoto.Name = "pnlPhoto";
            this.pnlPhoto.Padding = new System.Windows.Forms.Padding(14);
            this.pnlPhoto.Size = new System.Drawing.Size(419, 225);
            this.pnlPhoto.TabIndex = 0;

            // 
            // tlpPhoto
            // 
            this.tlpPhoto.ColumnCount = 1;
            this.tlpPhoto.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPhoto.Controls.Add(this.lblSectionPhoto, 0, 0);
            this.tlpPhoto.Controls.Add(this.pnlPhotoOuter, 0, 1);
            this.tlpPhoto.Controls.Add(this.flpPhotoActions, 0, 2);
            this.tlpPhoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPhoto.Location = new System.Drawing.Point(14, 14);
            this.tlpPhoto.Name = "tlpPhoto";
            this.tlpPhoto.RowCount = 3;
            this.tlpPhoto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpPhoto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPhoto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpPhoto.Size = new System.Drawing.Size(391, 197);
            this.tlpPhoto.TabIndex = 0;

            // 
            // lblSectionPhoto
            // 
            this.lblSectionPhoto.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSectionPhoto.AutoSize = true;
            this.lblSectionPhoto.Location = new System.Drawing.Point(3, 5);
            this.lblSectionPhoto.Name = "lblSectionPhoto";
            this.lblSectionPhoto.Size = new System.Drawing.Size(103, 16);
            this.lblSectionPhoto.TabIndex = 0;
            this.lblSectionPhoto.Text = "Photo du patient";

            // 
            // pnlPhotoOuter
            // 
            this.pnlPhotoOuter.Controls.Add(this.pnlPhotoInner);
            this.pnlPhotoOuter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhotoOuter.Location = new System.Drawing.Point(0, 26);
            this.pnlPhotoOuter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPhotoOuter.Name = "pnlPhotoOuter";
            this.pnlPhotoOuter.Padding = new System.Windows.Forms.Padding(8);
            this.pnlPhotoOuter.Size = new System.Drawing.Size(391, 129);
            this.pnlPhotoOuter.TabIndex = 1;

            // 
            // pnlPhotoInner
            // 
            this.pnlPhotoInner.Controls.Add(this.picPhoto);
            this.pnlPhotoInner.Location = new System.Drawing.Point(8, 8);
            this.pnlPhotoInner.Name = "pnlPhotoInner";
            this.pnlPhotoInner.Size = new System.Drawing.Size(152, 114);
            this.pnlPhotoInner.TabIndex = 0;

            // 
            // picPhoto
            // 
            this.picPhoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPhoto.Location = new System.Drawing.Point(0, 0);
            this.picPhoto.Margin = new System.Windows.Forms.Padding(0);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.Size = new System.Drawing.Size(152, 114);
            this.picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPhoto.TabIndex = 0;
            this.picPhoto.TabStop = false;

            // 
            // flpPhotoActions
            // 
            this.flpPhotoActions.Controls.Add(this.btnBrowsePhoto);
            this.flpPhotoActions.Controls.Add(this.btnClearPhoto);
            this.flpPhotoActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpPhotoActions.Location = new System.Drawing.Point(3, 158);
            this.flpPhotoActions.Name = "flpPhotoActions";
            this.flpPhotoActions.Size = new System.Drawing.Size(385, 36);
            this.flpPhotoActions.TabIndex = 2;
            this.flpPhotoActions.WrapContents = false;

            // 
            // btnBrowsePhoto
            // 
            this.btnBrowsePhoto.Location = new System.Drawing.Point(0, 3);
            this.btnBrowsePhoto.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.btnBrowsePhoto.Name = "btnBrowsePhoto";
            this.btnBrowsePhoto.Size = new System.Drawing.Size(130, 30);
            this.btnBrowsePhoto.TabIndex = 0;
            this.btnBrowsePhoto.Text = "Choisir photo";
            this.btnBrowsePhoto.UseVisualStyleBackColor = true;
            this.btnBrowsePhoto.Click += new System.EventHandler(this.BtnBrowsePhoto_Click);

            // 
            // btnClearPhoto
            // 
            this.btnClearPhoto.Location = new System.Drawing.Point(138, 3);
            this.btnClearPhoto.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnClearPhoto.Name = "btnClearPhoto";
            this.btnClearPhoto.Size = new System.Drawing.Size(110, 30);
            this.btnClearPhoto.TabIndex = 1;
            this.btnClearPhoto.Text = "Supprimer";
            this.btnClearPhoto.UseVisualStyleBackColor = true;
            this.btnClearPhoto.Click += new System.EventHandler(this.BtnClearPhoto_Click);

            // 
            // pnlDossierMedical
            // 
            this.pnlDossierMedical.Controls.Add(this.tlpDossierMedical);
            this.pnlDossierMedical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDossierMedical.Location = new System.Drawing.Point(0, 233);
            this.pnlDossierMedical.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDossierMedical.Name = "pnlDossierMedical";
            this.pnlDossierMedical.Padding = new System.Windows.Forms.Padding(14);
            this.pnlDossierMedical.Size = new System.Drawing.Size(419, 245);
            this.pnlDossierMedical.TabIndex = 1;

            // 
            // tlpDossierMedical
            // 
            this.tlpDossierMedical.ColumnCount = 1;
            this.tlpDossierMedical.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDossierMedical.Controls.Add(this.lblSectionDossierMedical, 0, 0);
            this.tlpDossierMedical.Controls.Add(this.lblAntecedents, 0, 1);
            this.tlpDossierMedical.Controls.Add(this.txtAntecedents, 0, 2);
            this.tlpDossierMedical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDossierMedical.Location = new System.Drawing.Point(14, 14);
            this.tlpDossierMedical.Name = "tlpDossierMedical";
            this.tlpDossierMedical.RowCount = 3;
            this.tlpDossierMedical.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpDossierMedical.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpDossierMedical.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDossierMedical.Size = new System.Drawing.Size(391, 217);
            this.tlpDossierMedical.TabIndex = 0;

            // 
            // lblSectionDossierMedical
            // 
            this.lblSectionDossierMedical.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSectionDossierMedical.AutoSize = true;
            this.lblSectionDossierMedical.Location = new System.Drawing.Point(3, 5);
            this.lblSectionDossierMedical.Name = "lblSectionDossierMedical";
            this.lblSectionDossierMedical.Size = new System.Drawing.Size(105, 16);
            this.lblSectionDossierMedical.TabIndex = 0;
            this.lblSectionDossierMedical.Text = "Dossier médical";

            // 
            // lblAntecedents
            // 
            this.lblAntecedents.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAntecedents.AutoSize = true;
            this.lblAntecedents.Location = new System.Drawing.Point(3, 29);
            this.lblAntecedents.Name = "lblAntecedents";
            this.lblAntecedents.Size = new System.Drawing.Size(143, 16);
            this.lblAntecedents.TabIndex = 1;
            this.lblAntecedents.Text = "Antécédents médicaux";

            // 
            // txtAntecedents
            // 
            this.txtAntecedents.AcceptsReturn = true;
            this.txtAntecedents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAntecedents.Location = new System.Drawing.Point(3, 51);
            this.txtAntecedents.Multiline = true;
            this.txtAntecedents.Name = "txtAntecedents";
            this.txtAntecedents.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAntecedents.Size = new System.Drawing.Size(385, 163);
            this.txtAntecedents.TabIndex = 2;

            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(3, 555);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlFooter.Size = new System.Drawing.Size(1014, 62);
            this.pnlFooter.TabIndex = 2;

            // 
            // tlpFooter
            // 
            this.tlpFooter.ColumnCount = 1;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Controls.Add(this.flpActions, 0, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(16, 10);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(982, 42);
            this.tlpFooter.TabIndex = 0;

            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnAnnuler);
            this.flpActions.Controls.Add(this.btnOk);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpActions.Location = new System.Drawing.Point(3, 3);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(976, 36);
            this.flpActions.TabIndex = 0;
            this.flpActions.WrapContents = false;

            // 
            // btnAnnuler
            // 
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnuler.Location = new System.Drawing.Point(876, 1);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(100, 30);
            this.btnAnnuler.TabIndex = 1;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.BtnAnnuler_Click);

            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(748, 1);
            this.btnOk.Margin = new System.Windows.Forms.Padding(0, 1, 8, 1);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(120, 30);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "Enregistrer";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);

            // 
            // PatientEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 620);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(840, 520);
            this.Name = "PatientEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Détail patient";
            this.Load += new System.EventHandler(this.PatientEditForm_Load);

            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.tlpLeftColumn.ResumeLayout(false);
            this.pnlIdentite.ResumeLayout(false);
            this.tlpIdentite.ResumeLayout(false);
            this.tlpIdentite.PerformLayout();
            this.pnlContact.ResumeLayout(false);
            this.tlpContact.ResumeLayout(false);
            this.tlpContact.PerformLayout();
            this.tlpRightColumn.ResumeLayout(false);
            this.pnlPhoto.ResumeLayout(false);
            this.tlpPhoto.ResumeLayout(false);
            this.tlpPhoto.PerformLayout();
            this.pnlPhotoOuter.ResumeLayout(false);
            this.pnlPhotoInner.ResumeLayout(false);
            this.pnlPhotoInner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).EndInit();
            this.flpPhotoActions.ResumeLayout(false);
            this.pnlDossierMedical.ResumeLayout(false);
            this.tlpDossierMedical.ResumeLayout(false);
            this.tlpDossierMedical.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.flpActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private System.Windows.Forms.TableLayoutPanel tlpLeftColumn;
        private System.Windows.Forms.Panel pnlIdentite;
        private System.Windows.Forms.TableLayoutPanel tlpIdentite;
        private System.Windows.Forms.Label lblSectionIdentite;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.Label lblDateNaissance;
        private System.Windows.Forms.DateTimePicker dtpDateNaissance;
        private System.Windows.Forms.Panel pnlContact;
        private System.Windows.Forms.TableLayoutPanel tlpContact;
        private System.Windows.Forms.Label lblSectionContact;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.Label lblCin;
        private System.Windows.Forms.TextBox txtCin;
        private System.Windows.Forms.Label lblAdresse;
        private System.Windows.Forms.TextBox txtAdresse;
        private System.Windows.Forms.TableLayoutPanel tlpRightColumn;
        private System.Windows.Forms.Panel pnlPhoto;
        private System.Windows.Forms.TableLayoutPanel tlpPhoto;
        private System.Windows.Forms.Label lblSectionPhoto;
        private System.Windows.Forms.Panel pnlPhotoOuter;
        private System.Windows.Forms.Panel pnlPhotoInner;
        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.FlowLayoutPanel flpPhotoActions;
        private System.Windows.Forms.Button btnBrowsePhoto;
        private System.Windows.Forms.Button btnClearPhoto;
        private System.Windows.Forms.Panel pnlDossierMedical;
        private System.Windows.Forms.TableLayoutPanel tlpDossierMedical;
        private System.Windows.Forms.Label lblSectionDossierMedical;
        private System.Windows.Forms.Label lblAntecedents;
        private System.Windows.Forms.TextBox txtAntecedents;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnOk;
    }
}