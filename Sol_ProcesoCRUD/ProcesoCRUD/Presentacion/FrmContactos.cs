using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProcesoCRUD.Datos;
using ProcesoCRUD.Entidades;

namespace ProcesoCRUD.Presentacion
{
    public partial class FrmContactos : Form
    {
        public FrmContactos()
        {
            InitializeComponent();
        }

        #region "Variables"
        int vCodigo_co = 0;
        int vCodigo_ca = 0;
        int nEstadoguardar = 0;
        #endregion

        #region "Metodos"
        private void LimpiarTexto()
        {
            txtNombre.Clear();
            txtNroMovil.Clear();
            txtCorreo.Clear();
        }

        private void EstadoTexto(bool vEstado)
        {
            txtNombre.Enabled = vEstado;
            txtNroMovil.Enabled = vEstado;
            txtCorreo.Enabled = vEstado;
            dtFechaNac.Enabled = vEstado;
            cbxCargo.Enabled = vEstado;
        }

        private void EstadoBotones(bool vEstado)
        {
            btnGuardar.Visible = vEstado;
            btnCancelar.Visible = vEstado;
        }

        private void EstadoBotonesPrincipales(bool vEstado)
        {
            btnNuevo.Enabled = vEstado;
            btnActualizar.Enabled = vEstado;
            btnEliminar.Enabled = vEstado;
            btnSalir.Enabled = vEstado;
        }

        private void Listado_ca()
        {
            try
            {
                D_Contactos Datos = new D_Contactos();
                cbxCargo.DataSource = Datos.Listado_ca();
                //Toma solo los datos que se quieren mostrar
                cbxCargo.ValueMember = "codigo_ca";
                //El valor que se va a guardar
                cbxCargo.DisplayMember = "descripcion_ca";
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }

        private void Formato_co()
        {
            dtListado.Columns[0].Width = 100;
            dtListado.Columns[0].HeaderText = "CÓDIGO";
            dtListado.Columns[1].Width = 130;
            dtListado.Columns[1].HeaderText = "NOMBRE";
            dtListado.Columns[2].Width = 100;
            dtListado.Columns[2].HeaderText = "TELÉFONO";
            dtListado.Columns[3].Width = 150;
            dtListado.Columns[3].HeaderText = "CORREO";
            dtListado.Columns[4].Width = 110;
            dtListado.Columns[4].HeaderText = "FECHA NAC.";
            dtListado.Columns[5].Width = 100;
            dtListado.Columns[5].HeaderText = "CARGO";
        }

        private void Listado_co(string cTexto)
        {
            try
            {
                D_Contactos Datos = new D_Contactos();
                dtListado.DataSource = Datos.Listado_co(cTexto);
                this.Formato_co();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }


        private void Seleccionar_co()
        {
            if (string.IsNullOrEmpty(Convert.ToString(dtListado.CurrentRow.Cells["codigo"].Value)))
            {
                MessageBox.Show("Seleccione un registro",
                                "Aviso del Sistema",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation);
            }
            else
            {
                vCodigo_co = Convert.ToInt32(dtListado.CurrentRow.Cells["codigo"].Value);
                txtNombre.Text = Convert.ToString(dtListado.CurrentRow.Cells["nombre"].Value);
                txtNroMovil.Text = Convert.ToString(dtListado.CurrentRow.Cells["nromovil"].Value);
                txtCorreo.Text = Convert.ToString(dtListado.CurrentRow.Cells["correo"].Value);
                dtFechaNac.Text = Convert.ToString(dtListado.CurrentRow.Cells["fechanac"].Value);
                cbxCargo.Text = Convert.ToString(dtListado.CurrentRow.Cells["cargo"].Value);
            }
        }
        #endregion


        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            nEstadoguardar = 1; // Nuevo Registro
            this.LimpiarTexto();
            this.EstadoTexto(true);
            this.EstadoBotones(true);
            this.EstadoBotonesPrincipales(false);
            txtNombre.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            nEstadoguardar = 0; // sin accion
            this.LimpiarTexto();
            this.EstadoTexto(false);
            this.EstadoBotones(false);
            this.EstadoBotonesPrincipales(true);
        }

        private void FrmContactos_Load(object sender, EventArgs e)
        {
            this.Listado_ca();
            this.Listado_co("%");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == string.Empty || cbxCargo.Text == string.Empty) //validar datos obligatorios
            {
                MessageBox.Show("Faltan datos requeridos (*)",
                                "Aviso del Sistema",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation);
            }
            else //Todo bien
            {
                string rpta = "";
                //vCodigo_co;
                vCodigo_ca = Convert.ToInt32(cbxCargo.SelectedValue);
                E_Contactos pl = new E_Contactos();
                pl.codigo_co = vCodigo_co;
                pl.nombre_co = txtNombre.Text;
                pl.nromovil_co = txtNroMovil.Text;
                pl.correo_co = txtCorreo.Text;
                pl.fechanac_co = dtFechaNac.Text;
                pl.codigo_ca = vCodigo_ca;

                D_Contactos datos = new D_Contactos();
                rpta = datos.Guardar_co(nEstadoguardar, pl);

                if (rpta.Equals("OK"))
                {
                    this.LimpiarTexto();
                    this.EstadoTexto(false);
                    this.EstadoBotones(false);
                    this.EstadoBotonesPrincipales(true);
                    this.Listado_co("%");
                    MessageBox.Show("Los datos han sido guardados correctamente",
                                    "Aviso del Sistema",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(rpta,
                                    "Aviso del Sistema",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }

        private void dtListado_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.Seleccionar_co();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            nEstadoguardar = 2; // Actualizar Registro
            this.EstadoTexto(true);
            this.EstadoBotones(true);
            this.EstadoBotonesPrincipales(false);
            txtNombre.Focus();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Listado_co(txtBuscar.Text);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dtListado.Rows.Count > 0)
            {
                string rpta = "";
                D_Contactos datos = new D_Contactos();
                vCodigo_co = Convert.ToInt32(dtListado.CurrentRow.Cells["codigo"].Value);
                rpta = datos.Eliminar_co(vCodigo_co);
                if (rpta.Equals("OK"))
                {
                    vCodigo_co = 0;
                    this.Listado_co("%");
                    MessageBox.Show("El registro ha sido eliminado",
                                    "Aviso del Sistema",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Exclamation);
                }
                else
                {
                    MessageBox.Show(rpta,
                                    "Aviso del Sistema",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }
    }
}
