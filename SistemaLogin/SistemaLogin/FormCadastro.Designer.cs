namespace SistemaLogin
{
    partial class FormCadastro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtCadastroUser = new System.Windows.Forms.TextBox();
            this.txtCadastroSenha = new System.Windows.Forms.TextBox();
            this.lblUserCadastro = new System.Windows.Forms.Label();
            this.lblSenhaCadastro = new System.Windows.Forms.Label();
            this.btnCadastrando = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnX = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtCadastroUser
            // 
            this.txtCadastroUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCadastroUser.Location = new System.Drawing.Point(111, 83);
            this.txtCadastroUser.Margin = new System.Windows.Forms.Padding(2);
            this.txtCadastroUser.Name = "txtCadastroUser";
            this.txtCadastroUser.Size = new System.Drawing.Size(378, 49);
            this.txtCadastroUser.TabIndex = 0;
            // 
            // txtCadastroSenha
            // 
            this.txtCadastroSenha.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCadastroSenha.Location = new System.Drawing.Point(111, 152);
            this.txtCadastroSenha.Margin = new System.Windows.Forms.Padding(2);
            this.txtCadastroSenha.Name = "txtCadastroSenha";
            this.txtCadastroSenha.Size = new System.Drawing.Size(378, 49);
            this.txtCadastroSenha.TabIndex = 1;
            // 
            // lblUserCadastro
            // 
            this.lblUserCadastro.AutoSize = true;
            this.lblUserCadastro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserCadastro.Location = new System.Drawing.Point(7, 101);
            this.lblUserCadastro.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserCadastro.Name = "lblUserCadastro";
            this.lblUserCadastro.Size = new System.Drawing.Size(85, 25);
            this.lblUserCadastro.TabIndex = 2;
            this.lblUserCadastro.Text = "Usuário:";
            // 
            // lblSenhaCadastro
            // 
            this.lblSenhaCadastro.AutoSize = true;
            this.lblSenhaCadastro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSenhaCadastro.Location = new System.Drawing.Point(7, 170);
            this.lblSenhaCadastro.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSenhaCadastro.Name = "lblSenhaCadastro";
            this.lblSenhaCadastro.Size = new System.Drawing.Size(76, 25);
            this.lblSenhaCadastro.TabIndex = 3;
            this.lblSenhaCadastro.Text = "Senha:";
            // 
            // btnCadastrando
            // 
            this.btnCadastrando.BackColor = System.Drawing.Color.Navy;
            this.btnCadastrando.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCadastrando.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastrando.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnCadastrando.Location = new System.Drawing.Point(165, 239);
            this.btnCadastrando.Margin = new System.Windows.Forms.Padding(2);
            this.btnCadastrando.Name = "btnCadastrando";
            this.btnCadastrando.Size = new System.Drawing.Size(245, 43);
            this.btnCadastrando.TabIndex = 4;
            this.btnCadastrando.Text = "CADASTRAR";
            this.btnCadastrando.UseVisualStyleBackColor = false;
            this.btnCadastrando.Click += new System.EventHandler(this.btnCadastrando_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Location = new System.Drawing.Point(226, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 28);
            this.label1.TabIndex = 5;
            this.label1.Text = "CADASTRO";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnX
            // 
            this.btnX.BackColor = System.Drawing.Color.Firebrick;
            this.btnX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnX.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnX.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnX.Location = new System.Drawing.Point(533, 1);
            this.btnX.Name = "btnX";
            this.btnX.Size = new System.Drawing.Size(33, 30);
            this.btnX.TabIndex = 6;
            this.btnX.Text = "X";
            this.btnX.UseVisualStyleBackColor = false;
            this.btnX.Click += new System.EventHandler(this.btnX_Click);
            // 
            // FormCadastro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BlueViolet;
            this.ClientSize = new System.Drawing.Size(569, 309);
            this.ControlBox = false;
            this.Controls.Add(this.btnX);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCadastrando);
            this.Controls.Add(this.lblSenhaCadastro);
            this.Controls.Add(this.lblUserCadastro);
            this.Controls.Add(this.txtCadastroSenha);
            this.Controls.Add(this.txtCadastroUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCadastro";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCadastroUser;
        private System.Windows.Forms.TextBox txtCadastroSenha;
        private System.Windows.Forms.Label lblUserCadastro;
        private System.Windows.Forms.Label lblSenhaCadastro;
        private System.Windows.Forms.Button btnCadastrando;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnX;
    }
}