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
        private Disco disco = null;
        public FrmAltaDiscos()
        {
            InitializeComponent();
        }
        public FrmAltaDiscos(Disco disco)
        {
            InitializeComponent();
            this.disco = disco;
            Text = "Modificar disco";
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            DiscoNegocio negocio = new DiscoNegocio();

            try
            {
                if (disco == null)
                    disco = new Disco();    

                disco.Titulo = textBoxTitulo.Text;
                disco.FechaLanzamiento = dateTimeLanzamiento.Value.Date;
                disco.CantidadCanciones = int.Parse(textBoxCanciones.Text);
                disco.Artista = (Artista)cboArtista.SelectedItem;
                disco.Genero = (Genero)cboGenero.SelectedItem;
                disco.UrlImagenTapa = txtUrlImagenTapa.Text;

                if(disco.Id != 0)
                {
                negocio.Modificar(disco);
                MessageBox.Show("El Disco se modificó correctamente.");
                }
                else 
                {
                    negocio.Agregar(disco);
                    MessageBox.Show("El Disco se agregó correctamente.");
                }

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
                cboArtista.ValueMember = "Id";
                cboArtista.DisplayMember = "Nombre";
                cboGenero.DataSource = generoNegocio.listar();
                cboGenero.ValueMember = "Id";
                cboGenero.DisplayMember = "Descripcion";

                if (disco != null)
                {
                    textBoxTitulo.Text = disco.Titulo;
                    textBoxCanciones.Text = disco.CantidadCanciones.ToString();
                    dateTimeLanzamiento.Value = (DateTime)disco.FechaLanzamiento;
                    cargarImagen(disco.UrlImagenTapa);
                    txtUrlImagenTapa.Text = disco.UrlImagenTapa;
                    cboArtista.SelectedValue = disco.Artista.Id;
                    cboGenero.SelectedValue = disco.Genero.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtUrlImagen_Leave(object sender, EventArgs e)
        {
            cargarImagen(txtUrlImagenTapa.Text);
        }


        private void cargarImagen(string imagen)
        {
            try
            {
                pictureTapa.Load(imagen);
            }
            catch (Exception ex)
            {
                pictureTapa.Load("https://img.freepik.com/vector-premium/icono-marco-fotos-foto-vacia-blanco-vector-sobre-fondo-transparente-aislado-eps-10_399089-1290.jpg");
            }
        }
    }
}
