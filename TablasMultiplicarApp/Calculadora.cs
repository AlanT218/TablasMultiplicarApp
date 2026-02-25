using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TablasMultiplicarApp
{
    public partial class Calculadora : Form
    {
        public Calculadora()
        {
            InitializeComponent();
            this.Load += Calculadora_Load;
        }

        private void Calculadora_Load(object sender, EventArgs e)
        {
            try
            {
                // ✅ NO tocamos pictureBox1 (se queda con tu imagen anterior)
                // pictureBox1.Image ...  (NO)

                // ✅ Cargamos inicio.png en el nuevo PictureBox
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox2.Image = Image.FromFile(
                    Path.Combine(Application.StartupPath, "img", "inicio.png")
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la imagen inicio.png\n" + ex.Message);
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
        private void mostrarTablasToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void button3_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show("¿Seguro que deseas salir?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
                Application.Exit();
        }

        private void botonPractica_Click(object sender, EventArgs e)
        {
            var frm = new Practica();
            frm.FormClosed += (s, args) => this.Show();
            this.Hide();
            frm.Show();
        }

        private void botonLista_Click(object sender, EventArgs e)
        {
            var frm = new Tabla();
            frm.FormClosed += (s, args) => this.Show();
            this.Hide();
            frm.Show();
        }
    }
}