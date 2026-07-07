namespace proyecto_master
{
    partial class Dificultad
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
            this.btnDificil = new System.Windows.Forms.Button();
            this.btnNormal = new System.Windows.Forms.Button();
            this.btnFacil = new System.Windows.Forms.Button();
            this.lblDificultad = new System.Windows.Forms.Label();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDificil
            // 
            this.btnDificil.Location = new System.Drawing.Point(324, 177);
            this.btnDificil.Name = "btnDificil";
            this.btnDificil.Size = new System.Drawing.Size(164, 43);
            this.btnDificil.TabIndex = 26;
            this.btnDificil.Text = "Difícil";
            this.btnDificil.UseVisualStyleBackColor = true;
            this.btnDificil.Click += new System.EventHandler(this.btnDificil_Click);
            // 
            // btnNormal
            // 
            this.btnNormal.Location = new System.Drawing.Point(324, 244);
            this.btnNormal.Name = "btnNormal";
            this.btnNormal.Size = new System.Drawing.Size(164, 43);
            this.btnNormal.TabIndex = 27;
            this.btnNormal.Text = "Normal";
            this.btnNormal.UseVisualStyleBackColor = true;
            this.btnNormal.Click += new System.EventHandler(this.btnNormal_Click);
            // 
            // btnFacil
            // 
            this.btnFacil.Location = new System.Drawing.Point(324, 311);
            this.btnFacil.Name = "btnFacil";
            this.btnFacil.Size = new System.Drawing.Size(164, 43);
            this.btnFacil.TabIndex = 28;
            this.btnFacil.Text = "Fácil";
            this.btnFacil.UseVisualStyleBackColor = true;
            this.btnFacil.Click += new System.EventHandler(this.btnFacil_Click);
            // 
            // lblDificultad
            // 
            this.lblDificultad.AutoSize = true;
            this.lblDificultad.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDificultad.Font = new System.Drawing.Font("Imprint MT Shadow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDificultad.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblDificultad.Location = new System.Drawing.Point(306, 109);
            this.lblDificultad.Name = "lblDificultad";
            this.lblDificultad.Size = new System.Drawing.Size(206, 28);
            this.lblDificultad.TabIndex = 30;
            this.lblDificultad.Text = "Elije tu Difícultad:";
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(624, 395);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(164, 43);
            this.btnRegresar.TabIndex = 31;
            this.btnRegresar.Text = "&Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // Dificultad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::proyecto_master.Properties.Resources.WhatsApp_Image_2026_06_26_at_22_35_45;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.lblDificultad);
            this.Controls.Add(this.btnFacil);
            this.Controls.Add(this.btnNormal);
            this.Controls.Add(this.btnDificil);
            this.Name = "Dificultad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dificultad";
            this.Load += new System.EventHandler(this.Dificultad_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnDificil;
        private System.Windows.Forms.Button btnNormal;
        private System.Windows.Forms.Button btnFacil;
        private System.Windows.Forms.Label lblDificultad;
        private System.Windows.Forms.Button btnRegresar;
    }
}