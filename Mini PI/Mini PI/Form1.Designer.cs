namespace Mini_PI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNome = new TextBox();
            txtTipo = new TextBox();
            txtEstoque = new TextBox();
            txtPreco = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnSalvar = new Button();
            button1 = new Button();
            button2 = new Button();
            label5 = new Label();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Font = new Font("RomanT", 12F, FontStyle.Bold);
            txtNome.Location = new Point(121, 95);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(280, 30);
            txtNome.TabIndex = 0;
            // 
            // txtTipo
            // 
            txtTipo.Font = new Font("RomanT", 12F, FontStyle.Bold);
            txtTipo.Location = new Point(121, 170);
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(280, 30);
            txtTipo.TabIndex = 1;
            // 
            // txtEstoque
            // 
            txtEstoque.Font = new Font("RomanT", 12F, FontStyle.Bold);
            txtEstoque.Location = new Point(121, 252);
            txtEstoque.Name = "txtEstoque";
            txtEstoque.Size = new Size(280, 30);
            txtEstoque.TabIndex = 2;
            // 
            // txtPreco
            // 
            txtPreco.Font = new Font("RomanT", 12F, FontStyle.Bold);
            txtPreco.Location = new Point(121, 328);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(280, 30);
            txtPreco.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 100);
            label1.Name = "label1";
            label1.Size = new Size(65, 25);
            label1.TabIndex = 4;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(40, 175);
            label2.Name = "label2";
            label2.Size = new Size(49, 25);
            label2.TabIndex = 5;
            label2.Text = "Tipo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(35, 257);
            label3.Name = "label3";
            label3.Size = new Size(80, 25);
            label3.TabIndex = 6;
            label3.Text = "Estoque";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(40, 333);
            label4.Name = "label4";
            label4.Size = new Size(60, 25);
            label4.TabIndex = 7;
            label4.Text = "Preço";
            // 
            // btnSalvar
            // 
            btnSalvar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(156, 384);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(131, 42);
            btnSalvar.TabIndex = 8;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(319, 384);
            button1.Name = "button1";
            button1.Size = new Size(131, 42);
            button1.TabIndex = 9;
            button1.Text = "Lista";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(474, 384);
            button2.Name = "button2";
            button2.Size = new Size(131, 42);
            button2.TabIndex = 10;
            button2.Text = "Movimentação";
            button2.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bernard MT Condensed", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(35, 23);
            label5.Name = "label5";
            label5.Size = new Size(426, 57);
            label5.TabIndex = 11;
            label5.Text = "Cadastro Do Produto";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnSalvar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPreco);
            Controls.Add(txtEstoque);
            Controls.Add(txtTipo);
            Controls.Add(txtNome);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtTipo;
        private TextBox txtEstoque;
        private TextBox txtPreco;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnSalvar;
        private Button button1;
        private Button button2;
        private Label label5;
    }
}
