using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using MedDeskPRO.UI.Theming;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBrand;

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox TxtUsername;
        private System.Windows.Forms.TextBox TxtPassword;
        private System.Windows.Forms.Button BtnLogin;
        private System.Windows.Forms.Button BtnAnnuler;

        private System.Windows.Forms.Panel pnlError;
        private System.Windows.Forms.Label lblError;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.TxtUsername = new System.Windows.Forms.TextBox();
            this.TxtPassword = new System.Windows.Forms.TextBox();
            this.BtnLogin = new System.Windows.Forms.Button();
            this.BtnAnnuler = new System.Windows.Forms.Button();
            this.pnlError = new System.Windows.Forms.Panel();
            this.lblError = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlError.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(500, 64);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.TabStop = false;
            //
            // lblBrand
            //
            this.lblBrand.AutoSize = false;
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBrand.Location = new System.Drawing.Point(0, 0);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(500, 64);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "MedDesk PRO";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblUsername
            //
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(40, 99);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(106, 16);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Nom d\'utilisateur";
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(40, 141);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(89, 16);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Mot de passe";
            //
            // TxtUsername
            //
            this.TxtUsername.Location = new System.Drawing.Point(200, 96);
            this.TxtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.TxtUsername.Name = "TxtUsername";
            this.TxtUsername.Size = new System.Drawing.Size(260, 22);
            this.TxtUsername.TabIndex = 2;
            //
            // TxtPassword
            //
            this.TxtPassword.Location = new System.Drawing.Point(200, 138);
            this.TxtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.Size = new System.Drawing.Size(260, 22);
            this.TxtPassword.TabIndex = 4;
            this.TxtPassword.UseSystemPasswordChar = true;
            //
            // BtnLogin
            //
            this.BtnLogin.Location = new System.Drawing.Point(200, 188);
            this.BtnLogin.Margin = new System.Windows.Forms.Padding(4);
            this.BtnLogin.Name = "BtnLogin";
            this.BtnLogin.Size = new System.Drawing.Size(125, 33);
            this.BtnLogin.TabIndex = 5;
            this.BtnLogin.Text = "Connexion";
            this.BtnLogin.Click += new System.EventHandler(this.BtnLoginClick);
            //
            // BtnAnnuler
            //
            this.BtnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnAnnuler.Location = new System.Drawing.Point(335, 188);
            this.BtnAnnuler.Margin = new System.Windows.Forms.Padding(4);
            this.BtnAnnuler.Name = "BtnAnnuler";
            this.BtnAnnuler.Size = new System.Drawing.Size(125, 33);
            this.BtnAnnuler.TabIndex = 6;
            this.BtnAnnuler.Text = "Quitter";
            this.BtnAnnuler.Click += new System.EventHandler(this.BtnAnnulerClick);
            //
            // pnlError
            //
            this.pnlError.Controls.Add(this.lblError);
            this.pnlError.Location = new System.Drawing.Point(40, 237);
            this.pnlError.Margin = new System.Windows.Forms.Padding(0);
            this.pnlError.Name = "pnlError";
            this.pnlError.Size = new System.Drawing.Size(420, 40);
            this.pnlError.TabIndex = 7;
            this.pnlError.TabStop = false;
            this.pnlError.Visible = false;
            //
            // lblError
            //
            this.lblError.AutoSize = false;
            this.lblError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblError.Location = new System.Drawing.Point(0, 0);
            this.lblError.Margin = new System.Windows.Forms.Padding(0);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(420, 40);
            this.lblError.TabIndex = 0;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // LoginForm
            //
            // AutoScaleMode absent : ThemedForm fixe déjà AutoScaleMode.Dpi.
            this.AcceptButton = this.BtnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.CancelButton = this.BtnAnnuler;
            this.ClientSize = new System.Drawing.Size(500, 301);
            this.Controls.Add(this.pnlError);
            this.Controls.Add(this.BtnAnnuler);
            this.Controls.Add(this.BtnLogin);
            this.Controls.Add(this.TxtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.TxtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Connexion - MedDesk PRO";
            this.Load += new System.EventHandler(this.LoginFormLoad);
            this.pnlHeader.ResumeLayout(false);
            this.pnlError.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}