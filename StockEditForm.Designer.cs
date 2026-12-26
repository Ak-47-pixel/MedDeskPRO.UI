namespace MedDeskPRO.UI
{
    partial class StockEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblNomArticle;
        private System.Windows.Forms.TextBox txtNomArticle;
        private System.Windows.Forms.Label lblUnite;
        private System.Windows.Forms.TextBox txtUnite;
        private System.Windows.Forms.Label lblQuantiteInitiale;
        private System.Windows.Forms.NumericUpDown nudQuantiteInitiale;
        private System.Windows.Forms.Label lblStockMinimum;
        private System.Windows.Forms.NumericUpDown nudStockMinimum;
        private System.Windows.Forms.Label lblPrixUnitaire;
        private System.Windows.Forms.NumericUpDown nudPrixUnitaire;
        private System.Windows.Forms.Label lblDateEntree;
        private System.Windows.Forms.DateTimePicker dtpDateEntree;
        private System.Windows.Forms.Label lblReference;
        private System.Windows.Forms.TextBox txtReference;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.TextBox txtDetails;
        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.Label lblQuantiteValeur;
        private System.Windows.Forms.Label lblActif;
        private System.Windows.Forms.Label lblActifValeur;
        private System.Windows.Forms.Label lblSousSeuil;
        private System.Windows.Forms.Label lblSousSeuilValeur;
        private System.Windows.Forms.Label lblAideQuantite;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnAnnuler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblNomArticle = new System.Windows.Forms.Label();
            this.txtNomArticle = new System.Windows.Forms.TextBox();
            this.lblUnite = new System.Windows.Forms.Label();
            this.txtUnite = new System.Windows.Forms.TextBox();
            this.lblQuantiteInitiale = new System.Windows.Forms.Label();
            this.nudQuantiteInitiale = new System.Windows.Forms.NumericUpDown();
            this.lblStockMinimum = new System.Windows.Forms.Label();
            this.nudStockMinimum = new System.Windows.Forms.NumericUpDown();
            this.lblPrixUnitaire = new System.Windows.Forms.Label();
            this.nudPrixUnitaire = new System.Windows.Forms.NumericUpDown();
            this.lblDateEntree = new System.Windows.Forms.Label();
            this.dtpDateEntree = new System.Windows.Forms.DateTimePicker();
            this.lblReference = new System.Windows.Forms.Label();
            this.txtReference = new System.Windows.Forms.TextBox();
            this.lblDetails = new System.Windows.Forms.Label();
            this.txtDetails = new System.Windows.Forms.TextBox();
            this.lblQuantite = new System.Windows.Forms.Label();
            this.lblQuantiteValeur = new System.Windows.Forms.Label();
            this.lblActif = new System.Windows.Forms.Label();
            this.lblActifValeur = new System.Windows.Forms.Label();
            this.lblSousSeuil = new System.Windows.Forms.Label();
            this.lblSousSeuilValeur = new System.Windows.Forms.Label();
            this.lblAideQuantite = new System.Windows.Forms.Label();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantiteInitiale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStockMinimum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrixUnitaire)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(12, 9);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(660, 28);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Article de stock";
            // 
            // lblNomArticle
            // 
            this.lblNomArticle.AutoSize = true;
            this.lblNomArticle.Location = new System.Drawing.Point(14, 52);
            this.lblNomArticle.Name = "lblNomArticle";
            this.lblNomArticle.Size = new System.Drawing.Size(96, 15);
            this.lblNomArticle.TabIndex = 1;
            this.lblNomArticle.Text = "Nom de l'article";
            // 
            // txtNomArticle
            // 
            this.txtNomArticle.Location = new System.Drawing.Point(17, 70);
            this.txtNomArticle.Name = "txtNomArticle";
            this.txtNomArticle.Size = new System.Drawing.Size(310, 23);
            this.txtNomArticle.TabIndex = 2;
            // 
            // lblUnite
            // 
            this.lblUnite.AutoSize = true;
            this.lblUnite.Location = new System.Drawing.Point(347, 52);
            this.lblUnite.Name = "lblUnite";
            this.lblUnite.Size = new System.Drawing.Size(35, 15);
            this.lblUnite.TabIndex = 3;
            this.lblUnite.Text = "Unité";
            // 
            // txtUnite
            // 
            this.txtUnite.Location = new System.Drawing.Point(350, 70);
            this.txtUnite.Name = "txtUnite";
            this.txtUnite.Size = new System.Drawing.Size(120, 23);
            this.txtUnite.TabIndex = 4;
            // 
            // lblQuantiteInitiale
            // 
            this.lblQuantiteInitiale.AutoSize = true;
            this.lblQuantiteInitiale.Location = new System.Drawing.Point(14, 107);
            this.lblQuantiteInitiale.Name = "lblQuantiteInitiale";
            this.lblQuantiteInitiale.Size = new System.Drawing.Size(92, 15);
            this.lblQuantiteInitiale.TabIndex = 5;
            this.lblQuantiteInitiale.Text = "Quantité initiale";
            // 
            // nudQuantiteInitiale
            // 
            this.nudQuantiteInitiale.Location = new System.Drawing.Point(17, 125);
            this.nudQuantiteInitiale.Name = "nudQuantiteInitiale";
            this.nudQuantiteInitiale.Size = new System.Drawing.Size(130, 23);
            this.nudQuantiteInitiale.TabIndex = 6;
            // 
            // lblStockMinimum
            // 
            this.lblStockMinimum.AutoSize = true;
            this.lblStockMinimum.Location = new System.Drawing.Point(170, 107);
            this.lblStockMinimum.Name = "lblStockMinimum";
            this.lblStockMinimum.Size = new System.Drawing.Size(92, 15);
            this.lblStockMinimum.TabIndex = 7;
            this.lblStockMinimum.Text = "Stock minimum";
            // 
            // nudStockMinimum
            // 
            this.nudStockMinimum.Location = new System.Drawing.Point(173, 125);
            this.nudStockMinimum.Name = "nudStockMinimum";
            this.nudStockMinimum.Size = new System.Drawing.Size(130, 23);
            this.nudStockMinimum.TabIndex = 8;
            // 
            // lblPrixUnitaire
            // 
            this.lblPrixUnitaire.AutoSize = true;
            this.lblPrixUnitaire.Location = new System.Drawing.Point(326, 107);
            this.lblPrixUnitaire.Name = "lblPrixUnitaire";
            this.lblPrixUnitaire.Size = new System.Drawing.Size(67, 15);
            this.lblPrixUnitaire.TabIndex = 9;
            this.lblPrixUnitaire.Text = "Prix unitaire";
            // 
            // nudPrixUnitaire
            // 
            this.nudPrixUnitaire.Location = new System.Drawing.Point(329, 125);
            this.nudPrixUnitaire.Name = "nudPrixUnitaire";
            this.nudPrixUnitaire.Size = new System.Drawing.Size(120, 23);
            this.nudPrixUnitaire.TabIndex = 10;
            // 
            // lblDateEntree
            // 
            this.lblDateEntree.AutoSize = true;
            this.lblDateEntree.Location = new System.Drawing.Point(14, 189);
            this.lblDateEntree.Name = "lblDateEntree";
            this.lblDateEntree.Size = new System.Drawing.Size(77, 15);
            this.lblDateEntree.TabIndex = 11;
            this.lblDateEntree.Text = "Date d'entrée";
            // 
            // dtpDateEntree
            // 
            this.dtpDateEntree.Location = new System.Drawing.Point(17, 207);
            this.dtpDateEntree.Name = "dtpDateEntree";
            this.dtpDateEntree.Size = new System.Drawing.Size(120, 23);
            this.dtpDateEntree.TabIndex = 12;
            // 
            // lblReference
            // 
            this.lblReference.AutoSize = true;
            this.lblReference.Location = new System.Drawing.Point(170, 189);
            this.lblReference.Name = "lblReference";
            this.lblReference.Size = new System.Drawing.Size(61, 15);
            this.lblReference.TabIndex = 13;
            this.lblReference.Text = "Référence";
            // 
            // txtReference
            // 
            this.txtReference.Location = new System.Drawing.Point(173, 207);
            this.txtReference.Name = "txtReference";
            this.txtReference.Size = new System.Drawing.Size(276, 23);
            this.txtReference.TabIndex = 14;
            // 
            // lblDetails
            // 
            this.lblDetails.AutoSize = true;
            this.lblDetails.Location = new System.Drawing.Point(14, 245);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(43, 15);
            this.lblDetails.TabIndex = 15;
            this.lblDetails.Text = "Détails";
            // 
            // txtDetails
            // 
            this.txtDetails.Location = new System.Drawing.Point(17, 263);
            this.txtDetails.Multiline = true;
            this.txtDetails.Name = "txtDetails";
            this.txtDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetails.Size = new System.Drawing.Size(432, 110);
            this.txtDetails.TabIndex = 16;
            // 
            // lblQuantite
            // 
            this.lblQuantite.AutoSize = true;
            this.lblQuantite.Location = new System.Drawing.Point(487, 70);
            this.lblQuantite.Name = "lblQuantite";
            this.lblQuantite.Size = new System.Drawing.Size(51, 15);
            this.lblQuantite.TabIndex = 17;
            this.lblQuantite.Text = "Quantité";
            // 
            // lblQuantiteValeur
            // 
            this.lblQuantiteValeur.AutoSize = true;
            this.lblQuantiteValeur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuantiteValeur.Location = new System.Drawing.Point(487, 88);
            this.lblQuantiteValeur.Name = "lblQuantiteValeur";
            this.lblQuantiteValeur.Size = new System.Drawing.Size(31, 15);
            this.lblQuantiteValeur.TabIndex = 18;
            this.lblQuantiteValeur.Text = "0,00";
            // 
            // lblActif
            // 
            this.lblActif.AutoSize = true;
            this.lblActif.Location = new System.Drawing.Point(487, 125);
            this.lblActif.Name = "lblActif";
            this.lblActif.Size = new System.Drawing.Size(31, 15);
            this.lblActif.TabIndex = 19;
            this.lblActif.Text = "Actif";
            // 
            // lblActifValeur
            // 
            this.lblActifValeur.AutoSize = true;
            this.lblActifValeur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActifValeur.Location = new System.Drawing.Point(487, 143);
            this.lblActifValeur.Name = "lblActifValeur";
            this.lblActifValeur.Size = new System.Drawing.Size(25, 15);
            this.lblActifValeur.TabIndex = 20;
            this.lblActifValeur.Text = "Oui";
            // 
            // lblSousSeuil
            // 
            this.lblSousSeuil.AutoSize = true;
            this.lblSousSeuil.Location = new System.Drawing.Point(487, 181);
            this.lblSousSeuil.Name = "lblSousSeuil";
            this.lblSousSeuil.Size = new System.Drawing.Size(60, 15);
            this.lblSousSeuil.TabIndex = 21;
            this.lblSousSeuil.Text = "Sous seuil";
            // 
            // lblSousSeuilValeur
            // 
            this.lblSousSeuilValeur.AutoSize = true;
            this.lblSousSeuilValeur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSousSeuilValeur.Location = new System.Drawing.Point(487, 199);
            this.lblSousSeuilValeur.Name = "lblSousSeuilValeur";
            this.lblSousSeuilValeur.Size = new System.Drawing.Size(31, 15);
            this.lblSousSeuilValeur.TabIndex = 22;
            this.lblSousSeuilValeur.Text = "Non";
            // 
            // lblAideQuantite
            // 
            this.lblAideQuantite.Location = new System.Drawing.Point(17, 156);
            this.lblAideQuantite.Name = "lblAideQuantite";
            this.lblAideQuantite.Size = new System.Drawing.Size(432, 24);
            this.lblAideQuantite.TabIndex = 23;
            this.lblAideQuantite.Text = "Information quantité";
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(374, 390);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(90, 30);
            this.btnEnregistrer.TabIndex = 24;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(470, 390);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(90, 30);
            this.btnAnnuler.TabIndex = 25;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // StockEditForm
            // 
            this.ClientSize = new System.Drawing.Size(684, 441);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.lblAideQuantite);
            this.Controls.Add(this.lblSousSeuilValeur);
            this.Controls.Add(this.lblSousSeuil);
            this.Controls.Add(this.lblActifValeur);
            this.Controls.Add(this.lblActif);
            this.Controls.Add(this.lblQuantiteValeur);
            this.Controls.Add(this.lblQuantite);
            this.Controls.Add(this.txtDetails);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.txtReference);
            this.Controls.Add(this.lblReference);
            this.Controls.Add(this.dtpDateEntree);
            this.Controls.Add(this.lblDateEntree);
            this.Controls.Add(this.nudPrixUnitaire);
            this.Controls.Add(this.lblPrixUnitaire);
            this.Controls.Add(this.nudStockMinimum);
            this.Controls.Add(this.lblStockMinimum);
            this.Controls.Add(this.nudQuantiteInitiale);
            this.Controls.Add(this.lblQuantiteInitiale);
            this.Controls.Add(this.txtUnite);
            this.Controls.Add(this.lblUnite);
            this.Controls.Add(this.txtNomArticle);
            this.Controls.Add(this.lblNomArticle);
            this.Controls.Add(this.lblTitre);
            this.Name = "StockEditForm";
            this.Text = "Article de stock";
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantiteInitiale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStockMinimum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrixUnitaire)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}