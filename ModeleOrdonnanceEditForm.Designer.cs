using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class ModeleOrdonnanceEditForm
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
        private System.Windows.Forms.Panel pnlSection2;
        private System.Windows.Forms.TableLayoutPanel tlpSection2;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private System.Windows.Forms.FlowLayoutPanel flpActions;

        private System.Windows.Forms.Label lblSectionIdentite;
        private System.Windows.Forms.Label lblLogoPath;
        private System.Windows.Forms.TextBox txtLogoPath;
        private System.Windows.Forms.Button btnBrowseLogo;
        private System.Windows.Forms.Button btnClearLogo;
        private System.Windows.Forms.CheckBox chkActif;

        private System.Windows.Forms.Label lblSectionTextes;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.TextBox txtHeader;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.TextBox txtFooter;

        private System.Windows.Forms.Button btnSauvegarder;
        private System.Windows.Forms.Button btnAnnuler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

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
            this.lblSectionIdentite = new System.Windows.Forms.Label();
            this.lblLogoPath = new System.Windows.Forms.Label();
            this.txtLogoPath = new System.Windows.Forms.TextBox();
            this.btnBrowseLogo = new System.Windows.Forms.Button();
            this.btnClearLogo = new System.Windows.Forms.Button();
            this.chkActif = new System.Windows.Forms.CheckBox();
            this.pnlSection2 = new System.Windows.Forms.Panel();
            this.tlpSection2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblSectionTextes = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.txtHeader = new System.Windows.Forms.TextBox();
            this.lblFooter = new System.Windows.Forms.Label();
            this.txtFooter = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnSauvegarder = new System.Windows.Forms.Button();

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
            this.tlpRoot.Size = new System.Drawing.Size(900, 560);
            this.tlpRoot.TabIndex = 0;

            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 10, 20, 8);
            this.pnlHeader.Size = new System.Drawing.Size(894, 62);
            this.pnlHeader.TabIndex = 0;

            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 1;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Controls.Add(this.lblTitre, 0, 0);
            this.tlpHeader.Controls.Add(this.lblSousTitre, 0, 1);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(20, 10);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 2;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpHeader.Size = new System.Drawing.Size(854, 44);
            this.tlpHeader.TabIndex = 0;

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Location = new System.Drawing.Point(3, 0);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(196, 17);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Modèle d'ordonnance";

            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Location = new System.Drawing.Point(3, 26);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(287, 16);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Définissez les informations du modèle d'ordonnance.";

            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.tlpBody);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(3, 71);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlBody.Size = new System.Drawing.Size(894, 418);
            this.pnlBody.TabIndex = 1;

            // 
            // tlpBody
            // 
            this.tlpBody.ColumnCount = 1;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.pnlContent, 0, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(16, 12);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Size = new System.Drawing.Size(862, 394);
            this.tlpBody.TabIndex = 0;

            // 
            // pnlContent
            // 
            this.pnlContent.AutoScroll = true;
            this.pnlContent.Controls.Add(this.tlpContent);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(862, 394);
            this.pnlContent.TabIndex = 0;

            // 
            // tlpContent
            // 
            this.tlpContent.ColumnCount = 1;
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Controls.Add(this.pnlSection1, 0, 0);
            this.tlpContent.Controls.Add(this.pnlSection2, 0, 1);
            this.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContent.Location = new System.Drawing.Point(0, 0);
            this.tlpContent.Name = "tlpContent";
            this.tlpContent.RowCount = 2;
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Size = new System.Drawing.Size(862, 394);
            this.tlpContent.TabIndex = 0;

            // 
            // pnlSection1
            // 
            this.pnlSection1.Controls.Add(this.tlpSection1);
            this.pnlSection1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection1.Location = new System.Drawing.Point(0, 0);
            this.pnlSection1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlSection1.Name = "pnlSection1";
            this.pnlSection1.Padding = new System.Windows.Forms.Padding(14);
            this.pnlSection1.Size = new System.Drawing.Size(862, 140);
            this.pnlSection1.TabIndex = 0;

            // 
            // tlpSection1
            // 
            this.tlpSection1.ColumnCount = 3;
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tlpSection1.Controls.Add(this.lblSectionIdentite, 0, 0);
            this.tlpSection1.Controls.Add(this.lblLogoPath, 0, 1);
            this.tlpSection1.Controls.Add(this.txtLogoPath, 1, 1);
            this.tlpSection1.Controls.Add(this.btnBrowseLogo, 2, 1);
            this.tlpSection1.Controls.Add(this.btnClearLogo, 2, 2);
            this.tlpSection1.Controls.Add(this.chkActif, 1, 2);
            this.tlpSection1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection1.Location = new System.Drawing.Point(14, 14);
            this.tlpSection1.Name = "tlpSection1";
            this.tlpSection1.RowCount = 3;
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpSection1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection1.Size = new System.Drawing.Size(834, 112);
            this.tlpSection1.TabIndex = 0;

            // 
            // lblSectionIdentite
            // 
            this.lblSectionIdentite.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSectionIdentite.AutoSize = true;
            this.tlpSection1.SetColumnSpan(this.lblSectionIdentite, 3);
            this.lblSectionIdentite.Location = new System.Drawing.Point(3, 5);
            this.lblSectionIdentite.Name = "lblSectionIdentite";
            this.lblSectionIdentite.Size = new System.Drawing.Size(153, 16);
            this.lblSectionIdentite.TabIndex = 0;
            this.lblSectionIdentite.Text = "Identification du modèle";

            // 
            // lblLogoPath
            // 
            this.lblLogoPath.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLogoPath.AutoSize = true;
            this.lblLogoPath.Location = new System.Drawing.Point(3, 39);
            this.lblLogoPath.Name = "lblLogoPath";
            this.lblLogoPath.Size = new System.Drawing.Size(103, 16);
            this.lblLogoPath.TabIndex = 1;
            this.lblLogoPath.Text = "Chemin du logo";

            // 
            // txtLogoPath
            // 
            this.txtLogoPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLogoPath.Location = new System.Drawing.Point(153, 36);
            this.txtLogoPath.Margin = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.txtLogoPath.MaxLength = 500;
            this.txtLogoPath.Name = "txtLogoPath";
            this.txtLogoPath.Size = new System.Drawing.Size(458, 22);
            this.txtLogoPath.TabIndex = 2;

            // 
            // btnBrowseLogo
            // 
            this.btnBrowseLogo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnBrowseLogo.Location = new System.Drawing.Point(627, 33);
            this.btnBrowseLogo.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.btnBrowseLogo.Name = "btnBrowseLogo";
            this.btnBrowseLogo.Size = new System.Drawing.Size(100, 30);
            this.btnBrowseLogo.TabIndex = 3;
            this.btnBrowseLogo.Text = "Parcourir";
            this.btnBrowseLogo.UseVisualStyleBackColor = true;
            this.btnBrowseLogo.Click += new System.EventHandler(this.BtnBrowseLogo_Click);

            // 
            // btnClearLogo
            // 
            this.btnClearLogo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnClearLogo.Location = new System.Drawing.Point(627, 69);
            this.btnClearLogo.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.btnClearLogo.Name = "btnClearLogo";
            this.btnClearLogo.Size = new System.Drawing.Size(100, 30);
            this.btnClearLogo.TabIndex = 4;
            this.btnClearLogo.Text = "Vider";
            this.btnClearLogo.UseVisualStyleBackColor = true;
            this.btnClearLogo.Click += new System.EventHandler(this.BtnClearLogo_Click);

            // 
            // chkActif
            // 
            this.chkActif.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkActif.AutoSize = true;
            this.chkActif.Checked = true;
            this.chkActif.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActif.Location = new System.Drawing.Point(153, 73);
            this.chkActif.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.chkActif.Name = "chkActif";
            this.chkActif.Size = new System.Drawing.Size(104, 20);
            this.chkActif.TabIndex = 5;
            this.chkActif.Text = "Modèle actif";
            this.chkActif.UseVisualStyleBackColor = true;

            // 
            // pnlSection2
            // 
            this.pnlSection2.Controls.Add(this.tlpSection2);
            this.pnlSection2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSection2.Location = new System.Drawing.Point(0, 150);
            this.pnlSection2.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSection2.Name = "pnlSection2";
            this.pnlSection2.Padding = new System.Windows.Forms.Padding(14);
            this.pnlSection2.Size = new System.Drawing.Size(862, 244);
            this.pnlSection2.TabIndex = 1;

            // 
            // tlpSection2
            // 
            this.tlpSection2.ColumnCount = 2;
            this.tlpSection2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpSection2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSection2.Controls.Add(this.lblSectionTextes, 0, 0);
            this.tlpSection2.Controls.Add(this.lblHeader, 0, 1);
            this.tlpSection2.Controls.Add(this.txtHeader, 1, 1);
            this.tlpSection2.Controls.Add(this.lblFooter, 0, 2);
            this.tlpSection2.Controls.Add(this.txtFooter, 1, 2);
            this.tlpSection2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSection2.Location = new System.Drawing.Point(14, 14);
            this.tlpSection2.Name = "tlpSection2";
            this.tlpSection2.RowCount = 3;
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSection2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSection2.Size = new System.Drawing.Size(834, 216);
            this.tlpSection2.TabIndex = 0;

            // 
            // lblSectionTextes
            // 
            this.lblSectionTextes.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSectionTextes.AutoSize = true;
            this.tlpSection2.SetColumnSpan(this.lblSectionTextes, 2);
            this.lblSectionTextes.Location = new System.Drawing.Point(3, 5);
            this.lblSectionTextes.Name = "lblSectionTextes";
            this.lblSectionTextes.Size = new System.Drawing.Size(143, 16);
            this.lblSectionTextes.TabIndex = 0;
            this.lblSectionTextes.Text = "Textes de l'ordonnance";

            // 
            // lblHeader
            // 
            this.lblHeader.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(3, 31);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(98, 16);
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "Texte d'entête";

            // 
            // txtHeader
            // 
            this.txtHeader.AcceptsReturn = true;
            this.txtHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHeader.Location = new System.Drawing.Point(153, 29);
            this.txtHeader.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.txtHeader.Multiline = true;
            this.txtHeader.Name = "txtHeader";
            this.txtHeader.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHeader.Size = new System.Drawing.Size(678, 74);
            this.txtHeader.TabIndex = 2;

            // 
            // lblFooter
            // 
            this.lblFooter.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFooter.AutoSize = true;
            this.lblFooter.Location = new System.Drawing.Point(3, 113);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(89, 16);
            this.lblFooter.TabIndex = 3;
            this.lblFooter.Text = "Texte de pied";

            // 
            // txtFooter
            // 
            this.txtFooter.AcceptsReturn = true;
            this.txtFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFooter.Location = new System.Drawing.Point(153, 111);
            this.txtFooter.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.txtFooter.Multiline = true;
            this.txtFooter.Name = "txtFooter";
            this.txtFooter.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFooter.Size = new System.Drawing.Size(678, 102);
            this.txtFooter.TabIndex = 4;

            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(3, 489);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlFooter.Size = new System.Drawing.Size(894, 62);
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
            this.tlpFooter.Size = new System.Drawing.Size(862, 42);
            this.tlpFooter.TabIndex = 0;

            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnAnnuler);
            this.flpActions.Controls.Add(this.btnSauvegarder);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpActions.Location = new System.Drawing.Point(3, 3);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(856, 36);
            this.flpActions.TabIndex = 0;
            this.flpActions.WrapContents = false;

            // 
            // btnAnnuler
            // 
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnuler.Location = new System.Drawing.Point(756, 3);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(100, 30);
            this.btnAnnuler.TabIndex = 0;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.BtnAnnuler_Click);

            // 
            // btnSauvegarder
            // 
            this.btnSauvegarder.Location = new System.Drawing.Point(628, 3);
            this.btnSauvegarder.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.btnSauvegarder.Name = "btnSauvegarder";
            this.btnSauvegarder.Size = new System.Drawing.Size(120, 30);
            this.btnSauvegarder.TabIndex = 1;
            this.btnSauvegarder.Text = "Sauvegarder";
            this.btnSauvegarder.UseVisualStyleBackColor = true;
            this.btnSauvegarder.Click += new System.EventHandler(this.BtnSauvegarder_Click);

            // 
            // ModeleOrdonnanceEditForm
            // 
            this.AcceptButton = this.btnSauvegarder;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.tlpRoot);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(840, 520);
            this.Name = "ModeleOrdonnanceEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Modèle d'ordonnance";
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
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
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.flpActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}