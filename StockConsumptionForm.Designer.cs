using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class StockConsumptionForm
    {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlArticleCard = new System.Windows.Forms.Panel();
            this.tlpArticle = new System.Windows.Forms.TableLayoutPanel();
            this.lblArticle = new System.Windows.Forms.Label();
            this.lblArticleValeur = new System.Windows.Forms.Label();
            this.btnChoisirArticle = new System.Windows.Forms.Button();
            this.lblUnite = new System.Windows.Forms.Label();
            this.lblUniteValeur = new System.Windows.Forms.Label();
            this.lblDisponible = new System.Windows.Forms.Label();
            this.lblDisponibleValeur = new System.Windows.Forms.Label();
            this.lblPrix = new System.Windows.Forms.Label();
            this.lblPrixValeur = new System.Windows.Forms.Label();
            this.pnlSaisieCard = new System.Windows.Forms.Panel();
            this.tlpSaisie = new System.Windows.Forms.TableLayoutPanel();
            this.lblQuantite = new System.Windows.Forms.Label();
            this.nudQuantite = new System.Windows.Forms.NumericUpDown();
            this.lblDateConsommation = new System.Windows.Forms.Label();
            this.lblDateConsommationValeur = new System.Windows.Forms.Label();
            this.lblCommentaire = new System.Windows.Forms.Label();
            this.txtCommentaire = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();

            this.pnlRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlArticleCard.SuspendLayout();
            this.tlpArticle.SuspendLayout();
            this.pnlSaisieCard.SuspendLayout();
            this.tlpSaisie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantite)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.flpFooter.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlRoot
            // 
            this.pnlRoot.ColumnCount = 1;
            this.pnlRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.pnlRoot.Controls.Add(this.pnlArticleCard, 0, 1);
            this.pnlRoot.Controls.Add(this.pnlSaisieCard, 0, 2);
            this.pnlRoot.Controls.Add(this.pnlFooter, 0, 3);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(16);
            this.pnlRoot.RowCount = 4;
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 74F));
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.pnlRoot.Size = new System.Drawing.Size(684, 501);
            this.pnlRoot.TabIndex = 0;

            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblSousTitre);
            this.pnlHeader.Controls.Add(this.lblTitre);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(19, 19);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlHeader.Size = new System.Drawing.Size(646, 68);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoEllipsis = true;
            this.lblSousTitre.Location = new System.Drawing.Point(18, 38);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(600, 18);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Sélectionnez un article, renseignez la quantité à sortir et validez la consommation.";

            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Location = new System.Drawing.Point(16, 12);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(189, 20);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Enregistrer une consommation";

            // 
            // pnlArticleCard
            // 
            this.pnlArticleCard.Controls.Add(this.tlpArticle);
            this.pnlArticleCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlArticleCard.Location = new System.Drawing.Point(19, 93);
            this.pnlArticleCard.Name = "pnlArticleCard";
            this.pnlArticleCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlArticleCard.Size = new System.Drawing.Size(646, 142);
            this.pnlArticleCard.TabIndex = 1;

            // 
            // tlpArticle
            // 
            this.tlpArticle.ColumnCount = 3;
            this.tlpArticle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpArticle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpArticle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpArticle.Controls.Add(this.lblArticle, 0, 0);
            this.tlpArticle.Controls.Add(this.lblArticleValeur, 1, 0);
            this.tlpArticle.Controls.Add(this.btnChoisirArticle, 2, 0);
            this.tlpArticle.Controls.Add(this.lblUnite, 0, 1);
            this.tlpArticle.Controls.Add(this.lblUniteValeur, 1, 1);
            this.tlpArticle.Controls.Add(this.lblDisponible, 0, 2);
            this.tlpArticle.Controls.Add(this.lblDisponibleValeur, 1, 2);
            this.tlpArticle.Controls.Add(this.lblPrix, 0, 3);
            this.tlpArticle.Controls.Add(this.lblPrixValeur, 1, 3);
            this.tlpArticle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpArticle.Location = new System.Drawing.Point(16, 16);
            this.tlpArticle.Name = "tlpArticle";
            this.tlpArticle.RowCount = 4;
            this.tlpArticle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpArticle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpArticle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpArticle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpArticle.Size = new System.Drawing.Size(614, 110);
            this.tlpArticle.TabIndex = 0;

            // 
            // lblArticle
            // 
            this.lblArticle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblArticle.AutoSize = true;
            this.lblArticle.Location = new System.Drawing.Point(3, 8);
            this.lblArticle.Name = "lblArticle";
            this.lblArticle.Size = new System.Drawing.Size(44, 15);
            this.lblArticle.TabIndex = 0;
            this.lblArticle.Text = "Article";

            // 
            // lblArticleValeur
            // 
            this.lblArticleValeur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblArticleValeur.AutoEllipsis = true;
            this.lblArticleValeur.Location = new System.Drawing.Point(113, 6);
            this.lblArticleValeur.Name = "lblArticleValeur";
            this.lblArticleValeur.Size = new System.Drawing.Size(368, 20);
            this.lblArticleValeur.TabIndex = 1;
            this.lblArticleValeur.Text = "-";

            // 
            // btnChoisirArticle
            // 
            this.btnChoisirArticle.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnChoisirArticle.Location = new System.Drawing.Point(493, 2);
            this.btnChoisirArticle.Margin = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.btnChoisirArticle.Name = "btnChoisirArticle";
            this.btnChoisirArticle.Size = new System.Drawing.Size(121, 28);
            this.btnChoisirArticle.TabIndex = 2;
            this.btnChoisirArticle.Text = "Choisir l’article";
            this.btnChoisirArticle.UseVisualStyleBackColor = true;
            this.btnChoisirArticle.Click += new System.EventHandler(this.btnChoisirArticle_Click);

            // 
            // lblUnite
            // 
            this.lblUnite.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUnite.AutoSize = true;
            this.lblUnite.Location = new System.Drawing.Point(3, 40);
            this.lblUnite.Name = "lblUnite";
            this.lblUnite.Size = new System.Drawing.Size(34, 15);
            this.lblUnite.TabIndex = 3;
            this.lblUnite.Text = "Unité";

            // 
            // lblUniteValeur
            // 
            this.lblUniteValeur.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUniteValeur.AutoSize = true;
            this.lblUniteValeur.Location = new System.Drawing.Point(113, 40);
            this.lblUniteValeur.Name = "lblUniteValeur";
            this.lblUniteValeur.Size = new System.Drawing.Size(12, 15);
            this.lblUniteValeur.TabIndex = 4;
            this.lblUniteValeur.Text = "-";

            // 
            // lblDisponible
            // 
            this.lblDisponible.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDisponible.AutoSize = true;
            this.lblDisponible.Location = new System.Drawing.Point(3, 68);
            this.lblDisponible.Name = "lblDisponible";
            this.lblDisponible.Size = new System.Drawing.Size(63, 15);
            this.lblDisponible.TabIndex = 5;
            this.lblDisponible.Text = "Disponible";

            // 
            // lblDisponibleValeur
            // 
            this.lblDisponibleValeur.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDisponibleValeur.AutoSize = true;
            this.lblDisponibleValeur.Location = new System.Drawing.Point(113, 68);
            this.lblDisponibleValeur.Name = "lblDisponibleValeur";
            this.lblDisponibleValeur.Size = new System.Drawing.Size(31, 15);
            this.lblDisponibleValeur.TabIndex = 6;
            this.lblDisponibleValeur.Text = "0,00";

            // 
            // lblPrix
            // 
            this.lblPrix.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPrix.AutoSize = true;
            this.lblPrix.Location = new System.Drawing.Point(3, 96);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Size = new System.Drawing.Size(69, 15);
            this.lblPrix.TabIndex = 7;
            this.lblPrix.Text = "Prix unitaire";

            // 
            // lblPrixValeur
            // 
            this.lblPrixValeur.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPrixValeur.AutoSize = true;
            this.lblPrixValeur.Location = new System.Drawing.Point(113, 96);
            this.lblPrixValeur.Name = "lblPrixValeur";
            this.lblPrixValeur.Size = new System.Drawing.Size(31, 15);
            this.lblPrixValeur.TabIndex = 8;
            this.lblPrixValeur.Text = "0,00";

            // 
            // pnlSaisieCard
            // 
            this.pnlSaisieCard.Controls.Add(this.tlpSaisie);
            this.pnlSaisieCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSaisieCard.Location = new System.Drawing.Point(19, 241);
            this.pnlSaisieCard.Name = "pnlSaisieCard";
            this.pnlSaisieCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlSaisieCard.Size = new System.Drawing.Size(646, 183);
            this.pnlSaisieCard.TabIndex = 2;

            // 
            // tlpSaisie
            // 
            this.tlpSaisie.ColumnCount = 2;
            this.tlpSaisie.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            this.tlpSaisie.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSaisie.Controls.Add(this.lblQuantite, 0, 0);
            this.tlpSaisie.Controls.Add(this.nudQuantite, 1, 0);
            this.tlpSaisie.Controls.Add(this.lblDateConsommation, 0, 1);
            this.tlpSaisie.Controls.Add(this.lblDateConsommationValeur, 1, 1);
            this.tlpSaisie.Controls.Add(this.lblCommentaire, 0, 2);
            this.tlpSaisie.Controls.Add(this.txtCommentaire, 1, 2);
            this.tlpSaisie.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSaisie.Location = new System.Drawing.Point(16, 16);
            this.tlpSaisie.Name = "tlpSaisie";
            this.tlpSaisie.RowCount = 3;
            this.tlpSaisie.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpSaisie.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpSaisie.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSaisie.Size = new System.Drawing.Size(614, 151);
            this.tlpSaisie.TabIndex = 0;

            // 
            // lblQuantite
            // 
            this.lblQuantite.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblQuantite.AutoSize = true;
            this.lblQuantite.Location = new System.Drawing.Point(3, 9);
            this.lblQuantite.Name = "lblQuantite";
            this.lblQuantite.Size = new System.Drawing.Size(101, 15);
            this.lblQuantite.TabIndex = 0;
            this.lblQuantite.Text = "Quantité à sortir";

            // 
            // nudQuantite
            // 
            this.nudQuantite.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudQuantite.Location = new System.Drawing.Point(138, 5);
            this.nudQuantite.Name = "nudQuantite";
            this.nudQuantite.Size = new System.Drawing.Size(160, 23);
            this.nudQuantite.TabIndex = 1;

            // 
            // lblDateConsommation
            // 
            this.lblDateConsommation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDateConsommation.AutoSize = true;
            this.lblDateConsommation.Location = new System.Drawing.Point(3, 41);
            this.lblDateConsommation.Name = "lblDateConsommation";
            this.lblDateConsommation.Size = new System.Drawing.Size(34, 15);
            this.lblDateConsommation.TabIndex = 2;
            this.lblDateConsommation.Text = "Date";

            // 
            // lblDateConsommationValeur
            // 
            this.lblDateConsommationValeur.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDateConsommationValeur.AutoSize = true;
            this.lblDateConsommationValeur.Location = new System.Drawing.Point(138, 41);
            this.lblDateConsommationValeur.Name = "lblDateConsommationValeur";
            this.lblDateConsommationValeur.Size = new System.Drawing.Size(66, 15);
            this.lblDateConsommationValeur.TabIndex = 3;
            this.lblDateConsommationValeur.Text = "Aujourd’hui";

            // 
            // lblCommentaire
            // 
            this.lblCommentaire.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCommentaire.AutoSize = true;
            this.lblCommentaire.Location = new System.Drawing.Point(3, 74);
            this.lblCommentaire.Name = "lblCommentaire";
            this.lblCommentaire.Size = new System.Drawing.Size(75, 15);
            this.lblCommentaire.TabIndex = 4;
            this.lblCommentaire.Text = "Commentaire";

            // 
            // txtCommentaire
            // 
            this.txtCommentaire.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCommentaire.Location = new System.Drawing.Point(138, 67);
            this.txtCommentaire.Multiline = true;
            this.txtCommentaire.Name = "txtCommentaire";
            this.txtCommentaire.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCommentaire.Size = new System.Drawing.Size(473, 81);
            this.txtCommentaire.TabIndex = 5;

            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.flpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(19, 430);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(646, 52);
            this.pnlFooter.TabIndex = 3;

            // 
            // flpFooter
            // 
            this.flpFooter.Controls.Add(this.btnAnnuler);
            this.flpFooter.Controls.Add(this.btnEnregistrer);
            this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpFooter.Location = new System.Drawing.Point(0, 0);
            this.flpFooter.Name = "flpFooter";
            this.flpFooter.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpFooter.Size = new System.Drawing.Size(646, 52);
            this.flpFooter.TabIndex = 0;
            this.flpFooter.WrapContents = false;

            // 
            // btnAnnuler
            // 
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnuler.Location = new System.Drawing.Point(531, 8);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(115, 34);
            this.btnAnnuler.TabIndex = 1;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;

            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(408, 8);
            this.btnEnregistrer.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(115, 34);
            this.btnEnregistrer.TabIndex = 0;
            this.btnEnregistrer.Text = "Valider";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);

            // 
            // StockConsumptionForm
            // 
            this.AcceptButton = this.btnEnregistrer;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(684, 501);
            this.Controls.Add(this.pnlRoot);
            this.MinimumSize = new System.Drawing.Size(700, 540);
            this.Name = "StockConsumptionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Consommation de stock";

            this.pnlRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlArticleCard.ResumeLayout(false);
            this.tlpArticle.ResumeLayout(false);
            this.tlpArticle.PerformLayout();
            this.pnlSaisieCard.ResumeLayout(false);
            this.tlpSaisie.ResumeLayout(false);
            this.tlpSaisie.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantite)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.flpFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel pnlRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlArticleCard;
        private System.Windows.Forms.TableLayoutPanel tlpArticle;
        private System.Windows.Forms.Label lblArticle;
        private System.Windows.Forms.Label lblArticleValeur;
        private System.Windows.Forms.Button btnChoisirArticle;
        private System.Windows.Forms.Label lblUnite;
        private System.Windows.Forms.Label lblUniteValeur;
        private System.Windows.Forms.Label lblDisponible;
        private System.Windows.Forms.Label lblDisponibleValeur;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.Label lblPrixValeur;
        private System.Windows.Forms.Panel pnlSaisieCard;
        private System.Windows.Forms.TableLayoutPanel tlpSaisie;
        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.NumericUpDown nudQuantite;
        private System.Windows.Forms.Label lblDateConsommation;
        private System.Windows.Forms.Label lblDateConsommationValeur;
        private System.Windows.Forms.Label lblCommentaire;
        private System.Windows.Forms.TextBox txtCommentaire;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.FlowLayoutPanel flpFooter;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnAnnuler;
    }
}