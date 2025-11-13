using System;
using SistemaControlPagos.Clases;
using System.Windows.Forms;

namespace SistemaControlPagos.Vista
{
    public partial class FrmFacturas : Form
    {
        Factura factura = new Factura();
        public FrmFacturas()
        {
            InitializeComponent();
        }

        private void FrmFacturas_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            factura.Insertar(int.Parse(txtClienteID.Text), dtpFecha.Value, decimal.Parse(txtMonto.Text));
            MessageBox.Show("Factura agregada correctamente");
            dgvFacturas.DataSource = factura.VerPorCliente(int.Parse(txtClienteID.Text));
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvFacturas.DataSource = factura.VerPorCliente(int.Parse(txtClienteID.Text));
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvFacturas.CurrentRow.Cells["FacturaID"].Value);
                factura.Eliminar(id);
                MessageBox.Show("Factura eliminada correctamente");
                dgvFacturas.DataSource = factura.VerPorCliente(int.Parse(txtClienteID.Text));
            }
        }
    }
}
