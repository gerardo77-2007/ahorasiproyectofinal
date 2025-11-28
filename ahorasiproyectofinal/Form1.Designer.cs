namespace ahorasiproyectofinal
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.picEstado = new System.Windows.Forms.PictureBox();
            this.btnAutomatico = new System.Windows.Forms.Button();
            this.btnManual = new System.Windows.Forms.Button();
            this.btnMotorOn = new System.Windows.Forms.Button();
            this.btnMotorOff = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picEstado)).BeginInit();
            this.SuspendLayout();
            // 
            // picEstado
            // 
            this.picEstado.Location = new System.Drawing.Point(249, 83);
            this.picEstado.Name = "picEstado";
            this.picEstado.Size = new System.Drawing.Size(182, 115);
            this.picEstado.TabIndex = 0;
            this.picEstado.TabStop = false;
            // 
            // btnAutomatico
            // 
            this.btnAutomatico.Location = new System.Drawing.Point(225, 256);
            this.btnAutomatico.Name = "btnAutomatico";
            this.btnAutomatico.Size = new System.Drawing.Size(75, 23);
            this.btnAutomatico.TabIndex = 1;
            this.btnAutomatico.Text = "AUTO";
            this.btnAutomatico.UseVisualStyleBackColor = true;
            this.btnAutomatico.Click += new System.EventHandler(this.btnAutomatico_Click);
            // 
            // btnManual
            // 
            this.btnManual.Location = new System.Drawing.Point(388, 256);
            this.btnManual.Name = "btnManual";
            this.btnManual.Size = new System.Drawing.Size(75, 23);
            this.btnManual.TabIndex = 2;
            this.btnManual.Text = "MANUAL";
            this.btnManual.UseVisualStyleBackColor = true;
            this.btnManual.Click += new System.EventHandler(this.btnManual_Click);
            // 
            // btnMotorOn
            // 
            this.btnMotorOn.Location = new System.Drawing.Point(225, 312);
            this.btnMotorOn.Name = "btnMotorOn";
            this.btnMotorOn.Size = new System.Drawing.Size(75, 23);
            this.btnMotorOn.TabIndex = 3;
            this.btnMotorOn.Text = "ABRIR";
            this.btnMotorOn.UseVisualStyleBackColor = true;
            this.btnMotorOn.Click += new System.EventHandler(this.btnMotorOn_Click);
            // 
            // btnMotorOff
            // 
            this.btnMotorOff.Location = new System.Drawing.Point(388, 312);
            this.btnMotorOff.Name = "btnMotorOff";
            this.btnMotorOff.Size = new System.Drawing.Size(75, 23);
            this.btnMotorOff.TabIndex = 4;
            this.btnMotorOff.Text = "Cerrar";
            this.btnMotorOff.UseVisualStyleBackColor = true;
            this.btnMotorOff.Click += new System.EventHandler(this.btnMotorOff_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnMotorOff);
            this.Controls.Add(this.btnMotorOn);
            this.Controls.Add(this.btnManual);
            this.Controls.Add(this.btnAutomatico);
            this.Controls.Add(this.picEstado);
            this.Name = "Form1";
            this.Text = "ser";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picEstado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

       
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox picEstado;
        private System.Windows.Forms.Button btnAutomatico;
        private System.Windows.Forms.Button btnManual;
        private System.Windows.Forms.Button btnMotorOn;
        private System.Windows.Forms.Button btnMotorOff;
    }
}

