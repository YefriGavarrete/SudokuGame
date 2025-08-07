using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;
using System.IO;
using System.Media;



namespace ProyectoEstructura
{
    public partial class Creditos : Form
    {
        private SoundPlayer player; 
        private Stream reproducir;
        private int velocidad = 1; 
        public Creditos()
        {
            InitializeComponent();


            reproducir = new MemoryStream();
            Properties.Resources.FlowerGarden.CopyTo(reproducir);
            reproducir.Position = 0;
            player = new SoundPlayer(reproducir);

            this.MaximizeBox = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            player.Play();


            timer1.Interval = 50;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblCreditos.Top -= velocidad;

            if (lblCreditos.Bottom < 0)
            {
                lblCreditos.Top = this.ClientSize.Height;
            }
        }
        private void Creditos_Load(object sender, EventArgs e)
        {
            player.Play();

            lblCreditos.Text = "Desarrolladores:\n" +
                              "-Yefri Valeriano – 123390093\n" +
                              "-César Pérez – 222390027\n" +
                              "-Juan Barahona – 321310101\n" +
                              "-Brayan Bustillo – 122310061\n" +
                              "-Marisa Enamorado – 222390032\n\n" +
                              "Gracias por ver :)";

            timer1.Interval = 50;
            timer1.Start();
        }

        private void Creditos_FormClosing(object sender, FormClosingEventArgs e)
        {
            player.Stop();
            player.Dispose();
            reproducir.Dispose();
        }

       
    }
    }

