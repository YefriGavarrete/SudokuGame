using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Media;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoEstructura
{
    public partial class PantallaMenu : Form
    {
        private SoundPlayer player;
        private Stream reproducir;
        private SoundPlayer clic; 

        public PantallaMenu()
        {
            InitializeComponent();
            reproducir = new MemoryStream();
            Properties.Resources.retro.CopyTo(reproducir);
            reproducir.Position = 0;
            player = new SoundPlayer(reproducir);

             Stream clickStream = new MemoryStream();
            Properties.Resources._01__Nintendo_Mark.CopyTo(clickStream);
            clickStream.Position = 0;
            clic = new SoundPlayer(clickStream);

            this.MaximizeBox = false;
        }

        void InvocarFormularios(Form form)
        {
            clic.Play(); 
            form.Show();
            this.Hide();

            //Invoca este formulario al cerrar el nuevo formulario
                            //expresión lambda
            form.FormClosed += (s, args) => this.Show();
            form.Show();

            form.FormClosed += (s, args) =>
            {
                this.Show();
                player.Play(); 
            };
        }

        private void btnComenzar_Click(object sender, EventArgs e)
        {
            InvocarFormularios(new Sudoku());
        }

        private void btnComenzar_MouseEnter(object sender, EventArgs e)
        {
            btnComenzar.ForeColor = Color.Purple;

        }

        private void btnComenzar_MouseLeave(object sender, EventArgs e)
        {
            btnComenzar.ForeColor = Color.White;
        }

        private void btnReglas_MouseEnter(object sender, EventArgs e)
        {
            btnReglas.ForeColor = Color.Yellow;
        }

        private void btnReglas_MouseLeave(object sender, EventArgs e)
        {
            btnReglas.ForeColor = Color.White;
        }

        private void btnEquipo_MouseEnter(object sender, EventArgs e)
        {
            btnEquipo.ForeColor = Color.SlateBlue;
        }

        private void btnEquipo_MouseLeave(object sender, EventArgs e)
        {
            btnEquipo.ForeColor = Color.White;
        }

        private void btnCerrar_MouseEnter(object sender, EventArgs e)
        {
            btnCerrar.ForeColor = Color.Red;
        }

        private void btnCerrar_MouseLeave(object sender, EventArgs e)
        {
            btnCerrar.ForeColor = Color.White;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEquipo_Click(object sender, EventArgs e)
        {
            InvocarFormularios(new Creditos());
        }

        private void PantallaMenu_Load(object sender, EventArgs e)
        {
            player.Play();
        }

        private void PantallaMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            player.Stop();

        }
        private void PantallaMenu_Activated(object sender, EventArgs e)
        {
            player.Play();
        }
        private void btnReglas_Click(object sender, EventArgs e)
        {
            InvocarFormularios(new Reglas());
        }
    }
}
