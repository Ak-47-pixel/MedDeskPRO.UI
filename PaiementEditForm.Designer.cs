namespace MedDeskPRO.UI
{
    partial class PaiementEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblActeId;
        private System.Windows.Forms.TextBox txtActeId;
        private System.Windows.Forms.Label lblPatientId;
        private System.Windows.Forms.TextBox txtPatientId;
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
        private System.Windows.Forms.Label lblMontant;
        private System.Windows.Forms.NumericUpDown nudMontant;
        private System.Windows.Forms.Label lblModePaiement;
        private System.Windows.Forms.ComboBox cmbModePaiement;
        private System.Windows.Forms.Label lblDatePaiement;
        private System.Windows.Forms.DateTimePicker dtpDatePaiement;
        private System.Windows.Forms.Label lblCommentaire;
        private System.Windows.Forms.TextBox txtCommentaire;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblActeId = new System.Windows.Forms.Label();
            this.txtActeId = new System.Windows.Forms.TextBox();
            this.lblPatientId = new System.Windows.Forms.Label();
            this.txtPatientId = new System.Windows.Forms.TextBox();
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
            this.lblMontant = new System.Windows.Forms.Label();
            this.nudMontant = new System.Windows.Forms.NumericUpDown();
            this.lblModePaiement = new System.Windows.Forms.Label();
            this.cmbModePaiement = new System.Windows.Forms.ComboBox();
            this.lblDatePaiement = new System.Windows.Forms.Label();
            this.dtpDatePaiement = new System.Windows.Forms.DateTimePicker();
            this.lblCommentaire = new System.Windows.Forms.Label();
            this.txtCommentaire = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudMontant)).BeginInit();
            this.SuspendLayout();
            // 
            // lblActeId
            // 
            this.lblActeId.AutoSize = true;
            this.lblActeId.Location = new System.Drawing.Point(12, 15);
            this.lblActeId.Name = "lblActeId";
            this.lblActeId.Size = new System.Drawing.Size(43, 13);
            this.lblActeId.TabIndex = 0;
            this.lblActeId.Text = "Acte ID";
            // 
            // txtActeId
            // 
            this.txtActeId.Location = new System.Drawing.Point(120, 12);
            this.txtActeId.Name = "txtActeId";
            this.txtActeId.ReadOnly = true;
            this.txtActeId.Size = new System.Drawing.Size(100, 20);
            this.txtActeId.TabIndex = 1;
            // 
            // lblPatientId
            // 
            this.lblPatientId.AutoSize = true;
            this.lblPatientId.Location = new System.Drawing.Point(12, 45);
            this.lblPatientId.Name = "lblPatientId";
            this.lblPatientId.Size = new System.Drawing.Size(52, 13);
            this.lblPatientId.TabIndex = 2;
            this.lblPatientId.Text = "Patient ID";
            // 
            // txtPatientId
            // 
            this.txtPatientId.Location = new System.Drawing.Point(120, 42);
            this.txtPatientId.Name = "txtPatientId";
            this.txtPatientId.ReadOnly = true;
            this.txtPatientId.Size = new System.Drawing.Size(100, 20);
            this.txtPatientId.TabIndex = 3;
            // 
            // lblPatientNom
            // 
            this.lblPatientNom.AutoSize = true;
            this.lblPatientNom.Location = new System.Drawing.Point(12, 75);
            this.lblPatientNom.Name = "lblPatientNom";
            this.lblPatientNom.Size = new System.Drawing.Size(68, 13);
            this.lblPatientNom.TabIndex = 4;
            this.lblPatientNom.Text = "Nom patient";
            // 
            // txtPatientNom
            // 
            this.txtPatientNom.Location = new System.Drawing.Point(120, 72);
            this.txtPatientNom.Name = "txtPatientNom";
            this.txtPatientNom.ReadOnly = true;
            this.txtPatientNom.Size = new System.Drawing.Size(260, 20);
            this.txtPatientNom.TabIndex = 5;
            // 
            // lblTypeSoins
            // 
            this.lblTypeSoins.AutoSize = true;
            this.lblTypeSoins.Location = new System.Drawing.Point(12, 105);
            this.lblTypeSoins.Name = "lblTypeSoins";
            this.lblTypeSoins.Size = new System.Drawing.Size(71, 13);
            this.lblTypeSoins.TabIndex = 6;
            this.lblTypeSoins.Text = "Type de soin";
            // 
            // txtTypeSoins
            // 
            this.txtTypeSoins.Location = new System.Drawing.Point(120, 102);
            this.txtTypeSoins.Name = "txtTypeSoins";
            this.txtTypeSoins.ReadOnly = true;
            this.txtTypeSoins.Size = new System.Drawing.Size(260, 20);
            this.txtTypeSoins.TabIndex = 7;
            // 
            // lblCoutActe
            // 
            this.lblCoutActe.AutoSize = true;
            this.lblCoutActe.Location = new System.Drawing.Point(12, 135);
            this.lblCoutActe.Name = "lblCoutActe";
            this.lblCoutActe.Size = new System.Drawing.Size(61, 13);
            this.lblCoutActe.TabIndex = 8;
            this.lblCoutActe.Text = "Coût acte";
            // 
            // txtCoutActe
            // 
            this.txtCoutActe.Location = new System.Drawing.Point(120, 132);
            this.txtCoutActe.Name = "txtCoutActe";
            this.txtCoutActe.ReadOnly = true;
            this.txtCoutActe.Size = new System.Drawing.Size(120, 20);
            this.txtCoutActe.TabIndex = 9;
            // 
            // lblTotalPaye
            // 
            this.lblTotalPaye.AutoSize = true;
            this.lblTotalPaye.Location = new System.Drawing.Point(12, 165);
            this.lblTotalPaye.Name = "lblTotalPaye";
            this.lblTotalPaye.Size = new System.Drawing.Size(60, 13);
            this.lblTotalPaye.TabIndex = 10;
            this.lblTotalPaye.Text = "Déjà payé";
            // 
            // txtTotalPaye
            // 
            this.txtTotalPaye.Location = new System.Drawing.Point(120, 162);
            this.txtTotalPaye.Name = "txtTotalPaye";
            this.txtTotalPaye.ReadOnly = true;
            this.txtTotalPaye.Size = new System.Drawing.Size(120, 20);
            this.txtTotalPaye.TabIndex = 11;
            // 
            // lblReste
            // 
            this.lblReste.AutoSize = true;
            this.lblReste.Location = new System.Drawing.Point(12, 195);
            this.lblReste.Name = "lblReste";
            this.lblReste.Size = new System.Drawing.Size(37, 13);
            this.lblReste.TabIndex = 12;
            this.lblReste.Text = "Reste";
            // 
            // txtReste
            // 
            this.txtReste.Location = new System.Drawing.Point(120, 192);
            this.txtReste.Name = "txtReste";
            this.txtReste.ReadOnly = true;
            this.txtReste.Size = new System.Drawing.Size(120, 20);
            this.txtReste.TabIndex = 13;
            // 
            // lblMontant
            // 
            this.lblMontant.AutoSize = true;
            this.lblMontant.Location = new System.Drawing.Point(12, 225);
            this.lblMontant.Name = "lblMontant";
            this.lblMontant.Size = new System.Drawing.Size(49, 13);
            this.lblMontant.TabIndex = 14;
            this.lblMontant.Text = "Montant";
            // 
            // nudMontant
            // 
            this.nudMontant.DecimalPlaces = 2;
            this.nudMontant.Location = new System.Drawing.Point(120, 222);
            this.nudMontant.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudMontant.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudMontant.Name = "nudMontant";
            this.nudMontant.Size = new System.Drawing.Size(120, 20);
            this.nudMontant.TabIndex = 15;
            this.nudMontant.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblModePaiement
            // 
            this.lblModePaiement.AutoSize = true;
            this.lblModePaiement.Location = new System.Drawing.Point(12, 255);
            this.lblModePaiement.Name = "lblModePaiement";
            this.lblModePaiement.Size = new System.Drawing.Size(90, 13);
            this.lblModePaiement.TabIndex = 16;
            this.lblModePaiement.Text = "Mode paiement";
            // 
            // cmbModePaiement
            // 
            this.cmbModePaiement.FormattingEnabled = true;
            this.cmbModePaiement.Location = new System.Drawing.Point(120, 252);
            this.cmbModePaiement.Name = "cmbModePaiement";
            this.cmbModePaiement.Size = new System.Drawing.Size(180, 21);
            this.cmbModePaiement.TabIndex = 17;
            // 
            // lblDatePaiement
            // 
            this.lblDatePaiement.AutoSize = true;
            this.lblDatePaiement.Location = new System.Drawing.Point(12, 285);
            this.lblDatePaiement.Name = "lblDatePaiement";
            this.lblDatePaiement.Size = new System.Drawing.Size(79, 13);
            this.lblDatePaiement.TabIndex = 18;
            this.lblDatePaiement.Text = "Date paiement";
            // 
            // dtpDatePaiement
            // 
            this.dtpDatePaiement.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDatePaiement.Location = new System.Drawing.Point(120, 282);
            this.dtpDatePaiement.Name = "dtpDatePaiement";
            this.dtpDatePaiement.Size = new System.Drawing.Size(120, 20);
            this.dtpDatePaiement.TabIndex = 19;
            // 
            // lblCommentaire
            // 
            this.lblCommentaire.AutoSize = true;
            this.lblCommentaire.Location = new System.Drawing.Point(12, 315);
            this.lblCommentaire.Name = "lblCommentaire";
            this.lblCommentaire.Size = new System.Drawing.Size(70, 13);
            this.lblCommentaire.TabIndex = 20;
            this.lblCommentaire.Text = "Commentaire";
            // 
            // txtCommentaire
            // 
            this.txtCommentaire.Location = new System.Drawing.Point(120, 312);
            this.txtCommentaire.Multiline = true;
            this.txtCommentaire.Name = "txtCommentaire";
            this.txtCommentaire.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCommentaire.Size = new System.Drawing.Size(260, 80);
            this.txtCommentaire.TabIndex = 21;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(224, 407);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 22;
            this.btnSave.Text = "Enregistrer";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSaveClick);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(305, 407);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 23;
            this.btnCancel.Text = "Annuler";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancelClick);
            // 
            // PaiementEditForm
            // 
            this.ClientSize = new System.Drawing.Size(394, 445);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtCommentaire);
            this.Controls.Add(this.lblCommentaire);
            this.Controls.Add(this.dtpDatePaiement);
            this.Controls.Add(this.lblDatePaiement);
            this.Controls.Add(this.cmbModePaiement);
            this.Controls.Add(this.lblModePaiement);
            this.Controls.Add(this.nudMontant);
            this.Controls.Add(this.lblMontant);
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
            this.Controls.Add(this.txtPatientId);
            this.Controls.Add(this.lblPatientId);
            this.Controls.Add(this.txtActeId);
            this.Controls.Add(this.lblActeId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaiementEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nouveau paiement";
            ((System.ComponentModel.ISupportInitialize)(this.nudMontant)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}