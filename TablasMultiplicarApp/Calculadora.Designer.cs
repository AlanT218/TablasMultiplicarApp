namespace TablasMultiplicarApp
{
    partial class Calculadora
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calculadora));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            botonLista = new Button();
            botonPractica = new Button();
            btnSalir = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(91, 36);
            label1.Name = "label1";
            label1.Size = new Size(392, 38);
            label1.TabIndex = 1;
            label1.Text = "Tablas de multiplicar";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(20, 23);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(66, 58);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // botonLista
            // 
            botonLista.BackColor = Color.FromArgb(0, 192, 0);
            botonLista.Location = new Point(116, 138);
            botonLista.Margin = new Padding(3, 2, 3, 2);
            botonLista.Name = "botonLista";
            botonLista.Size = new Size(360, 40);
            botonLista.TabIndex = 3;
            botonLista.Text = "Lista completa de multiplicaciones";
            botonLista.UseVisualStyleBackColor = false;
            botonLista.Click += botonLista_Click;
            // 
            // botonPractica
            // 
            botonPractica.BackColor = Color.FromArgb(0, 192, 0);
            botonPractica.Location = new Point(116, 198);
            botonPractica.Margin = new Padding(3, 2, 3, 2);
            botonPractica.Name = "botonPractica";
            botonPractica.Size = new Size(360, 42);
            botonPractica.TabIndex = 4;
            botonPractica.Text = "Practica de multiplicaciones";
            botonPractica.UseVisualStyleBackColor = false;
            botonPractica.Click += botonPractica_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Tomato;
            btnSalir.Font = new Font("Verdana", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(633, 328);
            btnSalir.Margin = new Padding(3, 2, 3, 2);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(98, 33);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += button3_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(489, 58);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(373, 255);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // Calculadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(874, 415);
            Controls.Add(pictureBox2);
            Controls.Add(btnSalir);
            Controls.Add(botonPractica);
            Controls.Add(botonLista);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Calculadora";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MenuCalculadora";
            Load += Calculadora_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private PictureBox pictureBox1;
        private Button botonLista;
        private Button botonPractica;
        private Button btnSalir;
        private PictureBox pictureBox2;
    }
}
