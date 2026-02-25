namespace TablasMultiplicarApp
{
    partial class Practica
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private Button btnVolver;
        private Label lblOperacion;
        private TextBox txtRespuesta;
        private Button btnVerificar;
        private Button btnNueva;
        private Label lblResultado;
        private PictureBox picResultado;

        private void InitializeComponent()
        {
            btnVolver = new Button();
            lblOperacion = new Label();
            txtRespuesta = new TextBox();
            btnVerificar = new Button();
            btnNueva = new Button();
            lblResultado = new Label();
            picResultado = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picResultado).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.Tomato;
            btnVolver.Location = new Point(642, 310);
            btnVolver.Margin = new Padding(3, 2, 3, 2);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(131, 38);
            btnVolver.TabIndex = 4;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click_1;
            // 
            // lblOperacion
            // 
            lblOperacion.Font = new Font("Verdana", 36F, FontStyle.Bold);
            lblOperacion.Location = new Point(37, 41);
            lblOperacion.Name = "lblOperacion";
            lblOperacion.Size = new Size(612, 75);
            lblOperacion.TabIndex = 0;
            lblOperacion.TextAlign = ContentAlignment.MiddleLeft;
            lblOperacion.Click += lblOperacion_Click;
            // 
            // txtRespuesta
            // 
            txtRespuesta.Font = new Font("Verdana", 18F);
            txtRespuesta.Location = new Point(655, 62);
            txtRespuesta.Margin = new Padding(3, 2, 3, 2);
            txtRespuesta.Name = "txtRespuesta";
            txtRespuesta.Size = new Size(88, 37);
            txtRespuesta.TabIndex = 1;
            // 
            // btnVerificar
            // 
            btnVerificar.BackColor = Color.LightGreen;
            btnVerificar.Location = new Point(175, 165);
            btnVerificar.Margin = new Padding(3, 2, 3, 2);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(131, 45);
            btnVerificar.TabIndex = 2;
            btnVerificar.Text = "Verificar";
            btnVerificar.UseVisualStyleBackColor = false;
            btnVerificar.Click += btnVerificar_Click;
            // 
            // btnNueva
            // 
            btnNueva.BackColor = Color.Khaki;
            btnNueva.Location = new Point(332, 165);
            btnNueva.Margin = new Padding(3, 2, 3, 2);
            btnNueva.Name = "btnNueva";
            btnNueva.Size = new Size(131, 45);
            btnNueva.TabIndex = 3;
            btnNueva.Text = "Nueva";
            btnNueva.UseVisualStyleBackColor = false;
            btnNueva.Click += btnNueva_Click;
            // 
            // lblResultado
            // 
            lblResultado.Font = new Font("Comic Sans MS", 26F, FontStyle.Bold);
            lblResultado.Location = new Point(76, 289);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(496, 60);
            lblResultado.TabIndex = 5;
            lblResultado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picResultado
            // 
            picResultado.Location = new Point(591, 130);
            picResultado.Margin = new Padding(3, 2, 3, 2);
            picResultado.Name = "picResultado";
            picResultado.Size = new Size(219, 150);
            picResultado.SizeMode = PictureBoxSizeMode.Zoom;
            picResultado.TabIndex = 6;
            picResultado.TabStop = false;
            picResultado.Visible = false;
            // 
            // Practica
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(866, 376);
            Controls.Add(lblOperacion);
            Controls.Add(txtRespuesta);
            Controls.Add(btnVerificar);
            Controls.Add(btnNueva);
            Controls.Add(btnVolver);
            Controls.Add(lblResultado);
            Controls.Add(picResultado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Practica";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Practica de multiplicaciones";
            Load += Practica_Load;
            ((System.ComponentModel.ISupportInitialize)picResultado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}