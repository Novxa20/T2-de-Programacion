using System;
using System.Windows.Forms;
using G5_InventarioElectronicos.Modelos;
using G5_InventarioElectronicos.Logica;

namespace G5_InventarioElectronicos.Formularios
{
    public partial class FrmInventario : Form
    {
        private GestorInventario G5_gestor = new GestorInventario();

        public FrmInventario()
        {
            InitializeComponent();
            // Inicializar lista vacía en ListBox
            ActualizarLista();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string categoria = txtCategoria.Text.Trim();

                if (string.IsNullOrWhiteSpace(txtPrecio.Text) || string.IsNullOrWhiteSpace(txtCantidad.Text))
                    throw new ArgumentException("Precio y cantidad son obligatorios.");

                if(!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio))
                    throw new ArgumentException("Precio no válido. Use formato numérico.");

                if(!int.TryParse(txtCantidad.Text.Trim(), out int cantidad))
                    throw new ArgumentException("Cantidad no válida. Use un número entero.");

                Producto nuevo = new Producto(nombre, categoria, precio, cantidad);
                G5_gestor.AgregarProducto(nuevo);

                MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ActualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtBuscar.Text.Trim();
            var prod = G5_gestor.BuscarPorNombre(nombre);

            if (prod != null)
                MessageBox.Show(prod.ToString(), "Producto encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Producto no encontrado.", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnOrdenAsc_Click(object sender, EventArgs e)
        {
            lstProductos.DataSource = null;
            lstProductos.DataSource = G5_gestor.OrdenarPorPrecio(true);
        }

        private void btnOrdenDesc_Click(object sender, EventArgs e)
        {
            lstProductos.DataSource = null;
            lstProductos.DataSource = G5_gestor.OrdenarPorPrecio(false);
        }

        private void btnStockCategoria_Click(object sender, EventArgs e)
        {
            string categoria = txtCategoriaStock.Text.Trim();
            int total = G5_gestor.CalcularStockCategoria(categoria);
            MessageBox.Show($"Stock total en '{categoria}': {total}", "Stock por categoría", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ActualizarLista()
        {
            lstProductos.DataSource = null;
            lstProductos.DataSource = G5_gestor.ObtenerProductos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtCategoria.Text = "";
            txtPrecio.Text = "";
            txtCantidad.Text = "";
        }
    }
}
