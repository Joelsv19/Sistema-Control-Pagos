using System;
using System.Windows.Forms;
using SistemaControlPagos.Clases;

namespace SistemaControlPagos.Vista
{
    public partial class FrmClientes : Form
    {
        Cliente cliente = new Cliente();
        public FrmClientes()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            cliente.Insertar(txtNombre.Text, txtEmail.Text);
            MessageBox.Show("Cliente agregado correctamente");
            dgvClientes.DataSource = cliente.Ver();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvClientes.DataSource = cliente.Ver();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["ClienteID"].Value);
                cliente.Eliminar(id);
                MessageBox.Show("Cliente eliminado correctamente");
                dgvClientes.DataSource = cliente.Ver();
            }
        }
    }
}
