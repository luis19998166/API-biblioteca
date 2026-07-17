
using System.Linq;
using WebAppBiblioteca.Servicios;

namespace WebAppBiblioteca
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            
            var  section = builder.Configuration.GetSection("ConnectionString");

            string cadena = section["DefaultConnection"];
            MyConnection connection = new MyConnection
            {
                DefaultConnection = cadena
            };

            builder.Services.AddControllers();
            builder.Services.AddScoped<ConnectionConfig,MyConnection>();
            builder.Services.AddScoped<IServicioAutor, ServicioAutor>();
            builder.Services.AddScoped<IServicioCategoria, ServicioCategoria>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
          
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
