using Ejercicio14.HolaMundoWPF;
using System.Windows;
using System.Windows.Controls;

namespace Ejercicio14
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Articulo> articulosCache = new List<Articulo>();
        public MainWindow()
        {
            InitializeComponent();
            Db.Inicializar();
            RecargarDatos();
            cmbFiltroTalla.ItemsSource = new List<string> { "Todas", "Talla S", "Talla M", "Talla L" };
        }
        public void RecargarDatos()
        {
            articulosCache = ArticuloDb.ObtenerTodos();
            lstArticulos.ItemsSource = articulosCache;
        }

        private void Button_Click_Anadir(object sender, RoutedEventArgs e)
        {
            if (txtPass.Password != txtPass2.Password)
            {
                MessageBox.Show("Los códigos de seguridad no coinciden", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del artículo no puede estar vacío", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("La marca no puede estar vacía", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(txtStock.Text, out int stockValido) || stockValido < 0)
            {
                MessageBox.Show("Introduce un número válido para el stock", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Articulo nuevoArticulo = new Articulo
            {
                Nombre = txtNombre.Text.Trim(),
                Marca = txtMarca.Text.Trim(),
                Stock = stockValido,
                Talla = rbTallaS.IsChecked == true ? "Talla S" : rbTallaM.IsChecked == true ? "Talla M" : "Talla L",
                Descuento = (int)sliderDescuento.Value
            };

            ArticuloDb.Insertar(nuevoArticulo);
            RecargarDatos();

            MessageBox.Show($"Se ha añadido '{nuevoArticulo.Nombre}' ({nuevoArticulo.Marca}) con {nuevoArticulo.Stock} unidades.",
                            "Correcto", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Button_Click_Eliminar(object sender, RoutedEventArgs e)
        {
            if (lstArticulos.SelectedItem is Articulo articuloSeleccionado)
            {
                ArticuloDb.Eliminar(articuloSeleccionado.Id);
                RecargarDatos();
                btnEliminar.IsEnabled = false;
                MessageBox.Show($"Se ha eliminado el artículo {articuloSeleccionado.Nombre} ({articuloSeleccionado.Marca})",
                                "Correcto", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Seleccione un artículo para eliminar", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click_Limpiar(object sender, RoutedEventArgs e)
        {
            txtNombre.Clear();
            txtMarca.Clear();
            txtStock.Clear();
            txtPass.Clear();
            txtPass2.Clear();
            txtPrecio.Text = "";
            sliderDescuento.Value = 0;
            rbTallaS.IsChecked = false;
            rbTallaM.IsChecked = false;
            rbTallaL.IsChecked = false;
            chkConfirmar.IsChecked = false;
            btnAnadir.IsEnabled = false;
            btnEliminar.IsEnabled = false;
            lstArticulos.SelectedItem = null;
            cmbFiltroTalla.SelectedItem = null;
        }

        private void Talla_Checked(object sender, RoutedEventArgs e)
        {
            if (txtPrecio == null) return;
            if (rbTallaS.IsChecked == true)
            {
                txtPrecio.Text = "25 €";
            }
            else if (rbTallaM.IsChecked == true)
            {
                txtPrecio.Text = "30 €";
            }
            else if (rbTallaL.IsChecked == true)
            {
                txtPrecio.Text = "35 €";
            }
        }

        private void chkConfirmar_Checked(object sender, RoutedEventArgs e)
        {
            btnAnadir.IsEnabled = true;
        }

        private void chkConfirmar_Unchecked(object sender, RoutedEventArgs e)
        {
            btnAnadir.IsEnabled = false;
        }

        private void lstArticulos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstArticulos != null && lstArticulos.SelectedItem is Articulo articulo)
            {
                btnEliminar.IsEnabled = true;
                txtNombre.Text = articulo.Nombre;
                txtMarca.Text = articulo.Marca;
                txtStock.Text = articulo.Stock.ToString();
                sliderDescuento.Value = articulo.Descuento;

                rbTallaS.IsChecked = articulo.Talla == "Talla S";
                rbTallaM.IsChecked = articulo.Talla == "Talla M";
                rbTallaL.IsChecked = articulo.Talla == "Talla L";

            }
        }

        private void cmbFiltroTalla_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFiltroTalla != null && cmbFiltroTalla.SelectedItem is string tallaSeleccionada && tallaSeleccionada != "Todas")
            {
                lstArticulos.ItemsSource = articulosCache.Where(a => a.Talla == tallaSeleccionada).ToList();
            }
            else
            {
                lstArticulos.ItemsSource = articulosCache;
            }
        }
    }
}