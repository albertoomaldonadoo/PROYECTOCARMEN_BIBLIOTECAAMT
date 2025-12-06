using ProyectoBiblioteca_AMT.BaseDeDatos;
using ProyectoBiblioteca_AMT.Modelos;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System;

namespace ProyectoBiblioteca_AMT
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
    private BaseDeDatosHelper db;
    private Libro? libroSeleccionado;

    public MainWindow()
    {
        InitializeComponent();
        db = new BaseDeDatosHelper();
        CargarGeneros();
    }

    // Cargar lista de géneros
    private void CargarGeneros()
    {
        lbGeneros.ItemsSource = null;
        lbGeneros.ItemsSource = db.ObtenerGeneros();

        cboGenero.ItemsSource = null;
        cboGenero.ItemsSource = db.ObtenerGeneros();
    }

        // Cuando se selecciona un género
    private void lbGeneros_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lbGeneros.SelectedItem != null)
        {
            Genero generoSeleccionado = (Genero)lbGeneros.SelectedItem;
            lbLibros.ItemsSource = db.ObtenerLibrosPorGenero(generoSeleccionado.Id);
            LimpiarCampos();
        }
    }

    // Cuando se selecciona un libro
    private void lbLibros_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lbLibros.SelectedItem != null)
        {
            libroSeleccionado = (Libro)lbLibros.SelectedItem;

            txtTitulo.Text = libroSeleccionado.Titulo;
            txtAutor.Text = libroSeleccionado.Autor;
            txtAnio.Text = libroSeleccionado.Anio.ToString();
            cboEstado.Text = libroSeleccionado.Estado;
            cboGenero.SelectedValue = libroSeleccionado.GeneroId;
        }
    }

    // Botón: Nuevo Género
    // Botón: Añadir nuevo género
    // Botón: Añadir nuevo género mediante ventana personalizada
    private void btnNuevoGenero_Click(object sender, RoutedEventArgs e)
    {
        // Crear ventana de diálogo personalizada
        var ventana = new Window
        {
            Title = "Nuevo Género",
            Width = 350,
            Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ResizeMode = ResizeMode.NoResize
        };

        var stack = new StackPanel { Margin = new Thickness(20) };

        var label = new TextBlock
        {
            Text = "Nombre del nuevo género:",
            FontSize = 14,
            Margin = new Thickness(0, 0, 0, 10)
        };

        var textBox = new TextBox
        {
            Height = 30,
            FontSize = 13,
            VerticalContentAlignment = VerticalAlignment.Center,
            Padding = new Thickness(5),
            Margin = new Thickness(0, 0, 0, 15)
        };

        var btnAceptar = new Button
        {
            Content = "✅ Aceptar",
            Height = 35,
            FontSize = 13,
            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#27AE60")),
            Foreground = Brushes.White,
            Cursor = Cursors.Hand
        };

        btnAceptar.Click += (s, ev) =>
        {
            if (!string.IsNullOrWhiteSpace(textBox.Text))
            {
                ventana.DialogResult = true;
            }
            else
            {
                MessageBox.Show("❌ El nombre no puede estar vacío", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        };

        // Permitir Enter para aceptar
        textBox.KeyDown += (s, ev) =>
        {
            if (ev.Key == Key.Enter)
            {
                btnAceptar.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
        };

        stack.Children.Add(label);
        stack.Children.Add(textBox);
        stack.Children.Add(btnAceptar);
        ventana.Content = stack;

        // Enfocar el TextBox automáticamente
        ventana.Loaded += (s, ev) => textBox.Focus();

        if (ventana.ShowDialog() == true)
        {
            string nombre = textBox.Text.Trim();

            db.InsertarGenero(nombre);
            MessageBox.Show("✅ Género añadido correctamente", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);
            CargarGeneros();
        }
    }

    // Botón: Editar el género seleccionado
    private void btnEditarGenero_Click(object sender, RoutedEventArgs e)
    {
        if (lbGeneros.SelectedItem == null)
        {
            MessageBox.Show("❌ Selecciona un género primero", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Genero generoSeleccionado = (Genero)lbGeneros.SelectedItem;

        // Crear ventana de diálogo personalizada
        var ventana = new Window
        {
            Title = "Editar Género",
            Width = 350,
            Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ResizeMode = ResizeMode.NoResize
        };

        var stack = new StackPanel { Margin = new Thickness(20) };

        var label = new TextBlock
        {
            Text = "Nuevo nombre del género:",
            FontSize = 14,
            Margin = new Thickness(0, 0, 0, 10)
        };

        var textBox = new TextBox
        {
            Height = 30,
            FontSize = 13,
            Text = generoSeleccionado.Nombre, // Pre-rellenar con el nombre actual
            VerticalContentAlignment = VerticalAlignment.Center,
            Padding = new Thickness(5),
            Margin = new Thickness(0, 0, 0, 15)
        };

        var btnAceptar = new Button
        {
            Content = "💾 Guardar",
            Height = 35,
            FontSize = 13,
            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3498DB")),
            Foreground = Brushes.White,
            Cursor = Cursors.Hand
        };

        btnAceptar.Click += (s, ev) =>
        {
            if (!string.IsNullOrWhiteSpace(textBox.Text))
            {
                ventana.DialogResult = true;
            }
            else
            {
                MessageBox.Show("❌ El nombre no puede estar vacío", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        };

        // Permitir Enter para aceptar
        textBox.KeyDown += (s, ev) =>
        {
            if (ev.Key == Key.Enter)
            {
                btnAceptar.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
        };

        stack.Children.Add(label);
        stack.Children.Add(textBox);
        stack.Children.Add(btnAceptar);
        ventana.Content = stack;

        // Enfocar el TextBox y seleccionar todo el texto
        ventana.Loaded += (s, ev) =>
        {
            textBox.Focus();
            textBox.SelectAll();
        };

        if (ventana.ShowDialog() == true)
        {
            string nuevoNombre = textBox.Text.Trim();

            db.ActualizarGenero(generoSeleccionado.Id, nuevoNombre);
            MessageBox.Show("✅ Género actualizado correctamente", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);
            CargarGeneros();
        }
    }

        // Botón: Eliminar Género
        private void btnEliminarGenero_Click(object sender, RoutedEventArgs e)
    {
        if (lbGeneros.SelectedItem != null)
        {
            Genero generoSeleccionado = (Genero)lbGeneros.SelectedItem;

            var resultado = MessageBox.Show(
                $"¿Estás seguro de eliminar el género '{generoSeleccionado.Nombre}'?\n\n" +
                "⚠️ ADVERTENCIA: Se eliminarán también todos los libros de este género.",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                // Primero eliminar todos los libros de ese género
                using (System.Data.SQLite.SQLiteConnection conn = new System.Data.SQLite.SQLiteConnection("Data Source=biblioteca.db;Version=3;"))
                {
                    conn.Open();
                    string query = "DELETE FROM Libros WHERE GeneroId = @generoId";
                    using (System.Data.SQLite.SQLiteCommand cmd = new System.Data.SQLite.SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@generoId", generoSeleccionado.Id);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Después eliminar el género
                db.EliminarGenero(generoSeleccionado.Id);

                MessageBox.Show("✅ Género y sus libros eliminados correctamente", "Éxito",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                CargarGeneros();
                lbLibros.ItemsSource = null;
                LimpiarCampos();
            }
        }
        else
        {
            MessageBox.Show("❌ Selecciona un género primero", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }


    // Botón: Nuevo Libro
    private void btnNuevoLibro_Click(object sender, RoutedEventArgs e)
        {
            libroSeleccionado = null;
            LimpiarCampos();
        }

    // Botón: Guardar Libro
    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        // Validaciones
        if (string.IsNullOrWhiteSpace(txtTitulo.Text))
        {
            MessageBox.Show("❌ El título es obligatorio", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtAutor.Text))
        {
            MessageBox.Show("❌ El autor es obligatorio", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(txtAnio.Text, out int anio))
        {
            MessageBox.Show("❌ El año debe ser un número", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (cboGenero.SelectedValue == null)
        {
            MessageBox.Show("❌ Debes seleccionar un género", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string titulo = txtTitulo.Text;
        string autor = txtAutor.Text;
        string estado = cboEstado.Text;
        int generoId = (int)cboGenero.SelectedValue;

        if (libroSeleccionado == null)
        {
            // Insertar nuevo
            db.InsertarLibro(titulo, autor, anio, estado, generoId);
            MessageBox.Show("✅ Libro añadido correctamente", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            // Actualizar existente
            db.ActualizarLibro(libroSeleccionado.Id, titulo, autor, anio, estado, generoId);
            MessageBox.Show("✅ Libro actualizado correctamente", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Refrescar lista
        if (lbGeneros.SelectedItem != null)
        {
            Genero generoSeleccionado = (Genero)lbGeneros.SelectedItem;
            lbLibros.ItemsSource = db.ObtenerLibrosPorGenero(generoSeleccionado.Id);
        }

        LimpiarCampos();
    }

    // Botón: Eliminar Libro
    private void btnEliminar_Click(object sender, RoutedEventArgs e)
    {
        if (libroSeleccionado != null)
        {
            var resultado = MessageBox.Show(
                $"¿Estás seguro de eliminar '{libroSeleccionado.Titulo}'?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                db.EliminarLibro(libroSeleccionado.Id);
                MessageBox.Show("✅ Libro eliminado correctamente", "Éxito",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Refrescar lista
                if (lbGeneros.SelectedItem != null)
                {
                    Genero generoSeleccionado = (Genero)lbGeneros.SelectedItem;
                    lbLibros.ItemsSource = db.ObtenerLibrosPorGenero(generoSeleccionado.Id);
                }

                LimpiarCampos();
            }
        }
        else
        {
            MessageBox.Show("❌ No hay ningún libro seleccionado", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    // Botón: Buscar
    private void btnBuscar_Click(object sender, RoutedEventArgs e)
    {
        string textoBusqueda = txtBuscar.Text;

        if (!string.IsNullOrWhiteSpace(textoBusqueda))
        {
            lbLibros.ItemsSource = db.BuscarLibros(textoBusqueda);
        }
        else
        {
            MessageBox.Show("❌ Escribe algo para buscar", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    // Limpiar campos de edición
    private void LimpiarCampos()
    {
        libroSeleccionado = null;
        txtTitulo.Clear();
        txtAutor.Clear();
        txtAnio.Clear();
        cboEstado.SelectedIndex = 0;
        cboGenero.SelectedIndex = -1;
    }
}
}