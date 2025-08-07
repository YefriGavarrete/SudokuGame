namespace ProyectoEstructura
{
    partial class Sudoku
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sudoku));
            this.timerJuego = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblPistas = new System.Windows.Forms.Label();
            this.btnPistas = new System.Windows.Forms.Button();
            this.btnDetenerTiempo = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblDerrotas = new System.Windows.Forms.Label();
            this.lblVictorias = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblErrores = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnPartida = new System.Windows.Forms.Button();
            this.btnResolver = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbDificultad = new System.Windows.Forms.ComboBox();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.PanelVisible = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerJuego
            // 
            this.timerJuego.Tick += new System.EventHandler(this.timerJuego_Tick);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.BackgroundImage = global::ProyectoEstructura.Properties.Resources.IMG_20250318_WA0007;
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.groupBox1.Controls.Add(this.lblPistas);
            this.groupBox1.Controls.Add(this.btnPistas);
            this.groupBox1.Controls.Add(this.btnDetenerTiempo);
            this.groupBox1.Controls.Add(this.panel3);
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Controls.Add(this.lblDerrotas);
            this.groupBox1.Controls.Add(this.lblVictorias);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lblErrores);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnPartida);
            this.groupBox1.Controls.Add(this.btnResolver);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbDificultad);
            this.groupBox1.Controls.Add(this.lblTiempo);
            this.groupBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.groupBox1.Font = new System.Drawing.Font("Impact", 9.792F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(518, 9);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(508, 467);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            // 
            // lblPistas
            // 
            this.lblPistas.AutoSize = true;
            this.lblPistas.BackColor = System.Drawing.Color.Transparent;
            this.lblPistas.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPistas.ForeColor = System.Drawing.Color.White;
            this.lblPistas.Location = new System.Drawing.Point(289, 189);
            this.lblPistas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPistas.Name = "lblPistas";
            this.lblPistas.Size = new System.Drawing.Size(172, 20);
            this.lblPistas.TabIndex = 20;
            this.lblPistas.Text = "Pistas Restantes: 0";
            // 
            // btnPistas
            // 
            this.btnPistas.BackColor = System.Drawing.Color.Transparent;
            this.btnPistas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnPistas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPistas.FlatAppearance.BorderSize = 0;
            this.btnPistas.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnPistas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnPistas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPistas.Font = new System.Drawing.Font("Showcard Gothic", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPistas.ForeColor = System.Drawing.Color.White;
            this.btnPistas.Image = global::ProyectoEstructura.Properties.Resources.clue;
            this.btnPistas.Location = new System.Drawing.Point(334, 126);
            this.btnPistas.Name = "btnPistas";
            this.btnPistas.Size = new System.Drawing.Size(80, 60);
            this.btnPistas.TabIndex = 19;
            this.btnPistas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPistas.UseVisualStyleBackColor = false;
            this.btnPistas.Click += new System.EventHandler(this.btnPistas_Click);
            // 
            // btnDetenerTiempo
            // 
            this.btnDetenerTiempo.BackColor = System.Drawing.Color.Transparent;
            this.btnDetenerTiempo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnDetenerTiempo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetenerTiempo.FlatAppearance.BorderSize = 0;
            this.btnDetenerTiempo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnDetenerTiempo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnDetenerTiempo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetenerTiempo.Font = new System.Drawing.Font("Showcard Gothic", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDetenerTiempo.ForeColor = System.Drawing.Color.Transparent;
            this.btnDetenerTiempo.Image = ((System.Drawing.Image)(resources.GetObject("btnDetenerTiempo.Image")));
            this.btnDetenerTiempo.Location = new System.Drawing.Point(258, 20);
            this.btnDetenerTiempo.Name = "btnDetenerTiempo";
            this.btnDetenerTiempo.Size = new System.Drawing.Size(55, 53);
            this.btnDetenerTiempo.TabIndex = 18;
            this.btnDetenerTiempo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDetenerTiempo.UseVisualStyleBackColor = false;
            this.btnDetenerTiempo.Click += new System.EventHandler(this.btnDetenerTiempo_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel3.BackgroundImage")));
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel3.Location = new System.Drawing.Point(40, 116);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(47, 40);
            this.panel3.TabIndex = 17;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel2.Location = new System.Drawing.Point(40, 219);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(47, 40);
            this.panel2.TabIndex = 17;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = global::ProyectoEstructura.Properties.Resources.trophy__1_;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Location = new System.Drawing.Point(41, 162);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(46, 44);
            this.panel1.TabIndex = 16;
            // 
            // lblDerrotas
            // 
            this.lblDerrotas.AutoSize = true;
            this.lblDerrotas.BackColor = System.Drawing.Color.Transparent;
            this.lblDerrotas.Font = new System.Drawing.Font("Showcard Gothic", 12.096F);
            this.lblDerrotas.ForeColor = System.Drawing.Color.White;
            this.lblDerrotas.Location = new System.Drawing.Point(91, 229);
            this.lblDerrotas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDerrotas.Name = "lblDerrotas";
            this.lblDerrotas.Size = new System.Drawing.Size(97, 21);
            this.lblDerrotas.TabIndex = 15;
            this.lblDerrotas.Text = "Derrotas";
            // 
            // lblVictorias
            // 
            this.lblVictorias.AutoSize = true;
            this.lblVictorias.BackColor = System.Drawing.Color.Transparent;
            this.lblVictorias.Font = new System.Drawing.Font("Showcard Gothic", 12.096F);
            this.lblVictorias.ForeColor = System.Drawing.Color.White;
            this.lblVictorias.Location = new System.Drawing.Point(92, 178);
            this.lblVictorias.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVictorias.Name = "lblVictorias";
            this.lblVictorias.Size = new System.Drawing.Size(96, 21);
            this.lblVictorias.TabIndex = 14;
            this.lblVictorias.Text = "Victorias";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Showcard Gothic", 12.096F);
            this.label3.Location = new System.Drawing.Point(116, 84);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 21);
            this.label3.TabIndex = 13;
            // 
            // lblErrores
            // 
            this.lblErrores.AutoSize = true;
            this.lblErrores.BackColor = System.Drawing.Color.Transparent;
            this.lblErrores.Font = new System.Drawing.Font("Showcard Gothic", 12.096F);
            this.lblErrores.ForeColor = System.Drawing.Color.White;
            this.lblErrores.Location = new System.Drawing.Point(92, 126);
            this.lblErrores.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblErrores.Name = "lblErrores";
            this.lblErrores.Size = new System.Drawing.Size(85, 21);
            this.lblErrores.TabIndex = 12;
            this.lblErrores.Text = "Errores";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(318, 15);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 20);
            this.label2.TabIndex = 11;
            this.label2.Text = "Tiempo";
            this.label2.Visible = false;
            // 
            // btnPartida
            // 
            this.btnPartida.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnPartida.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPartida.ForeColor = System.Drawing.Color.White;
            this.btnPartida.Image = ((System.Drawing.Image)(resources.GetObject("btnPartida.Image")));
            this.btnPartida.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPartida.Location = new System.Drawing.Point(28, 324);
            this.btnPartida.Margin = new System.Windows.Forms.Padding(2);
            this.btnPartida.Name = "btnPartida";
            this.btnPartida.Size = new System.Drawing.Size(206, 65);
            this.btnPartida.TabIndex = 5;
            this.btnPartida.Text = "Nueva Partida";
            this.btnPartida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPartida.UseVisualStyleBackColor = false;
            this.btnPartida.Click += new System.EventHandler(this.btnPartida_Click);
            // 
            // btnResolver
            // 
            this.btnResolver.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnResolver.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResolver.ForeColor = System.Drawing.Color.White;
            this.btnResolver.Image = ((System.Drawing.Image)(resources.GetObject("btnResolver.Image")));
            this.btnResolver.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnResolver.Location = new System.Drawing.Point(273, 324);
            this.btnResolver.Margin = new System.Windows.Forms.Padding(2);
            this.btnResolver.Name = "btnResolver";
            this.btnResolver.Size = new System.Drawing.Size(205, 64);
            this.btnResolver.TabIndex = 6;
            this.btnResolver.Text = "Resolver";
            this.btnResolver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnResolver.UseVisualStyleBackColor = false;
            this.btnResolver.Click += new System.EventHandler(this.btnResolver_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(37, 15);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "Nivel de Dificultad";
            // 
            // cmbDificultad
            // 
            this.cmbDificultad.Font = new System.Drawing.Font("Showcard Gothic", 12.096F);
            this.cmbDificultad.FormattingEnabled = true;
            this.cmbDificultad.Items.AddRange(new object[] {
            "Facil",
            "Medio",
            "Dificil"});
            this.cmbDificultad.Location = new System.Drawing.Point(40, 36);
            this.cmbDificultad.Margin = new System.Windows.Forms.Padding(2);
            this.cmbDificultad.Name = "cmbDificultad";
            this.cmbDificultad.Size = new System.Drawing.Size(143, 28);
            this.cmbDificultad.TabIndex = 7;
            // 
            // lblTiempo
            // 
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Font = new System.Drawing.Font("Showcard Gothic", 12.096F);
            this.lblTiempo.Location = new System.Drawing.Point(318, 39);
            this.lblTiempo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(0, 21);
            this.lblTiempo.TabIndex = 8;
            // 
            // PanelVisible
            // 
            this.PanelVisible.BackColor = System.Drawing.Color.Tomato;
            this.PanelVisible.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PanelVisible.BackgroundImage")));
            this.PanelVisible.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.PanelVisible.Location = new System.Drawing.Point(8, 9);
            this.PanelVisible.Margin = new System.Windows.Forms.Padding(2);
            this.PanelVisible.Name = "PanelVisible";
            this.PanelVisible.Size = new System.Drawing.Size(503, 467);
            this.PanelVisible.TabIndex = 12;
            // 
            // Sudoku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1028, 488);
            this.Controls.Add(this.PanelVisible);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Sudoku";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sudoku";
            this.Load += new System.EventHandler(this.Sudoku_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbDificultad;
        private System.Windows.Forms.Button btnResolver;
        private System.Windows.Forms.Button btnPartida;
        private System.Windows.Forms.Timer timerJuego;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblErrores;
        private System.Windows.Forms.Label lblDerrotas;
        private System.Windows.Forms.Label lblVictorias;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnDetenerTiempo;
        private System.Windows.Forms.Button btnPistas;
        private System.Windows.Forms.Label lblPistas;
        private System.Windows.Forms.Panel PanelVisible;
    }
}