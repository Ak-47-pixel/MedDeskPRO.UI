namespace MedDeskPRO.UI
{
    partial class PaiementHistoryForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblActeId;
        private System.Windows.Forms.TextBox txtActeId;
        private System.Windows.Forms.Label lblPatientNom;
        private System.Windows.Forms.TextBox txtPatientNom;
        private System.Windows.Forms.Label lblTypeSoins;
        private System.Windows.Forms.TextBox txtTypeSoins;
        private System.Windows.Forms.Label lblCoutActe;
        private System.Windows.Forms.TextBox txtCoutActe;
        private System.Windows.Forms.Label lblTotalPaye;
        private System.Windows.Forms.TextBox txtTotalPaye;
        private System.Windows.Forms.Label lblReste;
        private System.Windows.Forms.TextBox txtReste;
        private System.Windows.Forms.DataGridView dgvPaiements;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnActualiser;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnFermer;

        private System.Windows.Forms.DataGridViewTextBoxColumn colPaiementId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatePaiement;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMontant;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModePaiement;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUtilisateurId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommentaire;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblActeId = new System.Windows.Forms.Label();
            this.txtActeId = new System.Windows.Forms.TextBox();
            this.lblPatientNom = new System.Windows.Forms.Label();
            this.txtPatientNom = new System.Windows.Forms.TextBox();
            this.lblTypeSoins = new System.Windows.Forms.Label();
            this.txtTypeSoins = new System.Windows.Forms.TextBox();
            this.lblCoutActe = new System.Windows.Forms.Label();
            this.txtCoutActe = new System.Windows.Forms.TextBox();
            this.lblTotalPaye = new System.Windows.Forms.Label();
            this.txtTotalPaye = new System.Windows.Forms.TextBox();
            this.lblReste = new System.Windows.Forms.Label();
            this.txtReste = new System.Windows.Forms.TextBox();
            this.dgvPaiements = new System.Windows.Forms.DataGridView();
            this.colPaiementId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDatePaiement = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMontant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModePaiement = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUtilisateurId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommentaire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaiements)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(12, 9);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(166, 21);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Historique paiements";
            // 
            // lblActeId
            // 
            this.lblActeId.AutoSize = true;
            this.lblActeId.Location = new System.Drawing.Point(13, 45);
            this.lblActeId.Name = "lblActeId";
            this.lblActeId.Size = new System.Drawing.Size(43, 13);
            this.lblActeId.TabIndex = 1;
            this.lblActeId.Text = "Acte ID";
            // 
            // txtActeId
            // 
            this.txtActeId.Location = new System.Drawing.Point(95, 42);
            this.txtActeId.Name = "txtActeId";
            this.txtActeId.ReadOnly = true;
            this.txtActeId.Size = new System.Drawing.Size(80, 20);
            this.txtActeId.TabIndex = 2;
            // 
            // lblPatientNom
            // 
            this.lblPatientNom.AutoSize = true;
            this.lblPatientNom.Location = new System.Drawing.Point(194, 45);
            this.lblPatientNom.Name = "lblPatientNom";
            this.lblPatientNom.Size = new System.Drawing.Size(68, 13);
            this.lblPatientNom.TabIndex = 3;
            this.lblPatientNom.Text = "Nom patient";
            // 
            // txtPatientNom
            // 
            this.txtPatientNom.Location = new System.Drawing.Point(268, 42);
            this.txtPatientNom.Name = "txtPatientNom";
            this.txtPatientNom.ReadOnly = true;
            this.txtPatientNom.Size = new System.Drawing.Size(250, 20);
            this.txtPatientNom.TabIndex = 4;
            // 
            // lblTypeSoins
            // 
            this.lblTypeSoins.AutoSize = true;
            this.lblTypeSoins.Location = new System.Drawing.Point(13, 75);
            this.lblTypeSoins.Name = "lblTypeSoins";
            this.lblTypeSoins.Size = new System.Drawing.Size(75, 13);
            this.lblTypeSoins.TabIndex = 5;
            this.lblTypeSoins.Text = "Type de soins";
            // 
            // txtTypeSoins
            // 
            this.txtTypeSoins.Location = new System.Drawing.Point(95, 72);
            this.txtTypeSoins.Name = "txtTypeSoins";
            this.txtTypeSoins.ReadOnly = true;
            this.txtTypeSoins.Size = new System.Drawing.Size(423, 20);
            this.txtTypeSoins.TabIndex = 6;
            // 
            // lblCoutActe
            // 
            this.lblCoutActe.AutoSize = true;
            this.lblCoutActe.Location = new System.Drawing.Point(13, 105);
            this.lblCoutActe.Name = "lblCoutActe";
            this.lblCoutActe.Size = new System.Drawing.Size(55, 13);
            this.lblCoutActe.TabIndex = 7;
            this.lblCoutActe.Text = "Coût acte";
            // 
            // txtCoutActe
            // 
            this.txtCoutActe.Location = new System.Drawing.Point(95, 102);
            this.txtCoutActe.Name = "txtCoutActe";
            this.txtCoutActe.ReadOnly = true;
            this.txtCoutActe.Size = new System.Drawing.Size(100, 20);
            this.txtCoutActe.TabIndex = 8;
            // 
            // lblTotalPaye
            // 
            this.lblTotalPaye.AutoSize = true;
            this.lblTotalPaye.Location = new System.Drawing.Point(214, 105);
            this.lblTotalPaye.Name = "lblTotalPaye";
            this.lblTotalPaye.Size = new System.Drawing.Size(60, 13);
            this.lblTotalPaye.TabIndex = 9;
            this.lblTotalPaye.Text = "Déjà payé";
            // 
            // txtTotalPaye
            // 
            this.txtTotalPaye.Location = new System.Drawing.Point(280, 102);
            this.txtTotalPaye.Name = "txtTotalPaye";
            this.txtTotalPaye.ReadOnly = true;
            this.txtTotalPaye.Size = new System.Drawing.Size(100, 20);
            this.txtTotalPaye.TabIndex = 10;
            // 
            // lblReste
            // 
            this.lblReste.AutoSize = true;
            this.lblReste.Location = new System.Drawing.Point(401, 105);
            this.lblReste.Name = "lblReste";
            this.lblReste.Size = new System.Drawing.Size(37, 13);
            this.lblReste.TabIndex = 11;
            this.lblReste.Text = "Reste";
            // 
            // txtReste
            // 
            this.txtReste.Location = new System.Drawing.Point(444, 102);
            this.txtReste.Name = "txtReste";
            this.txtReste.ReadOnly = true;
            this.txtReste.Size = new System.Drawing.Size(74, 20);
            this.txtReste.TabIndex = 12;
            // 
            // dgvPaiements
            // 
            this.dgvPaiements.AllowUserToAddRows = false;
            this.dgvPaiements.AllowUserToDeleteRows = false;
            this.dgvPaiements.AllowUserToResizeRows = false;
            this.dgvPaiements.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPaiements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPaiements.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPaiementId,
            this.colDatePaiement,
            this.colMontant,
            this.colModePaiement,
            this.colUtilisateurId,
            this.colCommentaire});
            this.dgvPaiements.Location = new System.Drawing.Point(16, 138);
            this.dgvPaiements.MultiSelect = false;
            this.dgvPaiements.Name = "dgvPaiements";
            this.dgvPaiements.ReadOnly = true;
            this.dgvPaiements.RowHeadersVisible = false;
            this.dgvPaiements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaiements.Size = new System.Drawing.Size(716, 255);
            this.dgvPaiements.TabIndex = 13;
            this.dgvPaiements.SelectionChanged += new System.EventHandler(this.DgvPaiementsSelectionChanged);
            // 
            // colPaiementId
            // 
            this.colPaiementId.DataPropertyName = "Id";
            this.colPaiementId.HeaderText = "Paiement";
            this.colPaiementId.Name = "colPaiementId";
            this.colPaiementId.ReadOnly = true;
            this.colPaiementId.Width = 80;
            // 
            // colDatePaiement
            // 
            this.colDatePaiement.DataPropertyName = "DatePaiement";
            this.colDatePaiement.HeaderText = "Date";
            this.colDatePaiement.Name = "colDatePaiement";
            this.colDatePaiement.ReadOnly = true;
            this.colDatePaiement.Width = 95;
            // 
            // colMontant
            // 
            this.colMontant.DataPropertyName = "Montant";
            this.colMontant.HeaderText = "Montant";
            this.colMontant.Name = "colMontant";
            this.colMontant.ReadOnly = true;
            this.colMontant.Width = 95;
            this.colMontant.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "N2" };
            // 
            // colModePaiement
            // 
            this.colModePaiement.DataPropertyName = "ModePaiementTexte";
            this.colModePaiement.HeaderText = "Mode";
            this.colModePaiement.Name = "colModePaiement";
            this.colModePaiement.ReadOnly = true;
            this.colModePaiement.Width = 110;
            // 
            // colUtilisateurId
            // 
            this.colUtilisateurId.DataPropertyName = "UtilisateurId";
            this.colUtilisateurId.HeaderText = "Utilisateur";
            this.colUtilisateurId.Name = "colUtilisateurId";
            this.colUtilisateurId.ReadOnly = true;
            this.colUtilisateurId.Width = 80;
            // 
            // colCommentaire
            // 
            this.colCommentaire.DataPropertyName = "Commentaire";
            this.colCommentaire.HeaderText = "Commentaire";
            this.colCommentaire.Name = "colCommentaire";
            this.colCommentaire.ReadOnly = true;
            this.colCommentaire.Width = 230;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(13, 406);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(58, 13);
            this.lblCount.TabIndex = 14;
            this.lblCount.Text = "0 paiement";
            // 
            // btnActualiser
            // 
            this.btnActualiser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualiser.Location = new System.Drawing.Point(495, 401);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(75, 23);
            this.btnActualiser.TabIndex = 15;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = true;
            this.btnActualiser.Click += new System.EventHandler(this.BtnActualiserClick);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSupprimer.Location = new System.Drawing.Point(576, 401);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(75, 23);
            this.btnSupprimer.TabIndex = 16;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.BtnSupprimerClick);
            // 
            // btnFermer
            // 
            this.btnFermer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFermer.Location = new System.Drawing.Point(657, 401);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(75, 23);
            this.btnFermer.TabIndex = 17;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new System.EventHandler(this.BtnFermerClick);
            // 
            // PaiementHistoryForm
            // 
            this.ClientSize = new System.Drawing.Size(744, 436);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnActualiser);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.dgvPaiements);
            this.Controls.Add(this.txtReste);
            this.Controls.Add(this.lblReste);
            this.Controls.Add(this.txtTotalPaye);
            this.Controls.Add(this.lblTotalPaye);
            this.Controls.Add(this.txtCoutActe);
            this.Controls.Add(this.lblCoutActe);
            this.Controls.Add(this.txtTypeSoins);
            this.Controls.Add(this.lblTypeSoins);
            this.Controls.Add(this.txtPatientNom);
            this.Controls.Add(this.lblPatientNom);
            this.Controls.Add(this.txtActeId);
            this.Controls.Add(this.lblActeId);
            this.Controls.Add(this.lblTitre);
            this.MinimumSize = new System.Drawing.Size(760, 475);
            this.Name = "PaiementHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Historique paiements";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaiements)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}