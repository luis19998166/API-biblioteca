using Microsoft.Extensions.Options;

namespace WebAppBiblioteca.Servicios
{
    public class MyConnection : ConnectionConfig
    {
        public MyConnection()
        {

        }
        public MyConnection(IConfiguration configuration) {

            Console.WriteLine(configuration);
            var section = configuration.GetSection("ConnectionString");
            DefaultConnection = section["DefaultConnection"];
        }
        public string DefaultConnection {get; set;}

        public string GetConnection()
        {
            return DefaultConnection;
        }
    }
}
