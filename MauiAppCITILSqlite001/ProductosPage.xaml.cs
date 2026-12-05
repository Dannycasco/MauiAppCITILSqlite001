using MauiAppCITILSqlite001.Entidades;
using MauiAppCITILSqlite001.Persistencia;
using System.Globalization;

namespace MauiAppCITILSqlite001;

public partial class ProductosPage : ContentPage
{
    Productos productos;
    Persistencia.Categorias categorias;
    List<Categoria> listaCategorias;

    public ProductosPage(Producto? producto, string nombreBdd)
    {
        InitializeComponent();

        productos = new Productos(nombreBdd);
        categorias = new Persistencia.Categorias(nombreBdd);
        listaCategorias = categorias.Leer();
        pickerCategoria.ItemsSource = listaCategorias;

        if (producto != null)
        {
            // modo edicion
            txtId.Text = producto.Id.ToString();
            txtNombre.Text = producto.Nombre;
            txtDescripcion.Text = producto.Descripcion;
            txtPrecio.Text = producto.Precio.ToString(CultureInfo.InvariantCulture);
            txtStock.Text = producto.Stock.ToString();
            pickerCategoria.SelectedItem = listaCategorias.FirstOrDefault(c => c.Id == producto.CategoriaId);
        }
        else
        {
            // modo nuevo registro
            LimpiarCampos();
        }
    }

    // ================= VALIDACIONES =================

    private async Task<bool> ValidarId()
    {
        if (!int.TryParse(txtId.Text, out int id) || id <= 0)
        {
            await DisplayAlertAsync("Validación", "Ingrese un Id válido (número entero mayor a 0).", "OK");
            txtId.Focus();
            return false;
        }
        return true;
    }

    private async Task<bool> ValidarDatos()
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            await DisplayAlertAsync("Validación", "El nombre es obligatorio.", "OK");
            txtNombre.Focus();
            return false;
        }

        if (!LeerPrecio(out double precio) || precio < 0)
        {
            await DisplayAlertAsync("Validación", "Ingrese un precio válido (ejemplo: 2.50).", "OK");
            txtPrecio.Focus();
            return false;
        }

        if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
        {
            await DisplayAlertAsync("Validación", "Ingrese un stock válido (número entero, 0 o más).", "OK");
            txtStock.Focus();
            return false;
        }

        if (pickerCategoria.SelectedItem == null)
        {
            await DisplayAlertAsync("Validación", "Seleccione una categoría.", "OK");
            return false;
        }

        return true;
    }

    // Acepta precio con punto o coma (2.50 o 2,50)
    private bool LeerPrecio(out double precio)
    {
        string texto = (txtPrecio.Text ?? "").Replace(',', '.');
        return double.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out precio);
    }

    private void LimpiarCampos()
    {
        txtId.Text = "";
        txtNombre.Text = "";
        txtDescripcion.Text = "";
        txtPrecio.Text = "";
        txtStock.Text = "";
        pickerCategoria.SelectedItem = null;
    }

    // ================= BOTONES =================

    private async void cmdConsultar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!await ValidarId()) return;

            var producto = productos.LeerPorId(int.Parse(txtId.Text));
            if (producto != null)
            {
                txtNombre.Text = producto.Nombre;
                txtDescripcion.Text = producto.Descripcion;
                txtPrecio.Text = producto.Precio.ToString(CultureInfo.InvariantCulture);
                txtStock.Text = producto.Stock.ToString();
                pickerCategoria.SelectedItem = listaCategorias.FirstOrDefault(c => c.Id == producto.CategoriaId);
            }
            else
            {
                await DisplayAlertAsync("Error", "Producto no encontrado", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdInsertar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!await ValidarDatos()) return;

            LeerPrecio(out double precio);

            var nuevoProducto = productos.Crear(
                txtNombre.Text.Trim(),
                txtDescripcion.Text,
                precio,
                int.Parse(txtStock.Text),
                ((Categoria)pickerCategoria.SelectedItem).Id
            );

            txtId.Text = nuevoProducto.Id.ToString();
            await DisplayAlertAsync("Proceso Ok", "Producto insertado correctamente", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!await ValidarId()) return;
            if (!await ValidarDatos()) return;

            LeerPrecio(out double precio);

            bool actualizado = productos.Actualizar(
                int.Parse(txtId.Text),
                txtNombre.Text.Trim(),
                txtDescripcion.Text,
                precio,
                int.Parse(txtStock.Text),
                ((Categoria)pickerCategoria.SelectedItem).Id
            );

            if (actualizado)
                await DisplayAlertAsync("Proceso Ok", "Producto actualizado correctamente", "OK");
            else
                await DisplayAlertAsync("Error", "No se pudo actualizar el producto", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!await ValidarId()) return;

            bool confirmar = await DisplayAlertAsync("Confirmar",
                "¿Seguro que deseas eliminar este producto?", "Sí", "No");
            if (!confirmar) return;

            var eliminado = productos.Eliminar(int.Parse(txtId.Text));
            if (eliminado)
            {
                LimpiarCampos();
                await DisplayAlertAsync("Proceso Ok", "Producto eliminado correctamente", "OK");
            }
            else
                await DisplayAlertAsync("Error", "Producto no encontrado", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}