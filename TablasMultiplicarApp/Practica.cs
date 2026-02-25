using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace TablasMultiplicarApp
{
    public partial class Practica : Form
    {
        private readonly Random _rnd = new Random();
        private int _a;
        private int _b;

        public Practica()
        {
            InitializeComponent();
            this.Shown += Practica_Shown;
            this.AcceptButton = btnVerificar;
        }

        private void Practica_Shown(object sender, EventArgs e)
        {
            GenerarNuevaOperacion();
        }

        private void GenerarNuevaOperacion()
        {
            _a = _rnd.Next(1, 11);
            _b = _rnd.Next(1, 11);

            lblOperacion.Text = $"¿Cuánto es {_a} × {_b}?";
            txtRespuesta.Clear();
            lblResultado.Text = "";
            picResultado.Visible = false;
            txtRespuesta.Focus();
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            GenerarNuevaOperacion();
        }

        private async void MostrarResultado(bool correcto, int respuestaCorrecta)
        {
            lblResultado.Font = new Font("Comic Sans MS", 26F, FontStyle.Bold);

            if (correcto)
            {
                lblResultado.ForeColor = Color.Green;
                lblResultado.Text = "🎉 ¡MUY BIEN! 🎉";

                picResultado.Image = Image.FromFile(
                    Path.Combine(Application.StartupPath, "img", "correcto.png")
                );
            }
            else
            {
                lblResultado.ForeColor = Color.Red;
                lblResultado.Text = $"😢 ¡¡INCORRECTO!! Era {respuestaCorrecta}";

                picResultado.Image = Image.FromFile(
                    Path.Combine(Application.StartupPath, "img", "incorrecto.png")
                );
            }

            picResultado.Visible = true;

            // pequeña animación
            var original = lblResultado.Font;
            lblResultado.Font = new Font(original.FontFamily, 32F, FontStyle.Bold);
            await Task.Delay(200);
            lblResultado.Font = original;
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRespuesta.Text.Trim(), out int user))
            {
                lblResultado.ForeColor = Color.DarkOrange;
                lblResultado.Font = new Font("Comic Sans MS", 20F, FontStyle.Bold);
                lblResultado.Text = "✏️ Escribe un número válido";
                picResultado.Visible = false;
                txtRespuesta.Focus();
                txtRespuesta.SelectAll();
                return;
            }

            int correcta = _a * _b;

            if (user == correcta)
            {
                MostrarResultado(true, correcta);

                var t = new System.Windows.Forms.Timer();
                t.Interval = 1200;
                t.Tick += (s, ev) =>
                {
                    t.Stop();
                    t.Dispose();
                    GenerarNuevaOperacion();
                };
                t.Start();
            }
            else
            {
                MostrarResultado(false, correcta);
                txtRespuesta.Focus();
                txtRespuesta.SelectAll();
            }
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Practica_Load(object sender, EventArgs e)
        {

        }

        private void lblOperacion_Click(object sender, EventArgs e)
        {

        }
    }
}