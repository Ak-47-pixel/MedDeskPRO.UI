using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class RendezVousEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitre;
        private Label lblPatient;
        private TextBox txtPatient;
        private Button btnChoisirPatient;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblHeure;
        private DateTimePicker dtpHeure;
        private Label lblTypedeSoins;
        private TextBox txtTypedeSoins;
        private Label lblStatut;
        private ComboBox cmbStatut;
        private Button btnOk;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblPatient = new System.Windows.Forms.Label();
            this.txtPatient = new System.Windows.Forms.TextBox();
            this.btnChoisirPatient = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblHeure = new System.Windows.Forms.Label();
            this.dtpHeure = new System.Windows.Forms.DateTimePicker();
            this.lblTypedeSoins = new System.Windows.Forms.Label();
            this.txtTypedeSoins = new System.Windows.Forms.TextBox();
            this.lblStatut = new System.Windows.Forms.Label();
            this.cmbStatut = new System.Windows.Forms.ComboBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(12, 9);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(152, 20);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Détail rendez-vous";
            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(12, 43);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(40, 13);
            this.lblPatient.TabIndex = 1;
            this.lblPatient.Text = "Patient";
            // 
            // txtPatient
            // 
            this.txtPatient.Location = new System.Drawing.Point(90, 40);
            this.txtPatient.Name = "txtPatient";
            this.txtPatient.ReadOnly = true;
            this.txtPatient.Size = new System.Drawing.Size(220, 20);
            this.txtPatient.TabIndex = 2;
            // 
            // btnChoisirPatient
            // 
            this.btnChoisirPatient.Location = new System.Drawing.Point(316, 38);
            this.btnChoisirPatient.Name = "btnChoisirPatient";
            this.btnChoisirPatient.Size = new System.Drawing.Size(30, 23);
            this.btnChoisirPatient.TabIndex = 3;
            this.btnChoisirPatient.Text = "...";
            this.btnChoisirPatient.UseVisualStyleBackColor = true;
            this.btnChoisirPatient.Click += new System.EventHandler(this.BtnChoisirPatientClick);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 73);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(33, 13);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(90, 69);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(120, 20);
            this.dtpDate.TabIndex = 5;
            // 
            // lblHeure
            // 
            this.lblHeure.AutoSize = true;
            this.lblHeure.Location = new System.Drawing.Point(12, 99);
            this.lblHeure.Name = "lblHeure";
            this.lblHeure.Size = new System.Drawing.Size(36, 13);
            this.lblHeure.TabIndex = 6;
            this.lblHeure.Text = "Heure";
            // 
            // dtpHeure
            // 
            this.dtpHeure.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpHeure.Location = new System.Drawing.Point(90, 95);
            this.dtpHeure.Name = "dtpHeure";
            this.dtpHeure.ShowUpDown = true;
            this.dtpHeure.Size = new System.Drawing.Size(120, 20);
            this.dtpHeure.TabIndex = 7;
            // 
            // lblTypedeSoins
            // 
            this.lblTypedeSoins.AutoSize = true;
            this.lblTypedeSoins.Location = new System.Drawing.Point(12, 128);
            this.lblTypedeSoins.Name = "lblTypedeSoins";
            this.lblTypedeSoins.Size = new System.Drawing.Size(71, 13);
            this.lblTypedeSoins.TabIndex = 8;
            this.lblTypedeSoins.Text = "Type de soins";
            // 
            // txtTypedeSoins
            // 
            this.txtTypedeSoins.Location = new System.Drawing.Point(90, 125);
            this.txtTypedeSoins.Multiline = true;
            this.txtTypedeSoins.Name = "txtTypedeSoins";
            this.txtTypedeSoins.Size = new System.Drawing.Size(256, 60);
            this.txtTypedeSoins.TabIndex = 9;
            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Location = new System.Drawing.Point(12, 193);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(35, 13);
            this.lblStatut.TabIndex = 10;
            this.lblStatut.Text = "Statut";
            // 
            // cmbStatut
            // 
            this.cmbStatut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatut.FormattingEnabled = true;
            this.cmbStatut.Location = new System.Drawing.Point(90, 190);
            this.cmbStatut.Name = "cmbStatut";
            this.cmbStatut.Size = new System.Drawing.Size(160, 21);
            this.cmbStatut.TabIndex = 11;
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.Location = new System.Drawing.Point(190, 230);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 25);
            this.btnOk.TabIndex = 12;
            this.btnOk.Text = "Enregistrer";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnOkClick);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Location = new System.Drawing.Point(271, 230);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Annuler";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancelClick);
            // 
            // RendezVousEditForm
            // 
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(360, 270);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.cmbStatut);
            this.Controls.Add(this.lblStatut);
            this.Controls.Add(this.txtTypedeSoins);
            this.Controls.Add(this.lblTypedeSoins);
            this.Controls.Add(this.dtpHeure);
            this.Controls.Add(this.lblHeure);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.btnChoisirPatient);
            this.Controls.Add(this.txtPatient);
            this.Controls.Add(this.lblPatient);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RendezVousEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Rendez-vous";
            this.Load += new System.EventHandler(this.RendezVousEditFormLoad);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
