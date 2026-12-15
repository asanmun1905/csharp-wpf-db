using System.Windows;
using System.Windows.Controls;

namespace AlquilerBicicletas;

public partial class MainWindow : Window
{
    private readonly string[] tipos = { "Por horas", "Por día", "Por semana" };

    public MainWindow()
    {
        InitializeComponent();
        Db.Inicializar();
        lstTipos.ItemsSource = tipos;
        CargarAlquileres();
        MostrarPrecio();
    }

    // ---------- Métodos auxiliares ----------

    private void CargarAlquileres()
    {
        if (lstTipos.SelectedItem is string tipo)
        {
            lstAlquileres.ItemsSource = AlquilerDb.ObtenerPorTipo(tipo);
        }
        else
        {
            lstAlquileres.ItemsSource = AlquilerDb.ObtenerTodos();
        }
    }

    private string ObtenerTipoSeleccionado()
    {
        if (rbHoras.IsChecked == true) return "Por horas";
        if (rbSemana.IsChecked == true) return "Por semana";
        return "Por día";
    }

    private string ObtenerPagoSeleccionado()
    {
        return rbTarjeta.IsChecked == true ? "Tarjeta" : "Efectivo";
    }

    private void MostrarPrecio()
    {
        if (txtPrecio == null) return;

        string tipo = ObtenerTipoSeleccionado();
        if (tipo == "Por horas")
        {
            txtPrecio.Text = "5 €";
        }
        else if (tipo == "Por día")
        {
            txtPrecio.Text = "20 €";
        }
        else
        {
            txtPrecio.Text = "90 €";
        }
    }

    // ---------- Eventos ----------

    private void Tipo_Checked(object sender, RoutedEventArgs e)
    {
        MostrarPrecio();
    }

    private void chkCondiciones_Changed(object sender, RoutedEventArgs e)
    {
        btnAnadir.IsEnabled = chkCondiciones.IsChecked == true;
    }

    private void btnAnadir_Click(object sender, RoutedEventArgs e)
    {
        if (txtPass.Password != txtPass2.Password)
        {
            MessageBox.Show("Las contraseñas no coinciden", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        if (txtNombre.Text.Length == 0)
        {
            MessageBox.Show("El nombre no puede estar vacío", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        if (txtApellidos.Text.Length == 0)
        {
            MessageBox.Show("Los apellidos no pueden estar vacíos", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        if (!int.TryParse(txtEdad.Text, out int edad) || edad <= 0)
        {
            MessageBox.Show("La edad debe ser un número válido", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        int kilometros = (int)sliderKm.Value;

        if (lstAlquileres.SelectedItem is Alquiler alquilerSeleccionado)
        {
            // Hay un alquiler seleccionado: se actualiza
            alquilerSeleccionado.Nombre = txtNombre.Text;
            alquilerSeleccionado.Apellidos = txtApellidos.Text;
            alquilerSeleccionado.Edad = edad;
            alquilerSeleccionado.Tipo = ObtenerTipoSeleccionado();
            alquilerSeleccionado.MetodoPago = ObtenerPagoSeleccionado();
            alquilerSeleccionado.Kilometros = kilometros;

            AlquilerDb.Actualizar(alquilerSeleccionado);
            CargarAlquileres();
            MessageBox.Show("Se ha actualizado el alquiler de " + alquilerSeleccionado.Nombre + " " + alquilerSeleccionado.Apellidos,
                            "Correcto", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            // No hay selección: se crea uno nuevo
            Alquiler nuevoAlquiler = new Alquiler
            {
                Nombre = txtNombre.Text,
                Apellidos = txtApellidos.Text,
                Edad = edad,
                Tipo = ObtenerTipoSeleccionado(),
                MetodoPago = ObtenerPagoSeleccionado(),
                Kilometros = kilometros
            };

            AlquilerDb.Insertar(nuevoAlquiler);
            CargarAlquileres();
            string cliente = txtNombre.Text + " " + txtApellidos.Text + ", de " + edad + " años";
            MessageBox.Show("Se ha creado el alquiler de " + cliente, "Correcto", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void btnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (lstAlquileres.SelectedItem is Alquiler alquilerSeleccionado)
        {
            AlquilerDb.Eliminar(alquilerSeleccionado.Id);
            CargarAlquileres();
            btnEliminar.IsEnabled = false;
            MessageBox.Show("Se ha eliminado el alquiler de " + alquilerSeleccionado.Nombre + " " + alquilerSeleccionado.Apellidos,
                            "Correcto", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            MessageBox.Show("Seleccione un alquiler para eliminar", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnLimpiar_Click(object sender, RoutedEventArgs e)
    {
        txtNombre.Clear();
        txtApellidos.Clear();
        txtEdad.Clear();
        txtPass.Clear();
        txtPass2.Clear();
        rbDia.IsChecked = true;
        rbEfectivo.IsChecked = true;
        sliderKm.Value = 0;
        chkCondiciones.IsChecked = false;
        btnAnadir.IsEnabled = false;
        btnEliminar.IsEnabled = false;
        lstAlquileres.SelectedItem = null;
        lstTipos.SelectedItem = null;
        MostrarPrecio();
    }

    private void lstAlquileres_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (btnEliminar == null) return;

        if (lstAlquileres.SelectedItem is Alquiler alquiler)
        {
            btnEliminar.IsEnabled = true;
            txtNombre.Text = alquiler.Nombre;
            txtApellidos.Text = alquiler.Apellidos;
            txtEdad.Text = alquiler.Edad.ToString();
            rbHoras.IsChecked = alquiler.Tipo == "Por horas";
            rbDia.IsChecked = alquiler.Tipo == "Por día";
            rbSemana.IsChecked = alquiler.Tipo == "Por semana";
            rbTarjeta.IsChecked = alquiler.MetodoPago == "Tarjeta";
            rbEfectivo.IsChecked = alquiler.MetodoPago == "Efectivo";
            sliderKm.Value = alquiler.Kilometros;
            MostrarPrecio();
        }
        else
        {
            btnEliminar.IsEnabled = false;
        }
    }

    private void lstTipos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        CargarAlquileres();
    }
}
