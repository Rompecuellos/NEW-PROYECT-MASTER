namespace proyecto_master
{
    partial class Preguntas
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
            this.panelPregunta = new System.Windows.Forms.Panel();
            this.lblNumeroPregunta = new System.Windows.Forms.Label();
            this.btnOpcion3 = new System.Windows.Forms.Button();
            this.btnOpcion2 = new System.Windows.Forms.Button();
            this.btnOpcion1 = new System.Windows.Forms.Button();
            this.btnOpcion0 = new System.Windows.Forms.Button();
            this.lblPregunta = new System.Windows.Forms.Label();
            this.pbTiempo = new System.Windows.Forms.ProgressBar();
            this.timerJuego = new System.Windows.Forms.Timer(this.components);
            this.panelPregunta.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPregunta
            // 
            this.panelPregunta.BackColor = System.Drawing.Color.Transparent;
            this.panelPregunta.Controls.Add(this.lblNumeroPregunta);
            this.panelPregunta.Controls.Add(this.btnOpcion3);
            this.panelPregunta.Controls.Add(this.btnOpcion2);
            this.panelPregunta.Controls.Add(this.btnOpcion1);
            this.panelPregunta.Controls.Add(this.btnOpcion0);
            this.panelPregunta.Controls.Add(this.lblPregunta);
            this.panelPregunta.Location = new System.Drawing.Point(88, 119);
            this.panelPregunta.Name = "panelPregunta";
            this.panelPregunta.Size = new System.Drawing.Size(643, 267);
            this.panelPregunta.TabIndex = 26;
            // 
            // lblNumeroPregunta
            // 
            this.lblNumeroPregunta.AutoSize = true;
            this.lblNumeroPregunta.BackColor = System.Drawing.Color.Black;
            this.lblNumeroPregunta.Font = new System.Drawing.Font("Imprint MT Shadow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroPregunta.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblNumeroPregunta.Location = new System.Drawing.Point(3, 15);
            this.lblNumeroPregunta.Name = "lblNumeroPregunta";
            this.lblNumeroPregunta.Size = new System.Drawing.Size(65, 25);
            this.lblNumeroPregunta.TabIndex = 28;
            this.lblNumeroPregunta.Text = "NUM";
            this.lblNumeroPregunta.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnOpcion3
            // 
            this.btnOpcion3.Location = new System.Drawing.Point(335, 207);
            this.btnOpcion3.Name = "btnOpcion3";
            this.btnOpcion3.Size = new System.Drawing.Size(217, 48);
            this.btnOpcion3.TabIndex = 9;
            this.btnOpcion3.Text = "d)";
            this.btnOpcion3.UseVisualStyleBackColor = true;
            this.btnOpcion3.Click += new System.EventHandler(this.btnOpcion3_Click);
            // 
            // btnOpcion2
            // 
            this.btnOpcion2.BackColor = System.Drawing.Color.Transparent;
            this.btnOpcion2.Location = new System.Drawing.Point(335, 144);
            this.btnOpcion2.Name = "btnOpcion2";
            this.btnOpcion2.Size = new System.Drawing.Size(217, 48);
            this.btnOpcion2.TabIndex = 8;
            this.btnOpcion2.Text = "c)";
            this.btnOpcion2.UseVisualStyleBackColor = false;
            this.btnOpcion2.Click += new System.EventHandler(this.btnOpcion2_Click);
            // 
            // btnOpcion1
            // 
            this.btnOpcion1.Location = new System.Drawing.Point(88, 207);
            this.btnOpcion1.Name = "btnOpcion1";
            this.btnOpcion1.Size = new System.Drawing.Size(217, 48);
            this.btnOpcion1.TabIndex = 7;
            this.btnOpcion1.Text = "b)";
            this.btnOpcion1.UseVisualStyleBackColor = true;
            this.btnOpcion1.Click += new System.EventHandler(this.btnOpcion1_Click);
            // 
            // btnOpcion0
            // 
            this.btnOpcion0.Location = new System.Drawing.Point(88, 144);
            this.btnOpcion0.Name = "btnOpcion0";
            this.btnOpcion0.Size = new System.Drawing.Size(217, 48);
            this.btnOpcion0.TabIndex = 6;
            this.btnOpcion0.Text = "a)";
            this.btnOpcion0.UseVisualStyleBackColor = true;
            this.btnOpcion0.Click += new System.EventHandler(this.btnOpcion0_Click);
            // 
            // lblPregunta
            // 
            this.lblPregunta.AutoSize = true;
            this.lblPregunta.Font = new System.Drawing.Font("Imprint MT Shadow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPregunta.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPregunta.Location = new System.Drawing.Point(13, 49);
            this.lblPregunta.Name = "lblPregunta";
            this.lblPregunta.Size = new System.Drawing.Size(143, 25);
            this.lblPregunta.TabIndex = 5;
            this.lblPregunta.Text = "PREGUNTA ";
            this.lblPregunta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPregunta.Click += new System.EventHandler(this.lblPregunta_Click);
            // 
            // pbTiempo
            // 
            this.pbTiempo.Location = new System.Drawing.Point(34, 87);
            this.pbTiempo.Name = "pbTiempo";
            this.pbTiempo.Size = new System.Drawing.Size(733, 15);
            this.pbTiempo.TabIndex = 27;
            this.pbTiempo.Click += new System.EventHandler(this.pbTiempo_Click);
            // 
            // timerJuego
            // 
            this.timerJuego.Interval = 1000;
            this.timerJuego.Tick += new System.EventHandler(this.timerJuego_Tick);
            // 
            // Preguntas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::proyecto_master.Properties.Resources.WhatsApp_Image_2026_06_26_at_22_35_45;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pbTiempo);
            this.Controls.Add(this.panelPregunta);
            this.Name = "Preguntas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Preguntas";
            this.Load += new System.EventHandler(this.Preguntas_Load);
            this.panelPregunta.ResumeLayout(false);
            this.panelPregunta.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelPregunta;
        private System.Windows.Forms.Button btnOpcion3;
        private System.Windows.Forms.Button btnOpcion2;
        private System.Windows.Forms.Button btnOpcion1;
        private System.Windows.Forms.Button btnOpcion0;
        private System.Windows.Forms.Label lblPregunta;
        private System.Windows.Forms.ProgressBar pbTiempo;
        private System.Windows.Forms.Timer timerJuego;
        private System.Windows.Forms.Label lblNumeroPregunta;
    }
}