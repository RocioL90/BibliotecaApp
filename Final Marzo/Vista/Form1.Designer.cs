namespace Final_Marzo.Vista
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
            lblDNI = new Label();
            txtDNI = new TextBox();
            btnBuscarSocio = new Button();
            lblNombre = new Label();
            lblTipo = new Label();
            lblLimites = new Label();
            label2 = new Label();
            txtISBN = new TextBox();
            btnAgregarLibro = new Button();
            lstLibros = new ListBox();
            btnConfirmarPrestamo = new Button();
            SuspendLayout();
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(69, 27);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(35, 20);
            lblDNI.TabIndex = 0;
            lblDNI.Text = "DNI";
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(136, 27);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(125, 27);
            txtDNI.TabIndex = 1;
            txtDNI.TextChanged += textDNI_TextChanged;
            // 
            // btnBuscarSocio
            // 
            btnBuscarSocio.Location = new Point(279, 27);
            btnBuscarSocio.Name = "btnBuscarSocio";
            btnBuscarSocio.Size = new Size(94, 29);
            btnBuscarSocio.TabIndex = 2;
            btnBuscarSocio.Text = "Buscar Socio";
            btnBuscarSocio.UseVisualStyleBackColor = true;
            btnBuscarSocio.Click += btnBuscarSocio_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(136, 71);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(50, 20);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "label2";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(136, 100);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(50, 20);
            lblTipo.TabIndex = 4;
            lblTipo.Text = "label2";
            // 
            // lblLimites
            // 
            lblLimites.AutoSize = true;
            lblLimites.Location = new Point(136, 131);
            lblLimites.Name = "lblLimites";
            lblLimites.Size = new Size(50, 20);
            lblLimites.TabIndex = 5;
            lblLimites.Text = "label2";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(73, 180);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 6;
            label2.Text = "\"ISBN:\"";
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(77, 220);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(125, 27);
            txtISBN.TabIndex = 7;
            // 
            // btnAgregarLibro
            // 
            btnAgregarLibro.Location = new Point(81, 263);
            btnAgregarLibro.Name = "btnAgregarLibro";
            btnAgregarLibro.Size = new Size(130, 29);
            btnAgregarLibro.TabIndex = 8;
            btnAgregarLibro.Text = "Agregar Libro";
            btnAgregarLibro.UseVisualStyleBackColor = true;
            btnAgregarLibro.Click += btnAgregarLibro_Click;
            // 
            // lstLibros
            // 
            lstLibros.FormattingEnabled = true;
            lstLibros.Location = new Point(94, 303);
            lstLibros.Name = "lstLibros";
            lstLibros.Size = new Size(150, 104);
            lstLibros.TabIndex = 9;
            // 
            // btnConfirmarPrestamo
            // 
            btnConfirmarPrestamo.Location = new Point(408, 377);
            btnConfirmarPrestamo.Name = "btnConfirmarPrestamo";
            btnConfirmarPrestamo.Size = new Size(94, 29);
            btnConfirmarPrestamo.TabIndex = 10;
            btnConfirmarPrestamo.Text = "Confirmar Préstamo";
            btnConfirmarPrestamo.UseVisualStyleBackColor = true;
            btnConfirmarPrestamo.Click += btnConfirmarPrestamo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConfirmarPrestamo);
            Controls.Add(lstLibros);
            Controls.Add(btnAgregarLibro);
            Controls.Add(txtISBN);
            Controls.Add(label2);
            Controls.Add(lblLimites);
            Controls.Add(lblTipo);
            Controls.Add(lblNombre);
            Controls.Add(btnBuscarSocio);
            Controls.Add(txtDNI);
            Controls.Add(lblDNI);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDNI;
        private TextBox txtDNI;
        private Button btnBuscarSocio;
        private Label lblNombre;
        private Label lblTipo;
        private Label lblLimites;
        private Label label2;
        private TextBox txtISBN;
        private Button btnAgregarLibro;
        private ListBox lstLibros;
        private Button btnConfirmarPrestamo;
    }
}