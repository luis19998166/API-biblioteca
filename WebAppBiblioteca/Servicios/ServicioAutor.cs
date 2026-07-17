using MySql.Data.MySqlClient;
using WebAppBiblioteca.Entity;

namespace WebAppBiblioteca.Servicios
{
    public class ServicioAutor : IServicioAutor
    {
        private readonly ConnectionConfig _connection;
        public ServicioAutor(ConnectionConfig connectionConfig)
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
        public List<Autor> ListarAutores()
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command =   connection.CreateCommand();
            command.CommandText = "select * from autor";
            var  reader =  command.ExecuteReader();
            List<Autor> list = new List<Autor>();
            while (reader.Read()) {
                int id = reader.GetInt32("id");
                string name = reader.GetString("nombre");
                Autor autor = new Autor()
                {
                    Id = id,
                    Nombre = name

                };
                list.Add(autor);
            }
            reader.Close();
            connection.Close();

            return list;
        }

        public Autor CrearAutor(string nombre)
        {
            MySqlConnection connection = GetConnection();
            string query = @"INSERT INTO Autor (nombre)
         VALUES (@nombre); SELECT LAST_INSERT_ID();";
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.AddWithValue("@nombre", nombre);
            Int64 lastInsertId =  Convert.ToInt64(command.ExecuteScalar());
                
            connection.Close();
            Autor autor = new Autor()
            {
                Id = lastInsertId,
                Nombre = nombre
            };
            return autor;
        }

        public Autor ObtenerAutorPorId(int id)
        {
            MySqlConnection connection = GetConnection();
            MySqlCommand command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM Autor WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);

            var reader = command.ExecuteReader();
            Autor autor = null;

            if (reader.Read())
            {
                autor = new Autor()
                {
                    Id = reader.GetInt32("id"),
                    Nombre = reader.GetString("nombre")
                };
            }

            reader.Close();
            connection.Close();

            return autor;
        }

        public bool ModificarAutor(int id, string nuevoNombre)
        {
            MySqlConnection connection = GetConnection();
            string query = @"UPDATE Autor SET nombre = @nuevoNombre WHERE id = @id";

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.AddWithValue("@nuevoNombre", nuevoNombre);
            command.Parameters.AddWithValue("@id", id);

            int filasAfectadas = command.ExecuteNonQuery();

            connection.Close();

            return filasAfectadas > 0;
        }
    }
}
