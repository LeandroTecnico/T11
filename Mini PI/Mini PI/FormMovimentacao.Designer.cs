namespace Mini_PI
{
    partial class FormMovimentacao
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
            label1 = new Label();
            cmbProduto = new ComboBox();
            cmbTipo = new ComboBox();
            txtQuantidade = new TextBox();
            btnRegistrar = new Button();
            btnVoltar = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("News706 BT", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 29);
            label1.Name = "label1";
            label1.Size = new Size(639, 57);
            label1.TabIndex = 0;
            label1.Text = "Movimentação de Produto";
            // 
            // cmbProduto
            // 
            cmbProduto.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbProduto.FormattingEnabled = true;
            cmbProduto.Location = new Point(208, 129);
            cmbProduto.Name = "cmbProduto";
            cmbProduto.Size = new Size(121, 33);
            cmbProduto.TabIndex = 1;
            // 
            // cmbTipo
            // 
            cmbTipo.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Entrada", "Saida" });
            cmbTipo.Location = new Point(208, 190);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 33);
            cmbTipo.Sorted = true;
            cmbTipo.TabIndex = 2;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtQuantidade.Location = new Point(208, 255);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(234, 33);
            txtQuantidade.TabIndex = 3;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(120, 350);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(209, 53);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(442, 350);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(209, 53);
            btnVoltar.TabIndex = 5;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(84, 129);
            label2.Name = "label2";
            label2.Size = new Size(94, 30);
            label2.TabIndex = 6;
            label2.Text = "Produto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(105, 193);
            label3.Name = "label3";
            label3.Size = new Size(57, 30);
            label3.TabIndex = 7;
            label3.Text = "Tipo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(74, 258);
            label4.Name = "label4";
            label4.Size = new Size(128, 30);
            label4.TabIndex = 8;
            label4.Text = "Quantidade";
            // 
            // FormMovimentacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnVoltar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtQuantidade);
            Controls.Add(cmbTipo);
            Controls.Add(cmbProduto);
            Controls.Add(label1);
            Name = "FormMovimentacao";
            Text = "FormMovimentacao";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbProduto;
        private ComboBox cmbTipo;
        private TextBox txtQuantidade;
        private Button btnRegistrar;
        private Button btnVoltar;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}