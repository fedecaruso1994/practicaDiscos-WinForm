namespace APP_DISCOS
{
    partial class FrmAltaDiscos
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblLanzamiento = new System.Windows.Forms.Label();
            this.lblCantidadCanciones = new System.Windows.Forms.Label();
            this.textBoxTitulo = new System.Windows.Forms.TextBox();
            this.textBoxCanciones = new System.Windows.Forms.TextBox();
            this.BtnAceptar = new System.Windows.Forms.Button();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.dateTimeLanzamiento = new System.Windows.Forms.DateTimePicker();
            this.lblArtista = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();
            this.cboArtista = new System.Windows.Forms.ComboBox();
            this.cboGenero = new System.Windows.Forms.ComboBox();
            this.txtUrlImagenTapa = new System.Windows.Forms.TextBox();
            this.lblUrlImagen = new System.Windows.Forms.Label();
            this.pictureTapa = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureTapa)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(111, 73);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(51, 20);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Titulo:";
            // 
            // lblLanzamiento
            // 
            this.lblLanzamiento.AutoSize = true;
            this.lblLanzamiento.Location = new System.Drawing.Point(107, 171);
            this.lblLanzamiento.Name = "lblLanzamiento";
            this.lblLanzamiento.Size = new System.Drawing.Size(105, 20);
            this.lblLanzamiento.TabIndex = 1;
            this.lblLanzamiento.Text = "Lanzamiento:";
            // 
            // lblCantidadCanciones
            // 
            this.lblCantidadCanciones.AutoSize = true;
            this.lblCantidadCanciones.Location = new System.Drawing.Point(107, 126);
            this.lblCantidadCanciones.Name = "lblCantidadCanciones";
            this.lblCantidadCanciones.Size = new System.Drawing.Size(88, 20);
            this.lblCantidadCanciones.TabIndex = 2;
            this.lblCantidadCanciones.Text = "Canciones:";
            // 
            // textBoxTitulo
            // 
            this.textBoxTitulo.Location = new System.Drawing.Point(226, 67);
            this.textBoxTitulo.Name = "textBoxTitulo";
            this.textBoxTitulo.Size = new System.Drawing.Size(157, 26);
            this.textBoxTitulo.TabIndex = 0;
            // 
            // textBoxCanciones
            // 
            this.textBoxCanciones.Location = new System.Drawing.Point(226, 120);
            this.textBoxCanciones.Name = "textBoxCanciones";
            this.textBoxCanciones.Size = new System.Drawing.Size(157, 26);
            this.textBoxCanciones.TabIndex = 1;
            // 
            // BtnAceptar
            // 
            this.BtnAceptar.Location = new System.Drawing.Point(111, 364);
            this.BtnAceptar.Name = "BtnAceptar";
            this.BtnAceptar.Size = new System.Drawing.Size(119, 46);
            this.BtnAceptar.TabIndex = 6;
            this.BtnAceptar.Text = "Aceptar";
            this.BtnAceptar.UseVisualStyleBackColor = true;
            this.BtnAceptar.Click += new System.EventHandler(this.BtnAceptar_Click);
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.Location = new System.Drawing.Point(305, 364);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(119, 46);
            this.BtnCancelar.TabIndex = 7;
            this.BtnCancelar.Text = "Cancelar";
            this.BtnCancelar.UseVisualStyleBackColor = true;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // dateTimeLanzamiento
            // 
            this.dateTimeLanzamiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeLanzamiento.Location = new System.Drawing.Point(226, 165);
            this.dateTimeLanzamiento.Name = "dateTimeLanzamiento";
            this.dateTimeLanzamiento.Size = new System.Drawing.Size(157, 26);
            this.dateTimeLanzamiento.TabIndex = 2;
            // 
            // lblArtista
            // 
            this.lblArtista.AutoSize = true;
            this.lblArtista.Location = new System.Drawing.Point(107, 220);
            this.lblArtista.Name = "lblArtista";
            this.lblArtista.Size = new System.Drawing.Size(59, 20);
            this.lblArtista.TabIndex = 10;
            this.lblArtista.Text = "Artista:";
            // 
            // lblGenero
            // 
            this.lblGenero.AutoSize = true;
            this.lblGenero.Location = new System.Drawing.Point(107, 270);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(67, 20);
            this.lblGenero.TabIndex = 12;
            this.lblGenero.Text = "Género:";
            // 
            // cboArtista
            // 
            this.cboArtista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboArtista.FormattingEnabled = true;
            this.cboArtista.Location = new System.Drawing.Point(226, 217);
            this.cboArtista.Name = "cboArtista";
            this.cboArtista.Size = new System.Drawing.Size(157, 28);
            this.cboArtista.TabIndex = 3;
            // 
            // cboGenero
            // 
            this.cboGenero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGenero.FormattingEnabled = true;
            this.cboGenero.Location = new System.Drawing.Point(226, 267);
            this.cboGenero.Name = "cboGenero";
            this.cboGenero.Size = new System.Drawing.Size(156, 28);
            this.cboGenero.TabIndex = 4;
            // 
            // txtUrlImagenTapa
            // 
            this.txtUrlImagenTapa.Location = new System.Drawing.Point(226, 314);
            this.txtUrlImagenTapa.Name = "txtUrlImagenTapa";
            this.txtUrlImagenTapa.Size = new System.Drawing.Size(157, 26);
            this.txtUrlImagenTapa.TabIndex = 5;
            this.txtUrlImagenTapa.Leave += new System.EventHandler(this.txtUrlImagen_Leave);
            // 
            // lblUrlImagen
            // 
            this.lblUrlImagen.AutoSize = true;
            this.lblUrlImagen.Location = new System.Drawing.Point(107, 317);
            this.lblUrlImagen.Name = "lblUrlImagen";
            this.lblUrlImagen.Size = new System.Drawing.Size(91, 20);
            this.lblUrlImagen.TabIndex = 17;
            this.lblUrlImagen.Text = "Url Imagen:";
            // 
            // pictureTapa
            // 
            this.pictureTapa.Location = new System.Drawing.Point(516, 55);
            this.pictureTapa.Name = "pictureTapa";
            this.pictureTapa.Size = new System.Drawing.Size(383, 343);
            this.pictureTapa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureTapa.TabIndex = 19;
            this.pictureTapa.TabStop = false;
            // 
            // FrmAltaDiscos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(969, 435);
            this.Controls.Add(this.pictureTapa);
            this.Controls.Add(this.txtUrlImagenTapa);
            this.Controls.Add(this.lblUrlImagen);
            this.Controls.Add(this.cboGenero);
            this.Controls.Add(this.cboArtista);
            this.Controls.Add(this.lblGenero);
            this.Controls.Add(this.lblArtista);
            this.Controls.Add(this.dateTimeLanzamiento);
            this.Controls.Add(this.BtnCancelar);
            this.Controls.Add(this.BtnAceptar);
            this.Controls.Add(this.textBoxCanciones);
            this.Controls.Add(this.textBoxTitulo);
            this.Controls.Add(this.lblCantidadCanciones);
            this.Controls.Add(this.lblLanzamiento);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FrmAltaDiscos";
            this.Text = "Nuevo Disco";
            this.Load += new System.EventHandler(this.FrmAltaDiscos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureTapa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblLanzamiento;
        private System.Windows.Forms.Label lblCantidadCanciones;
        private System.Windows.Forms.TextBox textBoxTitulo;
        private System.Windows.Forms.TextBox textBoxCanciones;
        private System.Windows.Forms.Button BtnAceptar;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.DateTimePicker dateTimeLanzamiento;
        private System.Windows.Forms.Label lblArtista;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.ComboBox cboArtista;
        private System.Windows.Forms.ComboBox cboGenero;
        private System.Windows.Forms.TextBox txtUrlImagenTapa;
        private System.Windows.Forms.Label lblUrlImagen;
        private System.Windows.Forms.PictureBox pictureTapa;
    }
}