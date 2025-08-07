using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using System.Collections;
using System.Threading;
using System.Runtime.InteropServices;


namespace ProyectoEstructura
{
    
    public partial class Sudoku : Form     //16032025
    {
        //instancias
        SoundPlayer sonidoFacil = new SoundPlayer(Properties.Resources._05__Super_Mario_64_Main_Theme);
        SoundPlayer sonidoIntermedio = new SoundPlayer(Properties.Resources.Wander);
        SoundPlayer sonidoDificil = new SoundPlayer(Properties.Resources.Power);
        SoundPlayer sonidoPerder = new SoundPlayer(Properties.Resources.GameOver);
        SoundPlayer sonidoVictoria = new SoundPlayer(Properties.Resources._50__Fortress_Clear);
        SoundPlayer Sonido = new SoundPlayer(Properties.Resources._05__Super_Mario_64_Main_Theme);

        int tiempoTranscurrido = 0;
        int errores = 0;
        int victorias = 0;
        int derrotas = 0;
        bool cargandoNivel = false;
        int TamañoCuadricula;
        int TamañoCaja;
        int TamañoCelda;
        TextBox[,] Campo;
        TextBox sender;
        int[,] SolucionActual;
        int pistasRestantes;
        static List<string> pistasDisponibles = new List<string>();
        static Random rand = new Random();

        public void ReproducirSonidoFacil()
        {
            sonidoFacil.PlayLooping();
        }
        public void ReproducirSonidoIntermedio()
        {
            sonidoIntermedio.PlayLooping();
        }
        public void ReproducirSonidoDificil()
        {
            sonidoDificil.PlayLooping();
        }
        public void ReproducirSonidoPerder()
        {
            sonidoPerder.Play();
        }
        public void ReproducirSonidoVictoria()
        {
            sonidoVictoria.Play();
        }

        //Niveles de Dificultad

        // arreglos bidimencionales

        int[,] NivelFacil = new int[9, 9]
         {
            {5, 0, 4, 0, 0, 8, 9, 1, 2},
            {0, 7, 2, 1, 9, 0, 0, 0, 0},
            {1, 0, 0, 3, 4, 0, 0, 6, 7},

            {0, 5, 9, 0, 6, 0, 4, 2, 0},
            {4, 0, 6, 0, 5, 3, 0, 0, 1},
            {7, 0, 0, 9, 0, 4, 8, 0, 6},

            {9, 0, 1, 0, 3, 0, 2, 8, 0},
            {2, 0, 0, 4, 0, 9, 0, 0, 5},
            {0, 4, 5, 0, 8, 6, 1, 0, 9}
        };

        //int[,] NivelFacil = new int[9, 9]
        //{
        //    {5, 3, 4, 6, 7, 8, 9, 1, 2},
        //    {6, 7, 2, 1, 9, 5, 3, 4, 8},
        //    {1, 9, 8, 3, 4, 2, 5, 6, 7},

        //    {8, 5, 9, 7, 6, 1, 4, 2, 3},
        //    {4, 2, 6, 8, 5, 3, 7, 9, 1},
        //    {7, 1, 3, 9, 2, 4, 8, 5, 6},

        //    {9, 6, 1, 5, 3, 7, 2, 8, 4},
        //    {2, 8, 7, 4, 1, 9, 6, 3, 5},
        //    {3, 4, 5, 2, 8, 6, 1, 7, 0}
        //};

        int[,] SolucionNivelFacil = new int[9, 9]
        {
            {5, 3, 4, 6, 7, 8, 9, 1, 2},
            {6, 7, 2, 1, 9, 5, 3, 4, 8},
            {1, 9, 8, 3, 4, 2, 5, 6, 7},
            
            {8, 5, 9, 7, 6, 1, 4, 2, 3},
            {4, 2, 6, 8, 5, 3, 7, 9, 1},
            {7, 1, 3, 9, 2, 4, 8, 5, 6},
            
            {9, 6, 1, 5, 3, 7, 2, 8, 4},
            {2, 8, 7, 4, 1, 9, 6, 3, 5},
            {3, 4, 5, 2, 8, 6, 1, 7, 9}
        };

        int[,] NivelMedio = new int[9, 9]
          {
           {1, 7, 0, 0, 4, 9, 0, 8, 0},
           {0, 0, 0, 8, 0, 3, 0, 0, 9},
           {0, 8, 9, 0, 6, 0, 7, 0, 5},
           
           {0, 9, 0, 3, 0, 7, 0, 5, 1},
           {0, 0, 3, 0, 5, 0, 9, 7, 0},
           {2, 5, 0, 1, 9, 0, 4, 0, 0},
         
           {0, 0, 4, 0, 1, 0, 3, 0, 8},
           {7, 0, 1, 0, 8, 2, 0, 0, 4},
           {5, 0, 0, 9, 0, 0, 1, 6, 0}
        };

        int[,] SolucionMedio = new int[9, 9]
        {
           {1, 7, 2, 5, 4, 9, 6, 8, 3},
           {6, 4, 5, 8, 7, 3, 2, 1, 9},           
           {3, 8, 9, 2, 6, 1, 7, 4, 5},
           
           {4, 9, 6, 3, 2, 7, 8, 5, 1},
           {8, 1, 3, 4, 5, 6, 9, 7, 2},           
           {2, 5, 7, 1, 9, 8, 4, 3, 6},
           
           {9, 6, 4, 7, 1, 5, 3, 2, 8},
           {7, 3, 1, 6, 8, 2, 5, 9, 4},
           {5, 2, 8, 9, 3, 4, 1, 6, 7}
        };

        int[,] Niveldificil = new int[9, 9]
        {
            {8, 7, 0, 3, 4, 5, 0, 0, 6},
            {0, 0, 9, 0, 0, 6, 0, 0, 1},
            {0, 5, 0, 0, 0, 1, 0, 0, 0},

            {0, 3, 0, 4, 0, 9, 0, 8, 5},
            {0, 9, 0, 0, 0, 0, 7, 0, 0},
            {7, 0, 0, 5, 0, 0, 0, 0, 0},
            
            {6, 0, 3, 0, 5, 0, 0, 9, 7},
            {0, 1, 0, 6, 0, 0, 3, 0, 0},
            {0, 2, 0, 0, 0, 0, 5, 0, 0}
        };

        int[,] SolucionDificil = new int[9, 9]
        {
            {8, 7, 1, 3, 4, 5, 9, 2, 6},
            {3, 4, 9, 7, 2, 6, 8, 5, 1},
            {2, 5, 6, 8, 9, 1, 4, 7, 3},
          
            {1, 3, 2, 4, 7, 9, 6, 8, 5},
            {5, 9, 8, 1, 6, 2, 7, 3, 4},
            {7, 6, 4, 5, 3, 8, 2, 1, 9},
            
            {6, 8, 3, 2, 5, 4, 1, 9, 7},
            {9, 1, 5, 6, 8, 7, 3, 4, 2},
            {4, 2, 7, 9, 1, 3, 5, 6, 8}
        };

        //PROCESOS
        public Sudoku()
        {
            InitializeComponent();
            Cuadricula(9, 50, 10, 10);
            lblErrores.Text = "Errores: 0";
            lblDerrotas.Text = "Derrotas: 0";
            lblVictorias.Text = "Victorias: 0";
            timerJuego.Interval = 1000;
            btnDetenerTiempo.Enabled = false;
            btnResolver.Enabled = false;
            btnPistas.Enabled = false;
            this.MaximizeBox = false;
        }
        private void CampoC(object sender)
        {
            if (cargandoNivel) return;

            TextBox celda = sender as TextBox; // Convierte el objeto sender a un TextBox dinámicamente.

            // Verifica si la celda no es nula y tiene texto.
            if (celda != null && !string.IsNullOrEmpty(celda.Text))
            {
                if (!int.TryParse(celda.Text, out _))
                {
                    celda.BackColor = Color.Blue;  // Se pone el fondo blanco si no es un número.
                    MessageBox.Show("Solo se permiten numeros..!");
                    celda.Text = "";
                    return;  // Si no es un número, no se hace nada más y se sale del método.
                }

                Point location = celda.Location; // Obtiene la ubicacion de la celda.

                // Calcula la fila y la columna de la celda en la cuadrícula.
                int fila = (location.Y - 10) / (TamañoCelda);
                int columna = (location.X - 10) / (TamañoCelda);

                if (fila < 0 || columna < 0)
                    return;

                int valorIngresado;

                if (int.TryParse(celda.Text, out valorIngresado))
                {
                    // Si el valor ingresado no es correcto segun la solucion actual.
                    if (valorIngresado != SolucionActual[fila, columna])
                    {
                        celda.BackColor = Color.Red; // Pone el fondo de la celda en rojo (valor incorrecto).

                        // Determina cuántos errores son permitidos dependiendo del nivel.
                        int cantidadErrores = 0;
                        if (SolucionActual == SolucionNivelFacil)
                            cantidadErrores = 8;
                        else if (SolucionActual == SolucionMedio)
                            cantidadErrores = 5;
                        else if (SolucionActual == SolucionDificil)
                            cantidadErrores = 3;

                        errores++; // Incrementa el contador de errores.
                        lblErrores.Text = "Errores: " + errores + "/"+cantidadErrores; // Salida

                        if (errores == cantidadErrores)
                        {
                            sonidoPerder.Play();
                            timerJuego.Stop();  
                            MessageDerrota message = new MessageDerrota("Has cometido mas de " + cantidadErrores + " errores. ¡Has perdido!");
                            message.ShowDialog(); 
                            derrotas++; 
                            lblDerrotas.Text = "Derrotas: " + derrotas; 
                            LimpiarTablero(); 
                            ResetearTiempo(); 
                            PanelVisible.Visible = true;
                            btnResolver.Enabled=false;
                            btnPistas.Enabled=false;
                            btnDetenerTiempo.Enabled=false;
                            lblPistas.Text = "Pistas Restantes: ?";
                        }
                    }
                    else
                    {
                        celda.BackColor = Color.Lime; // Si el valor es correcto, cambia el fondo de la celda a verde.
                    }

                    // Si el tablero es valido sin errores, muestra el mensaje de victoria.
                    if (ValidarTablero())
                    {
                        timerJuego.Stop(); // Detiene el temporizador.
                        sonidoVictoria.Play(); // Reproduce el sonido de victoria.
                        MessageBoxVic messageBoxVic = new MessageBoxVic(); // Crea una nueva ventana de victoria.
                        messageBoxVic.ShowDialog(); // Muestra la ventana de victoria.
                        victorias++; // Incrementa el contador de victorias.
                        lblVictorias.Text = "Victorias: " + victorias; // Muestra el numero de victorias.
                        
                        LimpiarTablero(); 
                        ResetearTiempo();            
                        btnPistas.Enabled = false;
                        btnResolver.Enabled = false;
                        btnDetenerTiempo.Enabled = false;
                        PanelVisible.Visible = true;
                    }
                }
            }

            // Si la celda está vacía o solo tiene espacios, se pone de color blanco.
            if (string.IsNullOrWhiteSpace(celda.Text))
            {
                celda.BackColor = Color.White; // Cambia el fondo de la celda a blanco.
            }


        }
        public void Campo_TextChanged(object sender, EventArgs e)
        {
            CampoC(sender);
        }

        public void Cuadricula(int tamaño, int tamañoCelda, int inicioX, int inicioY)
        {
            TamañoCuadricula = tamaño;
            TamañoCelda = tamañoCelda;
            Campo = new TextBox[TamañoCuadricula,TamañoCuadricula];// arreglo bidimecional, crea 9*9 = 81 celdas que se pasan al textbox camp
            int horizontal = inicioX;
            int vertical = inicioY;

            TamañoCaja = tamaño / (int)Math.Sqrt(tamaño); // subcuadriculas

            for (int i = 0; i < TamañoCuadricula; i++)
            {
                if (i % TamañoCaja == 0)
                    vertical += 2;
                horizontal = inicioX;

                for (int j = 0; j < TamañoCuadricula; j++)
                {
                    if (j % TamañoCaja == 0)
                        horizontal += 2;

                    Campo[i, j] = new TextBox()
                    {
                        Size = new Size(TamañoCelda, TamañoCelda),
                        Location = new Point(horizontal, vertical),
                        TextAlign = HorizontalAlignment.Center,
                        Font = new Font("Arial", TamañoCelda / 2, FontStyle.Bold),
                        MaxLength = 1,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    Campo[i, j].TextChanged += new EventHandler(Campo_TextChanged); //susbcricion campo al evento
                    this.Controls.Add(Campo[i, j]);//se agrega el control a la colección de controles
                    horizontal += TamañoCelda + 2; //separacion de celdas
                }
                vertical += TamañoCelda + 1; //separacion de celdas
            }
        }

        //modificado 16032025
        public void IniciarNuevaPartida(NivelDificultad nivelDificultad)    //modificado
        {
            if (timerJuego.Enabled)
            {
                timerJuego.Stop();
            }
            LimpiarTablero();
            cargandoNivel = true;    
            CargarNivel(nivelDificultad);
            tiempoTranscurrido = 0;
            errores = 0;    
            lblErrores.Text = "Errores: 0 ";
            lblTiempo.Text = "Tiempo: 00:00";
            lblPistas.Text = "Pistas Restantes: ?";
            timerJuego.Start();
            PanelVisible.Visible = false;
            cargandoNivel = false;
        }
        public enum NivelDificultad   //Constantes de nivel de dificultad
        {
            Sinespecificar,
            Facil,
            Medio,
            Dificil
        }
        public NivelDificultad CargarNivelDificultad()//
        {
            if (cmbDificultad.SelectedItem == null)// si lo del combobox esta vacio que me retorn el nivel de dificultad sin especificar
            {
                MessageBox.Show("Por favor, selecciona un nivel de dificultad.");
                LimpiarTablero();
                cmbDificultad.Focus();//enfoco el combobox
                return NivelDificultad.Sinespecificar;
            }
            string nivelSeleccionado = cmbDificultad.SelectedItem.ToString();//si no esta vacio que me retorne el nivel de dificultad seleccionado
            if (Enum.TryParse(nivelSeleccionado, out NivelDificultad nivelDificultad))
            {
                return nivelDificultad;
            }
            else
            {
                MessageBox.Show("Nivel de dificultad no válido. Se cargará el nivel fácil por defecto.");
                return NivelDificultad.Facil;
            }
        }
        public void CargarNivel(NivelDificultad nivelDificuldad)
        {
            int[,] nivel; //declaro arreglo bidimecional
            cargandoNivel = true;
            switch (nivelDificuldad)
            {
                case NivelDificultad.Facil://
                    nivel = NivelFacil;
                    sonidoFacil.PlayLooping();
                    SolucionActual = SolucionNivelFacil;
                    break;
                case NivelDificultad.Medio:
                    nivel = NivelMedio;
                    sonidoIntermedio.PlayLooping();
                    SolucionActual = SolucionMedio;
                    break;
                case NivelDificultad.Dificil:
                    nivel = Niveldificil;
                    sonidoDificil.PlayLooping();
                    SolucionActual = SolucionDificil;
                    break;
                default:
                    throw new ArgumentException("Nivel no válido");
            }
            try
            {
                for (int i = 0; i < TamañoCuadricula; i++)
                {
                    for (int j = 0; j < TamañoCuadricula; j++)
                    {
                        if (nivel[i, j] != 0)
                        {
                            Campo[i, j].Text = nivel[i, j].ToString();
                            Campo[i, j].ReadOnly = true;
                            Campo[i, j].ForeColor = Color.Black;
                            Campo[i, j].BackColor = Color.LightGray;
                        }
                        else
                        {
                            Campo[i, j].Text = "";
                            Campo[i, j].BackColor = Color.White;
                            Campo[i, j].ReadOnly = false;
                            Campo[i, j].ForeColor = Color.Black;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el nivel: {ex.Message}");
            }

            cargandoNivel = false;
        }
        bool ValidarTablero()
        {
            for (int i = 0; i < TamañoCuadricula; i++)
            {
                for (int j = 0; j < TamañoCuadricula; j++)
                {
                    if (string.IsNullOrWhiteSpace(Campo[i, j].Text) || Campo[i, j].Text != SolucionActual[i, j].ToString())
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        public void GeneradorDePista()
        {
            //Cargar el nivel de dificultad que lo tengo declaro arriba
            NivelDificultad nivelDificultad = CargarNivelDificultad();
            switch (nivelDificultad)
            {
                case NivelDificultad.Facil:
                    pistasRestantes = 8;
                    break;
                case NivelDificultad.Medio:
                    pistasRestantes = 5;
                    break;
                case NivelDificultad.Dificil:
                    pistasRestantes = 1;
                    break;
                default:
                    pistasRestantes = 0;
                    break;

            }
        }

        void ProporcionarPista()
        {
            //verifica si hay pistas restantes
            if (pistasRestantes > 0)
            {
                //creo una lista para almacenar las celdas vacias
                List<(int, int)> celdasVacias = new List<(int, int)>();
                for (int i = 0; i < TamañoCuadricula; i++)
                {
                    for (int j = 0; j < TamañoCuadricula; j++)
                    {
                        if (string.IsNullOrWhiteSpace(Campo[i, j].Text))
                        {
                            //agregar los valores de las celdas vacias a la lista
                            celdasVacias.Add((i, j));
                        }
                    }
                }
                //verifico si todavia hay una celda vacia en la lista
                if (celdasVacias.Count > 0)
                {
                    //selecciono una celda aleatoria de la lista
                    var (fila, columna) = celdasVacias[rand.Next(celdasVacias.Count)];
                    Campo[fila, columna].Text = SolucionActual[fila, columna].ToString();
                    Campo[fila, columna].BackColor = Color.Yellow;//cambio el color de la celda a amarillo
                    MessageBox.Show($"🔥 ¡Gran movimiento! 🔥\n\nSe ingreso el numero {SolucionActual[fila, columna]} en la posicion (Fila: {fila + 1}, Columna: {columna + 1})",
                    "Sugerencia de Sudoku", MessageBoxButtons.OK,MessageBoxIcon.Information);
                    pistasRestantes--;
                    lblPistas.Text = "Pistas Restantes: " + pistasRestantes;
                }
            }
            else
            {
                MessageBox.Show("No te quedan mas pistas disponibles :(", "Sin pistas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        void Resolver()
        {
            cargandoNivel = true;
            bool resuelto = ResolverSudoku();
            if (resuelto)
            {
                timerJuego.Stop();
                sonidoPerder.Play();
                MessageBox.Show("¡Sudoku resuelto con exito!", "Te has Rendido :(", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnDetenerTiempo.Enabled = false;    
                derrotas++;
                lblDerrotas.Text = "Derrotas:" + derrotas;
                PanelVisible.Visible = true;
                btnResolver.Enabled = false;
                lblPistas.Text = "Pistas Restantes: ?";
            }
            else
            {
                MessageBox.Show("No se pudo resolver el Sudoku.");
            }
            cargandoNivel = false;
        }
        bool ResolverSudoku()
        {
            //recorre las filas y columnas
            for (int fila = 0; fila < 9; fila++)
            {
                for (int columna = 0; columna < 9; columna++)
                {
                    if (string.IsNullOrWhiteSpace(Campo[fila, columna].Text)) // Verifica si la celda está vacía
                    {
                        //coloco el número en la celda ya se
                        for (int num = 1; num <= 9; num++)
                        {
                            //si el número es valido en fila y en la columna pues
                            if (!EsValido(fila, columna, num)) continue; 
                            //que lo coloque en la celda
                            Campo[fila, columna].Text = num.ToString();

                            if (ResolverSudoku()) return true;

                            // Si no se encuentra una solucion deshace el movimiento
                            Campo[fila, columna].Text = "";  

                        }
                        return false; // No hay solución para esta celda
                    }
                }
            }
            return true; // El Sudoku está resuelto
        }

        bool EsValido(int fila, int columna, int num)
        {    
            string numStr = num.ToString();
            //Me ayuda a calcular los indices de la subcuadrícula 3x3 que contiene la celda
            int inicioFila = (fila / 3) * 3, inicioColumna = (columna / 3) * 3;
            for (int i = 0; i < 9; i++)
            {
                if (Campo[fila, i].Text == numStr || //verifico si el numero ya esta en la fila
                    Campo[i, columna].Text == numStr || 
                    Campo[inicioFila + i / 3, inicioColumna + i % 3].Text == numStr) // Verifica si el número ya está en la subcuadrícula 3x3
                {
                    return false;
                }
            }
            return true; //true si el número no está en la fila, columna o subcuadrícula
        }
        void ActualizarTemporizador()    //modificado
        {
            tiempoTranscurrido++;
            int horas = tiempoTranscurrido / 3600;
            int minutos = (tiempoTranscurrido % 3600) / 60;
            int segundos = tiempoTranscurrido % 60;
            lblTiempo.Text = $"Tiempo: {horas:D2}:{minutos:D2}:{segundos:D2}";
        }
        void ResetearTiempo()
        {
            tiempoTranscurrido = 0;
            lblTiempo.Text = "Tiempo: 00:00:00";
            lblErrores.Text = "Errores: 0 ";
        }  
        void DetenerTiempo()
        {
            if (timerJuego.Enabled)
            {
                timerJuego.Stop();
                PanelVisible.Visible = true;
                btnPistas.Enabled = false;
                btnResolver.Enabled = false;
            }
            else
            {
                timerJuego.Start();
                PanelVisible.Visible = false;
                btnPistas.Enabled = true;
                btnResolver.Enabled = true;
            }
        }
        void LimpiarTablero()
        {
            foreach (var celda in Campo)
            {
                celda.Text = "";
                celda.ReadOnly = false;
                celda.ForeColor = Color.Black;
            }
        }  
        //EVENTOS 
        private void btnResolver_Click(object sender, EventArgs e)
        {
            Resolver();
        }

        private void btnPartida_Click(object sender, EventArgs e)   //modificado
        {           
            LimpiarTablero();
            NivelDificultad nivelDificultad = CargarNivelDificultad();
            if (nivelDificultad != NivelDificultad.Sinespecificar)
            {
                btnDetenerTiempo.Enabled = true;
                btnResolver.Enabled = true;
                btnPistas.Enabled = true;
                IniciarNuevaPartida(nivelDificultad);
                GeneradorDePista();
                PanelVisible.Visible = false;                           
            }
            else
            {
                PanelVisible.Visible = true;
            }
        }

        private void timerJuego_Tick(object sender, EventArgs e)
        {
            ActualizarTemporizador();
        }
        private void btnDetenerTiempo_Click(object sender, EventArgs e)
        {
            DetenerTiempo();
        }
        private void btnPistas_Click(object sender, EventArgs e)
        {
            ProporcionarPista();   
        }
        private void Sudoku_Load(object sender, EventArgs e)
        {
            // Nada
        }
    }
}
