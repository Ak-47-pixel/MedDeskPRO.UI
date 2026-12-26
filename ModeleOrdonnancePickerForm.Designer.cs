using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class ModeleOrdonnancePickerForm
    {
        private IContainer components = null;

        private TextBox txtRecherche;
        private Button btnRechercher;
        private DataGridView dgvModeles;
        private TextBox txtEntete;
        private TextBox txtPied;
        private Button btnOk;
        private Button btnAnnuler;
        private Label lblRecherche;
        private Label lblEntete;
        private Label lblPied;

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
            this.components = new Container();
            this.txtRecherche = new TextBox();
            this.btnRechercher = new Button();
            this.dgvModeles = new DataGridView();
            this.txtEntete = new TextBox();
            this.txtPied = new TextBox();
            this.btnOk = new Button();
            this.btnAnnuler = new Button();
            this.lblRecherche = new Label();
            this.lblEntete = new Label();
            this.lblPied = new Label();
            ((ISupportInitialize)(this.dgvModeles)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Location = new Point(12, 15);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new Size(60, 13);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Recherche";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtRecherche.Location = new Point(78, 12);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new Size(420, 20);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new System.EventHandler(this.TxtRechercheTextChanged);
            // 
            // btnRechercher
            // 
            this.btnRechercher.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnRechercher.Location = new Point(510, 10);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new Size(100, 23);
            this.btnRechercher.TabIndex = 2;
            this.btnRechercher.Text = "Actualiser";
            this.btnRechercher.UseVisualStyleBackColor = true;
            this.btnRechercher.Click += new System.EventHandler(this.BtnRechercherClick);
            // 
            // dgvModeles
            // 
            this.dgvModeles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvModeles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvModeles.Location = new Point(12, 42);
            this.dgvModeles.MultiSelect = false;
            this.dgvModeles.Name = "dgvModeles";
            this.dgvModeles.ReadOnly = true;
            this.dgvModeles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvModeles.Size = new Size(598, 220);
            this.dgvModeles.TabIndex = 3;
            this.dgvModeles.SelectionChanged += new System.EventHandler(this.DgvModelesSelectionChanged);
            this.dgvModeles.CellDoubleClick += new DataGridViewCellEventHandler(this.DgvModelesCellDoubleClick);
            // 
            // lblEntete
            // 
            this.lblEntete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblEntete.AutoSize = true;
            this.lblEntete.Location = new Point(12, 272);
            this.lblEntete.Name = "lblEntete";
            this.lblEntete.Size = new Size(67, 13);
            this.lblEntete.TabIndex = 4;
            this.lblEntete.Text = "Texte entête";
            // 
            // txtEntete
            // 
            this.txtEntete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.txtEntete.Location = new Point(12, 288);
            this.txtEntete.Multiline = true;
            this.txtEntete.Name = "txtEntete";
            this.txtEntete.ReadOnly = true;
            this.txtEntete.ScrollBars = ScrollBars.Vertical;
            this.txtEntete.Size = new Size(598, 90);
            this.txtEntete.TabIndex = 5;
            this.txtEntete.TabStop = false;
            // 
            // lblPied
            // 
            this.lblPied.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblPied.AutoSize = true;
            this.lblPied.Location = new Point(12, 388);
            this.lblPied.Name = "lblPied";
            this.lblPied.Size = new Size(59, 13);
            this.lblPied.TabIndex = 6;
            this.lblPied.Text = "Texte pied";
            // 
            // txtPied
            // 
            this.txtPied.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.txtPied.Location = new Point(12, 404);
            this.txtPied.Multiline = true;
            this.txtPied.Name = "txtPied";
            this.txtPied.ReadOnly = true;
            this.txtPied.ScrollBars = ScrollBars.Vertical;
            this.txtPied.Size = new Size(598, 90);
            this.txtPied.TabIndex = 7;
            this.txtPied.TabStop = false;
            // 
            // btnOk
            // 
            this.btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnOk.Location = new Point(454, 506);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new Size(75, 25);
            this.btnOk.TabIndex = 8;
            this.btnOk.Text = "Sélectionner";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnOkClick);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnAnnuler.DialogResult = DialogResult.Cancel;
            this.btnAnnuler.Location = new Point(535, 506);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new Size(75, 25);
            this.btnAnnuler.TabIndex = 9;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.BtnAnnulerClick);
            // 
            // ModeleOrdonnancePickerForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new Size(622, 543);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtPied);
            this.Controls.Add(this.lblPied);
            this.Controls.Add(this.txtEntete);
            this.Controls.Add(this.lblEntete);
            this.Controls.Add(this.dgvModeles);
            this.Controls.Add(this.btnRechercher);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.lblRecherche);
            this.MinimumSize = new Size(638, 582);
            this.Name = "ModeleOrdonnancePickerForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Sélectionner un modèle d'ordonnance";
            ((ISupportInitialize)(this.dgvModeles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}