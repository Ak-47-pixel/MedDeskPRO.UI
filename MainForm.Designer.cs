namespace MedDeskPRO.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Panel pnlContext;
        private System.Windows.Forms.Panel pnlMenuHost;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlMain;

        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label LblMedecin;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.ComboBox CboMedecin;

        private System.Windows.Forms.Button BtnAccueil;
        private System.Windows.Forms.Button BtnPatients;
        private System.Windows.Forms.Button BtnRendezVous;
        private System.Windows.Forms.Button BtnOrdonnances;
        private System.Windows.Forms.Button BtnPaiements;
        private System.Windows.Forms.Button BtnStock;
        private System.Windows.Forms.Button BtnConsommations;
        private System.Windows.Forms.Button BtnModelesOrdonnances;
        private System.Windows.Forms.Button BtnUtilisateurs;
        private System.Windows.Forms.Button BtnLogs;
        private System.Windows.Forms.Button BtnFermerEcran;
        private System.Windows.Forms.Button BtnQuitter;
        private System.Windows.Forms.Button BtnToggleTheme;

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlMenuHost = new System.Windows.Forms.Panel();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.BtnLogs = new System.Windows.Forms.Button();
            this.BtnUtilisateurs = new System.Windows.Forms.Button();
            this.BtnModelesOrdonnances = new System.Windows.Forms.Button();
            this.BtnConsommations = new System.Windows.Forms.Button();
            this.BtnStock = new System.Windows.Forms.Button();
            this.BtnPaiements = new System.Windows.Forms.Button();
            this.BtnOrdonnances = new System.Windows.Forms.Button();
            this.BtnRendezVous = new System.Windows.Forms.Button();
            this.BtnPatients = new System.Windows.Forms.Button();
            this.BtnAccueil = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.BtnQuitter = new System.Windows.Forms.Button();
            this.BtnFermerEcran = new System.Windows.Forms.Button();
            this.pnlContext = new System.Windows.Forms.Panel();
            this.CboMedecin = new System.Windows.Forms.ComboBox();
            this.LblMedecin = new System.Windows.Forms.Label();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.BtnToggleTheme = new System.Windows.Forms.Button();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlLeft.SuspendLayout();
            this.pnlMenuHost.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlContext.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlLeft
            //
            this.pnlLeft.Controls.Add(this.pnlMenuHost);
            this.pnlLeft.Controls.Add(this.pnlFooter);
            this.pnlLeft.Controls.Add(this.pnlContext);
            this.pnlLeft.Controls.Add(this.pnlBrand);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(180, 620);
            this.pnlLeft.TabIndex = 0;
            //
            // pnlMenuHost
            //
            this.pnlMenuHost.Controls.Add(this.pnlMenu);
            this.pnlMenuHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuHost.Location = new System.Drawing.Point(0, 126);
            this.pnlMenuHost.Name = "pnlMenuHost";
            this.pnlMenuHost.Size = new System.Drawing.Size(180, 422);
            this.pnlMenuHost.TabIndex = 2;
            //
            // pnlMenu
            //
            this.pnlMenu.Controls.Add(this.BtnLogs);
            this.pnlMenu.Controls.Add(this.BtnUtilisateurs);
            this.pnlMenu.Controls.Add(this.BtnModelesOrdonnances);
            this.pnlMenu.Controls.Add(this.BtnConsommations);
            this.pnlMenu.Controls.Add(this.BtnStock);
            this.pnlMenu.Controls.Add(this.BtnPaiements);
            this.pnlMenu.Controls.Add(this.BtnOrdonnances);
            this.pnlMenu.Controls.Add(this.BtnRendezVous);
            this.pnlMenu.Controls.Add(this.BtnPatients);
            this.pnlMenu.Controls.Add(this.BtnAccueil);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(180, 422);
            this.pnlMenu.TabIndex = 0;
            //
            // BtnLogs
            //
            this.BtnLogs.Location = new System.Drawing.Point(8, 334);
            this.BtnLogs.Name = "BtnLogs";
            this.BtnLogs.Size = new System.Drawing.Size(164, 28);
            this.BtnLogs.TabIndex = 9;
            this.BtnLogs.Text = "Logs";
            this.BtnLogs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnLogs.UseVisualStyleBackColor = false;
            this.BtnLogs.Click += new System.EventHandler(this.BtnLogsClick);
            //
            // BtnUtilisateurs
            //
            this.BtnUtilisateurs.Location = new System.Drawing.Point(8, 298);
            this.BtnUtilisateurs.Name = "BtnUtilisateurs";
            this.BtnUtilisateurs.Size = new System.Drawing.Size(164, 28);
            this.BtnUtilisateurs.TabIndex = 8;
            this.BtnUtilisateurs.Text = "Utilisateurs";
            this.BtnUtilisateurs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnUtilisateurs.UseVisualStyleBackColor = false;
            this.BtnUtilisateurs.Click += new System.EventHandler(this.BtnUtilisateursClick);
            //
            // BtnModelesOrdonnances
            //
            this.BtnModelesOrdonnances.Location = new System.Drawing.Point(8, 262);
            this.BtnModelesOrdonnances.Name = "BtnModelesOrdonnances";
            this.BtnModelesOrdonnances.Size = new System.Drawing.Size(164, 28);
            this.BtnModelesOrdonnances.TabIndex = 7;
            this.BtnModelesOrdonnances.Text = "Modèles ordonnances";
            this.BtnModelesOrdonnances.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnModelesOrdonnances.UseVisualStyleBackColor = false;
            this.BtnModelesOrdonnances.Click += new System.EventHandler(this.BtnModelesOrdonnancesClick);
            //
            // BtnConsommations
            //
            this.BtnConsommations.Location = new System.Drawing.Point(8, 226);
            this.BtnConsommations.Name = "BtnConsommations";
            this.BtnConsommations.Size = new System.Drawing.Size(164, 28);
            this.BtnConsommations.TabIndex = 6;
            this.BtnConsommations.Text = "Consommations";
            this.BtnConsommations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnConsommations.UseVisualStyleBackColor = false;
            this.BtnConsommations.Click += new System.EventHandler(this.BtnConsommationsClick);
            //
            // BtnStock
            //
            this.BtnStock.Location = new System.Drawing.Point(8, 190);
            this.BtnStock.Name = "BtnStock";
            this.BtnStock.Size = new System.Drawing.Size(164, 28);
            this.BtnStock.TabIndex = 5;
            this.BtnStock.Text = "Stock";
            this.BtnStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnStock.UseVisualStyleBackColor = false;
            this.BtnStock.Click += new System.EventHandler(this.BtnStockClick);
            //
            // BtnPaiements
            //
            this.BtnPaiements.Location = new System.Drawing.Point(8, 118);
            this.BtnPaiements.Name = "BtnPaiements";
            this.BtnPaiements.Size = new System.Drawing.Size(164, 28);
            this.BtnPaiements.TabIndex = 4;
            this.BtnPaiements.Text = "Paiements";
            this.BtnPaiements.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnPaiements.UseVisualStyleBackColor = false;
            this.BtnPaiements.Click += new System.EventHandler(this.BtnPaiementsClick);
            //
            // BtnOrdonnances
            //
            this.BtnOrdonnances.Location = new System.Drawing.Point(8, 154);
            this.BtnOrdonnances.Name = "BtnOrdonnances";
            this.BtnOrdonnances.Size = new System.Drawing.Size(164, 28);
            this.BtnOrdonnances.TabIndex = 3;
            this.BtnOrdonnances.Text = "Ordonnances";
            this.BtnOrdonnances.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnOrdonnances.UseVisualStyleBackColor = false;
            this.BtnOrdonnances.Click += new System.EventHandler(this.BtnOrdonnancesClick);
            //
            // BtnRendezVous
            //
            this.BtnRendezVous.Location = new System.Drawing.Point(8, 82);
            this.BtnRendezVous.Name = "BtnRendezVous";
            this.BtnRendezVous.Size = new System.Drawing.Size(164, 28);
            this.BtnRendezVous.TabIndex = 2;
            this.BtnRendezVous.Text = "Rendez-vous";
            this.BtnRendezVous.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnRendezVous.UseVisualStyleBackColor = false;
            this.BtnRendezVous.Click += new System.EventHandler(this.BtnRendezVousClick);
            //
            // BtnPatients
            //
            this.BtnPatients.Location = new System.Drawing.Point(8, 46);
            this.BtnPatients.Name = "BtnPatients";
            this.BtnPatients.Size = new System.Drawing.Size(164, 28);
            this.BtnPatients.TabIndex = 1;
            this.BtnPatients.Text = "Patients";
            this.BtnPatients.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnPatients.UseVisualStyleBackColor = false;
            this.BtnPatients.Click += new System.EventHandler(this.BtnPatientsClick);
            //
            // BtnAccueil
            //
            this.BtnAccueil.Location = new System.Drawing.Point(8, 10);
            this.BtnAccueil.Name = "BtnAccueil";
            this.BtnAccueil.Size = new System.Drawing.Size(164, 28);
            this.BtnAccueil.TabIndex = 0;
            this.BtnAccueil.Text = "Accueil";
            this.BtnAccueil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnAccueil.UseVisualStyleBackColor = false;
            this.BtnAccueil.Click += new System.EventHandler(this.BtnAccueilClick);
            //
            // pnlFooter
            //
            this.pnlFooter.Controls.Add(this.BtnQuitter);
            this.pnlFooter.Controls.Add(this.BtnFermerEcran);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 548);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(180, 72);
            this.pnlFooter.TabIndex = 3;
            //
            // BtnQuitter
            //
            this.BtnQuitter.Location = new System.Drawing.Point(8, 40);
            this.BtnQuitter.Name = "BtnQuitter";
            this.BtnQuitter.Size = new System.Drawing.Size(164, 26);
            this.BtnQuitter.TabIndex = 1;
            this.BtnQuitter.Text = "Quitter";
            this.BtnQuitter.UseVisualStyleBackColor = false;
            this.BtnQuitter.Click += new System.EventHandler(this.BtnQuitterClick);
            //
            // BtnFermerEcran
            //
            this.BtnFermerEcran.Location = new System.Drawing.Point(8, 8);
            this.BtnFermerEcran.Name = "BtnFermerEcran";
            this.BtnFermerEcran.Size = new System.Drawing.Size(164, 26);
            this.BtnFermerEcran.TabIndex = 0;
            this.BtnFermerEcran.Text = "Fermer l’écran";
            this.BtnFermerEcran.UseVisualStyleBackColor = false;
            this.BtnFermerEcran.Click += new System.EventHandler(this.BtnFermerEcranClick);
            //
            // pnlContext
            //
            this.pnlContext.Controls.Add(this.CboMedecin);
            this.pnlContext.Controls.Add(this.LblMedecin);
            this.pnlContext.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlContext.Location = new System.Drawing.Point(0, 46);
            this.pnlContext.Name = "pnlContext";
            this.pnlContext.Size = new System.Drawing.Size(180, 80);
            this.pnlContext.TabIndex = 1;
            //
            // CboMedecin
            //
            this.CboMedecin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboMedecin.FormattingEnabled = true;
            this.CboMedecin.Location = new System.Drawing.Point(8, 28);
            this.CboMedecin.Name = "CboMedecin";
            this.CboMedecin.Size = new System.Drawing.Size(164, 24);
            this.CboMedecin.TabIndex = 1;
            this.CboMedecin.SelectedIndexChanged += new System.EventHandler(this.CboMedecinSelectedIndexChanged);
            //
            // LblMedecin
            //
            this.LblMedecin.AutoSize = true;
            this.LblMedecin.Location = new System.Drawing.Point(8, 6);
            this.LblMedecin.Name = "LblMedecin";
            this.LblMedecin.Size = new System.Drawing.Size(106, 16);
            this.LblMedecin.TabIndex = 0;
            this.LblMedecin.Text = "Médecin courant";
            //
            // pnlBrand
            //
            this.pnlBrand.Controls.Add(this.lblUser);
            this.pnlBrand.Controls.Add(this.lblAppName);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(180, 46);
            this.pnlBrand.TabIndex = 0;
            //
            // lblUser
            //
            this.lblUser.Location = new System.Drawing.Point(8, 25);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(164, 18);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Non connecté";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAppName
            //
            this.lblAppName.Location = new System.Drawing.Point(8, 4);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(164, 20);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "MedDeskPRO";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.BtnToggleTheme);
            this.pnlHeader.Controls.Add(this.lblSousTitre);
            this.pnlHeader.Controls.Add(this.lblTitre);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(180, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 46);
            this.pnlHeader.TabIndex = 1;
            //
            // BtnToggleTheme
            //
            this.BtnToggleTheme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnToggleTheme.Location = new System.Drawing.Point(882, 10);
            this.BtnToggleTheme.Name = "BtnToggleTheme";
            this.BtnToggleTheme.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.BtnToggleTheme.Size = new System.Drawing.Size(96, 26);
            this.BtnToggleTheme.TabIndex = 2;
            this.BtnToggleTheme.Text = "Thème";
            this.BtnToggleTheme.UseVisualStyleBackColor = false;
            this.BtnToggleTheme.Click += new System.EventHandler(this.BtnToggleThemeClick);
            //
            // lblSousTitre
            //
            this.lblSousTitre.Location = new System.Drawing.Point(10, 26);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(760, 16);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Vue d’ensemble, accès rapide aux modules et contexte actif.";
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTitre
            //
            this.lblTitre.Location = new System.Drawing.Point(10, 4);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(480, 22);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Tableau de bord";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlMain
            //
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(180, 46);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1000, 574);
            this.pnlMain.TabIndex = 2;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 620);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlLeft);
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MedDeskPRO - Dashboard";
            this.Load += new System.EventHandler(this.MainFormLoad);
            this.pnlLeft.ResumeLayout(false);
            this.pnlMenuHost.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlContext.ResumeLayout(false);
            this.pnlContext.PerformLayout();
            this.pnlBrand.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
