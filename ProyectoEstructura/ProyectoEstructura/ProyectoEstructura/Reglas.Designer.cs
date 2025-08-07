namespace ProyectoEstructura
{
    partial class Reglas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reglas));
            this.lblCreditos = new System.Windows.Forms.Label();
            this.timerReglas = new System.Windows.Forms.Timer(this.components);
            this.lblR = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCreditos
            // 
            this.lblCreditos.BackColor = System.Drawing.Color.Transparent;
            this.lblCreditos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCreditos.Font = new System.Drawing.Font("Bauhaus 93", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreditos.ForeColor = System.Drawing.Color.White;
            this.lblCreditos.Image = global::ProyectoEstructura.Properties.Resources.Custom_Icon_Design_Pretty_Office_9_Help_file_48;
            this.lblCreditos.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCreditos.Location = new System.Drawing.Point(94, 48);
            this.lblCreditos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCreditos.Name = "lblCreditos";
            this.lblCreditos.Size = new System.Drawing.Size(284, 88);
            this.lblCreditos.TabIndex = 4;
            this.lblCreditos.Text = "Reglas del \r\njuego Sudoku:";
            this.lblCreditos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerReglas
            // 
            this.timerReglas.Tick += new System.EventHandler(this.timerReglas_Tick);
            // 
            // lblR
            // 
            this.lblR.BackColor = System.Drawing.Color.Transparent;
            this.lblR.Font = new System.Drawing.Font("Bahnschrift Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblR.ForeColor = System.Drawing.Color.White;
            this.lblR.Location = new System.Drawing.Point(403, 175);
            this.lblR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblR.Name = "lblR";
            this.lblR.Size = new System.Drawing.Size(525, 364);
            this.lblR.TabIndex = 5;
            this.lblR.Text = "label1";
            // 
            // Reglas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ProyectoEstructura.Properties.Resources.OIP__1_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(964, 609);
            this.Controls.Add(this.lblR);
            this.Controls.Add(this.lblCreditos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Reglas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reglas";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Reglas_FormClosing);
            this.Load += new System.EventHandler(this.Reglas_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblCreditos;
        private System.Windows.Forms.Timer timerReglas;
        private System.Windows.Forms.Label lblR;
    }
}