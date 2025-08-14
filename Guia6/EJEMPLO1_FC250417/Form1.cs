namespace EJEMPLO1_FC250417
{
    public partial class frmProducto : Form
    {
        private List<Producto> listaProductos = new List<Producto>();

        public frmProducto()
        {
            InitializeComponent();
        }


        private void frmProducto_Load(object sender, EventArgs e)
        {

        }

        private void actualizarGrid()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = listaProductos;
        }

        private void limpiarFormulario()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtRutaImagen.Clear();
            pbImagen.Image = null;
        }

        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ventanaimagen = new OpenFileDialog();

            ventanaimagen.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.gif";
            if (ventanaimagen.ShowDialog() == DialogResult.OK)
            {
                txtRutaImagen.Text = ventanaimagen.FileName;
                pbImagen.Image = Image.FromFile(ventanaimagen.FileName);


            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Por favor complete los datos del producto");
                return;
            }

            Producto productonuevo = new Producto()
            {
                Nombre = txtNombre.Text,
                Precio = decimal.Parse(txtPrecio.Text),
                ImagenRuta = txtRutaImagen.Text
            }; /*define qué datos tendrá el objeto productonuevo*/
            listaProductos.Add(productonuevo);
            actualizarGrid();
            limpiarFormulario();
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProductos.CurrentRow != null && dgvProductos.CurrentRow.DataBoundItem != null)
            {
                Producto seleccionado = (Producto)dgvProductos.CurrentRow.DataBoundItem;
                if (!string.IsNullOrEmpty(seleccionado.ImagenRuta) &&
               File.Exists(seleccionado.ImagenRuta))
                {
                    pbImagen.Image = Image.FromFile(seleccionado.ImagenRuta);
                }
                else
                {
                    pbImagen.Image = null;
                }
            }

        }
    }
}