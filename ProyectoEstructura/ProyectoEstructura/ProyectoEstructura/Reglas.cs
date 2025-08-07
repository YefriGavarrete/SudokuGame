using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ProyectoEstructura
{

    public partial class Reglas : Form
    {
        private SoundPlayer player;
        private Stream reproducir;
        private int velocidad = 1;
        public Reglas()
        {
            InitializeComponent();

            //instancia
            reproducir = new MemoryStream();
            Properties.Resources._64__Cast_List.CopyTo(reproducir);
            reproducir.Position = 0;
            player = new SoundPlayer(reproducir);
            this.MaximizeBox = false;
        }





        private void timerReglas_Tick(object sender, EventArgs e)
        {
            lblR.Top -= velocidad;

            if (lblR.Bottom < 0)
            {
                lblR.Top = this.ClientSize.Height;
            }
        }

        private void Reglas_Load(object sender, EventArgs e)
        {
            player.Play();

            lblR.Text = "1. Uso de Números:\n" +
                            "-Solo se pueden usar números del 1 al 9.\n" +
                            "-Cada número debe aparecer una sola " +
                            "vez en cada fila, " +
                            "columna y bloque de 3x3.\n" +
                            "2. Estructura de la Cuadrícula:\n " +
                            "-La cuadrícula tiene 9 filas, 9 columnas " +
                            "y 9 bloques de 3x3.\n" +
                            "-Algunos números ya están colocados al " +
                            "inicio, y el objetivo es completar " +
                            "los espacios vacíos.\n" +
                            "3. Proceso de Resolución:\n " +
                            "-No se debe adivinar: El Sudoku se basa " +
                            "en la lógica y el " +
                            "razonamiento deductivo.\n" +
                            "-Proceso de eliminación: Identifica los " +
                            "números faltantes en filas, columnas " +
                            "o bloques y descarta opciones basándote " +
                            "en los números ya presentes.\n " +
                            "-Paciencia y observación: Escanea la " +
                            "cuadrícula para encontrar " +
                            "oportunidades de colocar números sin " +
                            "repetirlos.\n " +
                            "4. Finalización:\n " +
                            "-El juego termina cuando se completa " +
                            "toda la cuadrícula con los números " +
                            "correctos, " +
                            "sin repeticiones en filas, columnas o " +
                            "bloques.";



            timerReglas.Interval = 60;
            timerReglas.Start();
        }

        private void Reglas_FormClosing(object sender, FormClosingEventArgs e)
        {
            player.Stop();
            player.Dispose();
            reproducir.Dispose();
        }

        // private void lblCreditos_Click(object sender, EventArgs e)


        // private void label1_Click(object sender, EventArgs e)


    }
}
