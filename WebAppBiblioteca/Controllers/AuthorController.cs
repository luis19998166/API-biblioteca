using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using WebAppBiblioteca.Dto;
using WebAppBiblioteca.Parametros.Autor;
using WebAppBiblioteca.Parametros.Categoria;
using WebAppBiblioteca.Servicios;

namespace WebAppBiblioteca.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IServicioAutor _servicioAutor;

        public AuthorController(IServicioAutor servicioAutor) {

            _servicioAutor = servicioAutor;
        }
        [Route("[action]")]
        [HttpGet]
        public IActionResult ListarAutores() {
            Respuesta respuesta = new Respuesta();
            try
            {
                var  list  = _servicioAutor.ListarAutores();

                var autores = list.Select(a => new AutorDto
                {
                    Id = a.Id,
                    Nombre = a.Nombre,
                });

                respuesta.Value = autores;
                respuesta.isSucces = true;
            }
            catch (Exception ex) { 
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }
          
            return Ok(respuesta);
        }
        [Route("[action]")]
        [HttpPost]
        public IActionResult CrearAutor(ParamCrearAutor param) {
            Respuesta respuesta = new Respuesta();
            try
            {
                if (string.IsNullOrEmpty(param.Nombre))
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "";
                    return Ok(respuesta);
                }
                param.Nombre = param.Nombre.ToUpper();

                var autor = _servicioAutor.CrearAutor(param.Nombre);

               
                respuesta.Value = autor;
                respuesta.isSucces = true;
            }
            catch (Exception ex)
            {
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }

            return Ok(respuesta);
        }
        [Route("[action]/{id}")]
        [HttpGet]
        public IActionResult ObtenerAutorPorId(int id)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                var autor = _servicioAutor.ObtenerAutorPorId(id);

                if (autor == null)
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "No se encontró ninguna categoría con ese ID.";
                    return Ok(respuesta); // Retornamos Ok con la bandera en false para seguir tu estándar
                }

                // Mapeamos al DTO igual que hiciste en ListarCategorias
                var autorDto = new AutorDto
                {
                    Id = autor.Id,
                    Nombre = autor.Nombre
                };

                respuesta.Value = autorDto;
                respuesta.isSucces = true;
            }
            catch (Exception ex)
            {
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }

            return Ok(respuesta);
        }
        [Route("[action]/{id}")]
        [HttpPut]
        public IActionResult ModificarAutor(int id, ParamCrearAutor param)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                if (string.IsNullOrEmpty(param.Nombre))
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "El nombre de la categoría no puede estar vacío.";
                    return Ok(respuesta);
                }

                // Mantenemos tu lógica de convertir todo a mayúsculas
                param.Nombre = param.Nombre.ToUpper();

                bool modificado = _servicioAutor.ModificarAutor(id, param.Nombre);

                if (!modificado)
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "No se pudo modificar. La categoría no existe.";
                    return Ok(respuesta);
                }

                // Si fue exitoso, no necesitamos devolver la categoría entera, solo confirmar
                respuesta.isSucces = true;
                respuesta.StatusMessage = "Categoría modificada exitosamente.";
            }
            catch (Exception ex)
            {
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }

            return Ok(respuesta);
        }
    }
}
