namespace Trabalho_4_Bim
{
    partial class FLocacao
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
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnRemover = new System.Windows.Forms.Button();
            this.btnAlterar = new System.Windows.Forms.Button();
            this.txtValorDia = new System.Windows.Forms.TextBox();
            this.lblValorDia = new System.Windows.Forms.Label();
            this.txtMarcaVeiculo = new System.Windows.Forms.TextBox();
            this.lblMarcaVeiculo = new System.Windows.Forms.Label();
            this.txtMVeiculo = new System.Windows.Forms.TextBox();
            this.lblMVeiculo = new System.Windows.Forms.Label();
            this.dgvLocacao = new System.Windows.Forms.DataGridView();
            this.btnIncluir = new System.Windows.Forms.Button();
            this.txtCCliente = new System.Windows.Forms.TextBox();
            this.lblCCliente = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocacao)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConsultar
            // 
            this.btnConsultar.BackColor = System.Drawing.Color.SkyBlue;
            this.btnConsultar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultar.Location = new System.Drawing.Point(426, 3);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(123, 29);
            this.btnConsultar.TabIndex = 25;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // btnRemover
            // 
            this.btnRemover.BackColor = System.Drawing.Color.SkyBlue;
            this.btnRemover.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemover.Location = new System.Drawing.Point(282, 326);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(123, 34);
            this.btnRemover.TabIndex = 24;
            this.btnRemover.Text = "Remover";
            this.btnRemover.UseVisualStyleBackColor = false;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // btnAlterar
            // 
            this.btnAlterar.BackColor = System.Drawing.Color.SkyBlue;
            this.btnAlterar.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlterar.Location = new System.Drawing.Point(141, 326);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(123, 34);
            this.btnAlterar.TabIndex = 23;
            this.btnAlterar.Text = "Alterar";
            this.btnAlterar.UseVisualStyleBackColor = false;
            this.btnAlterar.Click += new System.EventHandler(this.btnAlterar_Click);
            // 
            // txtValorDia
            // 
            this.txtValorDia.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtValorDia.Location = new System.Drawing.Point(28, 276);
            this.txtValorDia.Name = "txtValorDia";
            this.txtValorDia.Size = new System.Drawing.Size(199, 26);
            this.txtValorDia.TabIndex = 22;
            // 
            // lblValorDia
            // 
            this.lblValorDia.AutoSize = true;
            this.lblValorDia.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorDia.Location = new System.Drawing.Point(27, 239);
            this.lblValorDia.Name = "lblValorDia";
            this.lblValorDia.Size = new System.Drawing.Size(101, 19);
            this.lblValorDia.TabIndex = 21;
            this.lblValorDia.Text = "Valor do Dia";
            // 
            // txtMarcaVeiculo
            // 
            this.txtMarcaVeiculo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMarcaVeiculo.Location = new System.Drawing.Point(31, 191);
            this.txtMarcaVeiculo.Name = "txtMarcaVeiculo";
            this.txtMarcaVeiculo.Size = new System.Drawing.Size(199, 26);
            this.txtMarcaVeiculo.TabIndex = 20;
            // 
            // lblMarcaVeiculo
            // 
            this.lblMarcaVeiculo.AutoSize = true;
            this.lblMarcaVeiculo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarcaVeiculo.Location = new System.Drawing.Point(35, 154);
            this.lblMarcaVeiculo.Name = "lblMarcaVeiculo";
            this.lblMarcaVeiculo.Size = new System.Drawing.Size(55, 19);
            this.lblMarcaVeiculo.TabIndex = 19;
            this.lblMarcaVeiculo.Text = "Marca";
            // 
            // txtMVeiculo
            // 
            this.txtMVeiculo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMVeiculo.Location = new System.Drawing.Point(28, 108);
            this.txtMVeiculo.Name = "txtMVeiculo";
            this.txtMVeiculo.Size = new System.Drawing.Size(199, 26);
            this.txtMVeiculo.TabIndex = 18;
            // 
            // lblMVeiculo
            // 
            this.lblMVeiculo.AutoSize = true;
            this.lblMVeiculo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMVeiculo.Location = new System.Drawing.Point(35, 86);
            this.lblMVeiculo.Name = "lblMVeiculo";
            this.lblMVeiculo.Size = new System.Drawing.Size(65, 19);
            this.lblMVeiculo.TabIndex = 17;
            this.lblMVeiculo.Text = "Modelo";
            // 
            // dgvLocacao
            // 
            this.dgvLocacao.AllowUserToAddRows = false;
            this.dgvLocacao.AllowUserToDeleteRows = false;
            this.dgvLocacao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocacao.Location = new System.Drawing.Point(426, 38);
            this.dgvLocacao.Name = "dgvLocacao";
            this.dgvLocacao.ReadOnly = true;
            this.dgvLocacao.Size = new System.Drawing.Size(507, 410);
            this.dgvLocacao.TabIndex = 16;
            // 
            // btnIncluir
            // 
            this.btnIncluir.BackColor = System.Drawing.Color.SkyBlue;
            this.btnIncluir.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncluir.Location = new System.Drawing.Point(12, 326);
            this.btnIncluir.Name = "btnIncluir";
            this.btnIncluir.Size = new System.Drawing.Size(123, 33);
            this.btnIncluir.TabIndex = 15;
            this.btnIncluir.Text = "Incluir";
            this.btnIncluir.UseVisualStyleBackColor = false;
            this.btnIncluir.Click += new System.EventHandler(this.btnIncluir_Click);
            // 
            // txtCCliente
            // 
            this.txtCCliente.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCCliente.Location = new System.Drawing.Point(28, 44);
            this.txtCCliente.Name = "txtCCliente";
            this.txtCCliente.Size = new System.Drawing.Size(100, 26);
            this.txtCCliente.TabIndex = 14;
            // 
            // lblCCliente
            // 
            this.lblCCliente.AutoSize = true;
            this.lblCCliente.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCCliente.Location = new System.Drawing.Point(24, 13);
            this.lblCCliente.Name = "lblCCliente";
            this.lblCCliente.Size = new System.Drawing.Size(65, 19);
            this.lblCCliente.TabIndex = 13;
            this.lblCCliente.Text = "Código";
            // 
            // FLocacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(936, 450);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.btnRemover);
            this.Controls.Add(this.btnAlterar);
            this.Controls.Add(this.txtValorDia);
            this.Controls.Add(this.lblValorDia);
            this.Controls.Add(this.txtMarcaVeiculo);
            this.Controls.Add(this.lblMarcaVeiculo);
            this.Controls.Add(this.txtMVeiculo);
            this.Controls.Add(this.lblMVeiculo);
            this.Controls.Add(this.dgvLocacao);
            this.Controls.Add(this.btnIncluir);
            this.Controls.Add(this.txtCCliente);
            this.Controls.Add(this.lblCCliente);
            this.Name = "FLocacao";
            this.Text = "FLocacao";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocacao)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.Button btnAlterar;
        private System.Windows.Forms.TextBox txtValorDia;
        private System.Windows.Forms.Label lblValorDia;
        private System.Windows.Forms.TextBox txtMarcaVeiculo;
        private System.Windows.Forms.Label lblMarcaVeiculo;
        private System.Windows.Forms.TextBox txtMVeiculo;
        private System.Windows.Forms.Label lblMVeiculo;
        private System.Windows.Forms.DataGridView dgvLocacao;
        private System.Windows.Forms.Button btnIncluir;
        private System.Windows.Forms.TextBox txtCCliente;
        private System.Windows.Forms.Label lblCCliente;
    }
}