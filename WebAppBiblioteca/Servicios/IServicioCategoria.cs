using WebAppBiblioteca.Entity;

namespace WebAppBiblioteca.Servicios
{
    using Entity;
    public interface IServicioCategoria
    {
        public List<Categoria> ListarCategorias();
        public Categoria CrearCategoria(String nombre);
        Categoria ObtenerCategoriaPorId(int id);
        bool ModificarCategoria(int id, string nuevoNombre);
    }
}
