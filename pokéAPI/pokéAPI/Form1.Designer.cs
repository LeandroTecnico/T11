namespace pokéAPI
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
            picPokemon = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            txtPokemon = new TextBox();
            lblNome = new Label();
            btnBuscar = new Button();
            lblAltura = new Label();
            lblPeso = new Label();
            ((System.ComponentModel.ISupportInitialize)picPokemon).BeginInit();
            SuspendLayout();
            // 
            // picPokemon
            // 
            picPokemon.BackColor = Color.Transparent;
            picPokemon.Location = new Point(268, 70);
            picPokemon.Name = "picPokemon";
            picPokemon.Size = new Size(191, 175);
            picPokemon.SizeMode = PictureBoxSizeMode.StretchImage;
            picPokemon.TabIndex = 0;
            picPokemon.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Snap ITC", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(117, 9);
            label1.Name = "label1";
            label1.Size = new Size(477, 48);
            label1.TabIndex = 1;
            label1.Text = "Pesquisa de Pokémon";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(123, 270);
            label2.Name = "label2";
            label2.Size = new Size(122, 25);
            label2.TabIndex = 2;
            label2.Text = "Põe o nome";
            // 
            // txtPokemon
            // 
            txtPokemon.Location = new Point(251, 272);
            txtPokemon.Name = "txtPokemon";
            txtPokemon.Size = new Size(208, 23);
            txtPokemon.TabIndex = 3;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = Color.Transparent;
            lblNome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.ForeColor = Color.White;
            lblNome.Location = new Point(172, 310);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(54, 25);
            lblNome.TabIndex = 7;
            lblNome.Text = "label";
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.RosyBrown;
            btnBuscar.Location = new Point(488, 272);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(96, 28);
            btnBuscar.TabIndex = 10;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.BackColor = Color.Transparent;
            lblAltura.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAltura.ForeColor = Color.White;
            lblAltura.Location = new Point(172, 347);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(54, 25);
            lblAltura.TabIndex = 11;
            lblAltura.Text = "label";
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.BackColor = Color.Transparent;
            lblPeso.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPeso.ForeColor = Color.White;
            lblPeso.Location = new Point(172, 385);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(54, 25);
            lblPeso.TabIndex = 12;
            lblPeso.Text = "label";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._3575628;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPeso);
            Controls.Add(lblAltura);
            Controls.Add(btnBuscar);
            Controls.Add(lblNome);
            Controls.Add(txtPokemon);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(picPokemon);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picPokemon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPokemon;
        private Label label1;
        private Label label2;
        private TextBox txtPokemon;
        private Label lblNome;
        private Button btnBuscar;
        private Label lblAltura;
        private Label lblPeso;
    }
}
