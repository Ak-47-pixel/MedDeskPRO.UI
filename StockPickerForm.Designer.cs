namespace MedDeskPRO.UI
{
    partial class StockPickerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvStocks;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.CheckBox chkActifsSeulement;
        private System.Windows.Forms.CheckBox chkDisponibleSeulement;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Label lblInfo;

        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNomArticle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockMinimum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrixUnitaire;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSousSeuil;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvStocks = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNomArticle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockMinimum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrixUnitaire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSousSeuil = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.chkActifsSeulement = new System.Windows.Forms.CheckBox();
            this.chkDisponibleSeulement = new System.Windows.Forms.CheckBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStocks)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStocks
            // 
            this.dgvStocks.AllowUserToAddRows = false;
            this.dgvStocks.AllowUserToDeleteRows = false;
            this.dgvStocks.AllowUserToResizeRows = false;
            this.dgvStocks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStocks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStocks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNomArticle,
            this.colUnite,
            this.colQuantite,
            this.colStockMinimum,
            this.colPrixUnitaire,
            this.colSousSeuil});
            this.dgvStocks.Location = new System.Drawing.Point(12, 68);
            this.dgvStocks.MultiSelect = false;
            this.dgvStocks.Name = "dgvStocks";
            this.dgvStocks.ReadOnly = true;
            this.dgvStocks.RowHeadersVisible = false;
            this.dgvStocks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStocks.Size = new System.Drawing.Size(860, 330);
            this.dgvStocks.TabIndex = 4;
            this.dgvStocks.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvStocks_CellDoubleClick);
            // 
            // colId
            // 
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Id";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Width = 55;
            // 
            // colNomArticle
            // 
            this.colNomArticle.DataPropertyName = "NomArticle";
            this.colNomArticle.HeaderText = "Article";
            this.colNomArticle.Name = "colNomArticle";
            this.colNomArticle.ReadOnly = true;
            this.colNomArticle.Width = 240;
            // 
            // colUnite
            // 
            this.colUnite.DataPropertyName = "Unite";
            this.colUnite.HeaderText = "Unité";
            this.colUnite.Name = "colUnite";
            this.colUnite.ReadOnly = true;
            this.colUnite.Width = 90;
            // 
            // colQuantite
            // 
            this.colQuantite.DataPropertyName = "Quantite";
            this.colQuantite.HeaderText = "Quantité";
            this.colQuantite.Name = "colQuantite";
            this.colQuantite.ReadOnly = true;
            this.colQuantite.Width = 110;
            // 
            // colStockMinimum
            // 
            this.colStockMinimum.DataPropertyName = "StockMinimum";
            this.colStockMinimum.HeaderText = "Stock min";
            this.colStockMinimum.Name = "colStockMinimum";
            this.colStockMinimum.ReadOnly = true;
            this.colStockMinimum.Width = 110;
            // 
            // colPrixUnitaire
            // 
            this.colPrixUnitaire.DataPropertyName = "PrixUnitaire";
            this.colPrixUnitaire.HeaderText = "Prix unitaire";
            this.colPrixUnitaire.Name = "colPrixUnitaire";
            this.colPrixUnitaire.ReadOnly = true;
            this.colPrixUnitaire.Width = 110;
            // 
            // colSousSeuil
            // 
            this.colSousSeuil.DataPropertyName = "EstSousSeuil";
            this.colSousSeuil.HeaderText = "Sous seuil";
            this.colSousSeuil.Name = "colSousSeuil";
            this.colSousSeuil.ReadOnly = true;
            this.colSousSeuil.Width = 80;
            // 
            // txtRecherche
            // 
            this.txtRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecherche.Location = new System.Drawing.Point(93, 12);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(779, 23);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new System.EventHandler(this.TxtRecherche_TextChanged);
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Location = new System.Drawing.Point(12, 15);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(75, 15);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Nom / Réf. :";
            // 
            // chkActifsSeulement
            // 
            this.chkActifsSeulement.AutoSize = true;
            this.chkActifsSeulement.Location = new System.Drawing.Point(15, 43);
            this.chkActifsSeulement.Name = "chkActifsSeulement";
            this.chkActifsSeulement.Size = new System.Drawing.Size(109, 19);
            this.chkActifsSeulement.TabIndex = 2;
            this.chkActifsSeulement.Text = "Actifs seulement";
            this.chkActifsSeulement.UseVisualStyleBackColor = true;
            this.chkActifsSeulement.CheckedChanged += new System.EventHandler(this.ChkActifsSeulement_CheckedChanged);
            // 
            // chkDisponibleSeulement
            // 
            this.chkDisponibleSeulement.AutoSize = true;
            this.chkDisponibleSeulement.Location = new System.Drawing.Point(145, 43);
            this.chkDisponibleSeulement.Name = "chkDisponibleSeulement";
            this.chkDisponibleSeulement.Size = new System.Drawing.Size(138, 19);
            this.chkDisponibleSeulement.TabIndex = 3;
            this.chkDisponibleSeulement.Text = "Disponibles seulement";
            this.chkDisponibleSeulement.UseVisualStyleBackColor = true;
            this.chkDisponibleSeulement.CheckedChanged += new System.EventHandler(this.ChkDisponibleSeulement_CheckedChanged);
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.Location = new System.Drawing.Point(685, 411);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 28);
            this.btnOk.TabIndex = 5;
            this.btnOk.Text = "Sélectionner";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnnuler.Location = new System.Drawing.Point(782, 411);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(90, 28);
            this.btnAnnuler.TabIndex = 6;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.BtnAnnuler_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(12, 418);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(109, 15);
            this.lblInfo.TabIndex = 7;
            this.lblInfo.Text = "Chargement en cours...";
            // 
            // StockPickerForm
            // 
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(884, 451);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.chkDisponibleSeulement);
            this.Controls.Add(this.chkActifsSeulement);
            this.Controls.Add(this.lblRecherche);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.dgvStocks);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StockPickerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sélectionner un article à consommer";
            this.Load += new System.EventHandler(this.StockPickerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStocks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}