using MauiAppCITILSqlite001.Entidades;

namespace MauiAppCITILSqlite001;

public partial class CategoriasPage : ContentPage
{
    private string nombreBdd = "inventario.db";
    private Persistencia.Categorias categorias;
    private Persistencia.Productos productos;

    public CategoriasPage()
    {
        InitializeComponent();
        categorias = new Persistencia.Categorias(nombreBdd);
        productos = new Persistencia.Productos(nombreBdd);
    }

    private void cmdInsertar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var nuevaCategoria = categorias.Crear(txtNombre.Text, txtDescripcion.Text);
            txtId.Text = nuevaCategoria.Id.ToString();
            DisplayAlertAsync("Proceso Ok", "Categoria insertada correctamente", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void cmdActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var actualziado = categorias.Actualizar(
                int.Parse(txtId.Text),
                txtNombre.Text,
                txtDescripcion.Text
            );
            if (actualziado)
                DisplayAlertAsync("Proceso Ok", "Categoria actualizada correctamente", "OK");
            else
                DisplayAlertAsync("Error", "Categoria no encontrada", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var borrado = categorias.Eliminar(int.Parse(txtId.Text));
            if (borrado)
            {
                txtId.Text = "";
                txtNombre.Text = "";
                txtDescripcion.Text = "";
                lstProductos.ItemsSource = null;
                DisplayAlertAsync("Proceso Ok", "Categoria eliminada correctamente", "OK");
            }
            else
                DisplayAlertAsync("Error", "Categoria no encontrada", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void cmdConsultar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var categoria = categorias.LeerPorId(int.Parse(txtId.Text));
            if (categoria == null)
            {
                lstProductos.ItemsSource = null;
                DisplayAlertAsync("Error", "Categoria no encontrada", "OK");
                return;
            }
            else
            {
                txtNombre.Text = categoria.Nombre;
                txtDescripcion.Text = categoria.Descripcion;
                var listaProductos = productos.LeerPorCategoria(categoria.Id);
                lstProductos.ItemsSource = listaProductos;
            }
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void lstProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var productoSeleccionado = (Producto)e.CurrentSelection.FirstOrDefault();
        var paginaProducto = new ProductosPage(productoSeleccionado, nombreBdd);
        Navigation.PushAsync(paginaProducto);
    }

    private void cmdNuevoProducto_Clicked(object sender, EventArgs e)
    {
        var paginaProducto = new ProductosPage(null, nombreBdd);
        Navigation.PushAsync(paginaProducto);
    }
}