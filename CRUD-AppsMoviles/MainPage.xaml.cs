using System.Globalization;

namespace CRUD_AppsMoviles
{
    public partial class MainPage : ContentPage
    {
        private readonly Ventas _repositorio;

        public MainPage(Ventas repositorio)
        {
            InitializeComponent();
            _repositorio = repositorio;
            CargarTabla();
        }

        private void OnSoloNumerosEnteros(object? sender, TextChangedEventArgs e)
        {
            if (sender is Entry entry && !string.IsNullOrEmpty(e.NewTextValue))
            {
                string filtrado = new string(e.NewTextValue.Where(c => char.IsDigit(c)).ToArray());
                if (filtrado != e.NewTextValue)
                    entry.Text = filtrado;
            }
        }

        private void OnSoloNumerosDecimales(object? sender, TextChangedEventArgs e)
        {
            if (sender is Entry entry && !string.IsNullOrEmpty(e.NewTextValue))
            {
                string texto = e.NewTextValue;
                string filtrado = "";
                bool puntoUsado = false;

                foreach (char c in texto)
                {
                    if (char.IsDigit(c))
                    {
                        filtrado += c;
                    }
                    else if ((c == '.' || c == ',') && !puntoUsado)
                    {
                        filtrado += '.';
                        puntoUsado = true;
                    }
                }

                if (filtrado != e.NewTextValue)
                    entry.Text = filtrado;
            }
        }

        private async void OnCrearClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                await DisplayAlertAsync("Error", "El campo 'Producto' es obligatorio.", "OK");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                await DisplayAlertAsync("Error", "La cantidad debe ser un número entero mayor a 0.", "OK");
                return;
            }

            if (!decimal.TryParse(txtPrecioUnitario.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precioUnitario) || precioUnitario <= 0)
            {
                await DisplayAlertAsync("Error", "El precio unitario debe ser un número válido mayor a 0.", "OK");
                return;
            }

            string fecha = $"{dpFecha.Date:yyyy-MM-dd}";

            try
            {
                var venta = _repositorio.Create(txtProducto.Text.Trim(), cantidad, precioUnitario, fecha);
                LimpiarCampos();
                CargarTabla();
                await DisplayAlertAsync("Éxito", $"Venta creada correctamente.\nProducto: {venta.Producto}\nTotal: {venta.Total}", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"No se pudo crear la venta: {ex.Message}", "OK");
            }
        }

        private async void OnLeerClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                await DisplayAlertAsync("Error", "Ingrese un Id para buscar la venta.", "OK");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id) || id <= 0)
            {
                await DisplayAlertAsync("Error", "El Id debe ser un número entero válido mayor a 0.", "OK");
                return;
            }

            try
            {
                var venta = _repositorio.ReadById(id);

                if (venta != null)
                {
                    txtProducto.Text = venta.Producto;
                    txtCantidad.Text = venta.Cantidad.ToString();
                    txtPrecioUnitario.Text = venta.PrecioUnitario.ToString();
                    dpFecha.Date = DateTime.Parse(venta.Fecha);

                    await DisplayAlertAsync("Encontrado", $"Venta Id {venta.Id} cargada en los campos.", "OK");
                }
                else
                {
                    await DisplayAlertAsync("No encontrado", $"No existe una venta con Id {id}.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Error al buscar: {ex.Message}", "OK");
            }
        }

        private async void OnActualizarClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                await DisplayAlertAsync("Error", "Ingrese el Id de la venta a actualizar.", "OK");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id) || id <= 0)
            {
                await DisplayAlertAsync("Error", "El Id debe ser un número entero válido mayor a 0.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                await DisplayAlertAsync("Error", "El campo 'Producto' es obligatorio.", "OK");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                await DisplayAlertAsync("Error", "La cantidad debe ser un número entero mayor a 0.", "OK");
                return;
            }

            if (!decimal.TryParse(txtPrecioUnitario.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precioUnitario) || precioUnitario <= 0)
            {
                await DisplayAlertAsync("Error", "El precio unitario debe ser un número válido mayor a 0.", "OK");
                return;
            }

            bool confirmar = await DisplayAlertAsync("Confirmar", $"¿Está seguro de actualizar la venta con Id {id}?", "Sí", "No");
            if (!confirmar) return;

            string fecha = $"{dpFecha.Date:yyyy-MM-dd}";

            try
            {
                _repositorio.Update(id, txtProducto.Text.Trim(), cantidad, precioUnitario, fecha);
                CargarTabla();
                await DisplayAlertAsync("Éxito", $"Venta con Id {id} actualizada correctamente.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"No se pudo actualizar: {ex.Message}", "OK");
            }
        }

        private async void OnBorrarClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                await DisplayAlertAsync("Error", "Ingrese el Id de la venta a eliminar.", "OK");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id) || id <= 0)
            {
                await DisplayAlertAsync("Error", "El Id debe ser un número entero válido mayor a 0.", "OK");
                return;
            }

            int idParaMensaje = id;

            bool confirmar = await DisplayAlertAsync("Advertencia",
                $"¿Está seguro de ELIMINAR la venta con Id {idParaMensaje}?\nEsta acción no se puede deshacer.",
                "Sí, eliminar", "Cancelar");
            if (!confirmar) return;

            try
            {
                _repositorio.Delete(id);
                LimpiarCampos();
                CargarTabla();
                await DisplayAlertAsync("Éxito", $"Venta con Id {idParaMensaje} eliminada correctamente.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"No se pudo eliminar: {ex.Message}", "OK");
            }
        }

        private void OnLimpiarClicked(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Text = string.Empty;
            txtProducto.Text = string.Empty;
            txtCantidad.Text = string.Empty;
            txtPrecioUnitario.Text = string.Empty;
            dpFecha.Date = DateTime.Now;
        }

        private void CargarTabla()
        {
            tablaVentas.Children.Clear();

            var ventas = _repositorio.ReadAll();

            if (ventas.Count == 0)
            {
                lblSinDatos.IsVisible = true;
                return;
            }

            lblSinDatos.IsVisible = false;

            for (int i = 0; i < ventas.Count; i++)
            {
                var venta = ventas[i];

                var fila = new Grid
                {
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = new GridLength(40) },
                        new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                        new ColumnDefinition { Width = new GridLength(50) },
                        new ColumnDefinition { Width = new GridLength(70) },
                        new ColumnDefinition { Width = new GridLength(70) },
                        new ColumnDefinition { Width = new GridLength(90) }
                    },
                    Padding = new Thickness(5, 3),
                    BackgroundColor = i % 2 == 0 ? Color.FromArgb("#2A2A2A") : Color.FromArgb("#333333")
                };

                fila.Add(new Label { Text = venta.Id.ToString(), FontSize = 12, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center }, 0);
                fila.Add(new Label { Text = venta.Producto, FontSize = 12, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center }, 1);
                fila.Add(new Label { Text = venta.Cantidad.ToString(), FontSize = 12, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center }, 2);
                fila.Add(new Label { Text = $"{venta.PrecioUnitario:F2}", FontSize = 12, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center }, 3);
                fila.Add(new Label { Text = $"{venta.Total:F2}", FontSize = 12, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center }, 4);
                fila.Add(new Label { Text = venta.Fecha, FontSize = 11, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center }, 5);

                var tapGesture = new TapGestureRecognizer();
                var v = venta;
                tapGesture.Tapped += (s, args) =>
                {
                    txtId.Text = v.Id.ToString();
                    txtProducto.Text = v.Producto;
                    txtCantidad.Text = v.Cantidad.ToString();
                    txtPrecioUnitario.Text = v.PrecioUnitario.ToString();
                    dpFecha.Date = DateTime.Parse(v.Fecha);
                };
                fila.GestureRecognizers.Add(tapGesture);

                tablaVentas.Children.Add(fila);
            }
        }
    }
}
