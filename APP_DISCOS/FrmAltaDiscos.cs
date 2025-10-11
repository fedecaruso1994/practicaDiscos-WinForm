using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using Negocio;

namespace APP_DISCOS
{
    public partial class FrmAltaDiscos : Form
    {
        public FrmAltaDiscos()
        {
            InitializeComponent();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            Disco disco = new Disco();
            DiscoNegocio negocio = new DiscoNegocio();
            
            try
            {
                disco.Titulo = textBoxTitulo.Text;
                disco.FechaLanzamiento = dateTimeLanzamiento.Value.Date;
                disco.CantidadCanciones = int.Parse(textBoxCanciones.Text);
                disco.Artista = (Artista)cboArtista.SelectedItem;
                disco.Genero = (Genero)cboGenero.SelectedItem;
                negocio.Agregar(disco);
                MessageBox.Show("El Disco se agregó correctamente.");
                this.Close();


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void FrmAltaDiscos_Load(object sender, EventArgs e)
        {
            ArtistaNegocio artistaNegocio = new ArtistaNegocio();
            GeneroNegocio generoNegocio = new GeneroNegocio();

            try
            {
                cboArtista.DataSource = artistaNegocio.listar();
                cboGenero.DataSource = generoNegocio.listar();
            }
            catch (Exception ex)
            {
               MessageBox.Show (ex.ToString());
            }
        }
    }
}
