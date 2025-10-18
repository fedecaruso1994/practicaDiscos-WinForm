using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using Negocio;

namespace APP_DISCOS
{
    public partial class frmDiscos : Form
    {
        private List<Disco> listaDiscos;
        public frmDiscos()
        {
            InitializeComponent();
        }

        private void frmDiscos_Load(object sender, EventArgs e)
        {
            cargar();
        }

        private void cargar() {
            DiscoNegocio discoNegocio = new DiscoNegocio();
            try
            {
                listaDiscos = discoNegocio.Listar();
                dataGridDiscos.DataSource = listaDiscos;
                dataGridDiscos.Columns["UrlImagenTapa"].Visible = false;
                dataGridDiscos.Columns["Id"].Visible = false;
                cargarImagen(listaDiscos[0].UrlImagenTapa);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }


        private void dataGridDiscos_SelectionChanged(object sender, EventArgs e)
        {
            
            Disco seleccionado = (Disco)dataGridDiscos.CurrentRow.DataBoundItem; //Capturo el objeto de la fila seleccionada (current row) y lo casteo a un Disco 
            cargarImagen(seleccionado.UrlImagenTapa);
        }

        private void cargarImagen(string imagen)
        {
            try
            {
                pictureTapa.Load(imagen);
            }
            catch (Exception ex) {
                pictureTapa.Load("https://img.freepik.com/vector-premium/icono-marco-fotos-foto-vacia-blanco-vector-sobre-fondo-transparente-aislado-eps-10_399089-1290.jpg");
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            FrmAltaDiscos frmAltaDiscos = new FrmAltaDiscos();
            frmAltaDiscos.ShowDialog();
            cargar();

        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            Disco seleccionado = (Disco)dataGridDiscos.CurrentRow.DataBoundItem;

            FrmAltaDiscos frmModificar = new FrmAltaDiscos(seleccionado);
            frmModificar.ShowDialog();
            cargar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {   
            DiscoNegocio discoNegocio = new DiscoNegocio();
            try
            {
                DialogResult confirmacion = MessageBox.Show("¿Confirmar eliminación?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if(confirmacion == DialogResult.Yes) { 
                    Disco seleccionado = (Disco)dataGridDiscos.CurrentRow.DataBoundItem;
                    discoNegocio.Eliminar(seleccionado.Id);
                    cargar();
                }

          
            }
            catch (Exception ex )
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
