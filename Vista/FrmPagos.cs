using System;
using System.Windows.Forms;
using SistemaControlPagos.Clases;

namespace SistemaControlPagos.Vista
{
    public partial class FrmPagos : Form
    {
        Pago pago = new Pago();
        public FrmPagos()
        {
            InitializeComponent();
        }

        private void FrmPagos_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            pago.Insertar(int.Parse(txtFacturaID.Text), dtpFecha.Value, decimal.Parse(txtMonto.Text));
            MessageBox.Show("Pago agregado correctamente");
            dgvPagos.DataSource = pago.VerPorFactura(int.Parse(txtFacturaID.Text));
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPagos.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvPagos.CurrentRow.Cells["PagoID"].Value);
                pago.Eliminar(id);
                MessageBox.Show("Pago eliminado correctamente");
                dgvPagos.DataSource = pago.VerPorFactura(int.Parse(txtFacturaID.Text));
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvPagos.DataSource = pago.VerPorFactura(int.Parse(txtFacturaID.Text));
        }
    }
}

