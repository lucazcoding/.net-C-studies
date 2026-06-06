namespace MobizCardapioCsv
{
    partial class Form1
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.btnBaixar = new System.Windows.Forms.Button();
            this.btn_TRANSFORMARMODELO = new System.Windows.Forms.Button();
            this.btnImportarModelo = new System.Windows.Forms.Button();
            this.btnTransformarModeloImportado = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(609, 343);
            this.dataGridView1.TabIndex = 1;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(12, 361);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.Size = new System.Drawing.Size(609, 338);
            this.dataGridView2.TabIndex = 2;
            // 
            // btnBaixar
            // 
            this.btnBaixar.Location = new System.Drawing.Point(737, 391);
            this.btnBaixar.Name = "btnBaixar";
            this.btnBaixar.Size = new System.Drawing.Size(92, 60);
            this.btnBaixar.TabIndex = 4;
            this.btnBaixar.Text = "Baixar";
            this.btnBaixar.UseVisualStyleBackColor = true;
            this.btnBaixar.Click += new System.EventHandler(this.btnBaixar_Click);
            // 
            // btn_TRANSFORMARMODELO
            // 
            this.btn_TRANSFORMARMODELO.Location = new System.Drawing.Point(688, 258);
            this.btn_TRANSFORMARMODELO.Name = "btn_TRANSFORMARMODELO";
            this.btn_TRANSFORMARMODELO.Size = new System.Drawing.Size(184, 115);
            this.btn_TRANSFORMARMODELO.TabIndex = 5;
            this.btn_TRANSFORMARMODELO.Text = "Transformar(MODELO MOBIZ)";
            this.btn_TRANSFORMARMODELO.UseVisualStyleBackColor = true;
            this.btn_TRANSFORMARMODELO.Click += new System.EventHandler(this.btn_TRANSFORMARMODELO_Click);
            // 
            // btnImportarModelo
            // 
            this.btnImportarModelo.Location = new System.Drawing.Point(688, 31);
            this.btnImportarModelo.Name = "btnImportarModelo";
            this.btnImportarModelo.Size = new System.Drawing.Size(184, 99);
            this.btnImportarModelo.TabIndex = 0;
            this.btnImportarModelo.Text = "IMPORTAR MODELO";
            this.btnImportarModelo.UseVisualStyleBackColor = true;
            this.btnImportarModelo.Click += new System.EventHandler(this.btnImportarModelo_Click);
            // 
            // btnTransformarModeloImportado
            // 
            this.btnTransformarModeloImportado.Location = new System.Drawing.Point(688, 136);
            this.btnTransformarModeloImportado.Name = "btnTransformarModeloImportado";
            this.btnTransformarModeloImportado.Size = new System.Drawing.Size(184, 53);
            this.btnTransformarModeloImportado.TabIndex = 6;
            this.btnTransformarModeloImportado.Text = "Transformar ";
            this.btnTransformarModeloImportado.UseVisualStyleBackColor = true;
            this.btnTransformarModeloImportado.Click += new System.EventHandler(this.btnTransformarArquivopraModeloImportado_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(955, 722);
            this.Controls.Add(this.btnTransformarModeloImportado);
            this.Controls.Add(this.btn_TRANSFORMARMODELO);
            this.Controls.Add(this.btnBaixar);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnImportarModelo);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button btnBaixar;
        private System.Windows.Forms.Button btn_TRANSFORMARMODELO;
        private System.Windows.Forms.Button btnImportarModelo;
        private System.Windows.Forms.Button btnTransformarModeloImportado;
    }
}

