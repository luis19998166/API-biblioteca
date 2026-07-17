namespace WebAppBiblioteca.Servicios
{
    using Entity;
    public interface IServicioAutor
    {
        public List<Autor> ListarAutores();
        public Autor CrearAutor(String nombre);
        Autor ObtenerAutorPorId(int id);
        bool ModificarAutor(int id, string nuevoNombre);
    }
}
