using MySql.Data.MySqlClient;
using WebAppBiblioteca.Entity;

namespace WebAppBiblioteca.Servicios
{
    public class ServicioCategoria : IServicioCategoria
    {
        private readonly ConnectionConfig _connection;
        public ServicioCategoria(ConnectionConfig connectionConfig)
        {
            _connection = connectionConfig;

        }
        private MySqlConnection GetConnection()
        {
            MySqlConnection connection = new MySqlConnection(_connection.GetConnection());
            try
            {
                connection.Open();
                Console.WriteLine("¡Conexión exitosa!");
                return connection;
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Conexión fallida: " + ex.Message);
                return null;
            }
        }
        public Categoria CrearCategoria(string nombre)
        {
            MySqlConnection connection = GetConnection();
            string query = @"INSERT INTO Categoria (nombre)
         VALUES (@nombre); SELECT LAST_INSERT_ID();";
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.AddWithValue("@nombre", nombre);
            Int64 lastInsertId = Convert.ToInt64(command.ExecuteScalar());

            connection.Close();
            Categoria categoria = new Categoria()
            {
                Id = lastInsertId,
                Nombre = nombre
            };
            return categoria;
        }

        public List<Categoria> ListarCategorias()
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "select * from categoria";
            var reader = command.ExecuteReader();
            List<Categoria> list = new List<Categoria>();
            while (reader.Read())
            {
                int id = reader.GetInt32("id");
                string name = reader.GetString("nombre");
                Categoria categoria = new Categoria()
                {
                    Id = id,
                    Nombre = name

                };
                list.Add(categoria);
            }
            reader.Close();
            connection.Close();

            return list;
        }
        public Categoria ObtenerCategoriaPorId(int id)
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();

            // Usamos parámetros para evitar inyecciones SQL
            command.CommandText = "SELECT * FROM Categoria WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);

            var reader = command.ExecuteReader();
            Categoria categoria = null; // Iniciamos en null por si no existe

            // Usamos if en lugar de while porque solo esperamos un resultado
            if (reader.Read())
            {
                categoria = new Categoria()
                {
                    Id = reader.GetInt32("id"),
                    Nombre = reader.GetString("nombre")
                };
            }

            reader.Close();
            connection.Close();

            return categoria;
        }
        public bool ModificarCategoria(int id, string nuevoNombre)
        {
            MySqlConnection connection = GetConnection();
            string query = "UPDATE Categoria SET nombre = @nombre WHERE id = @id";

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.AddWithValue("@nombre", nuevoNombre);
            command.Parameters.AddWithValue("@id", id);

            // ExecuteNonQuery devuelve el número de filas afectadas en la base de datos
            int filasAfectadas = command.ExecuteNonQuery();

            connection.Close();

            // Retorna true si se modificó al menos una fila, false si no se encontró el ID
            return filasAfectadas > 0;
        }
    }
}
