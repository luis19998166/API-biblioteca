using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using WebAppBiblioteca.Dto;
using WebAppBiblioteca.Parametros.Categoria;
using WebAppBiblioteca.Servicios;


namespace WebAppBiblioteca.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly IServicioCategoria _servicioCategoria;

        public CategoriaController(IServicioCategoria servicioCategoria)
        {

            _servicioCategoria = servicioCategoria;
        }
        [Route("[action]")]
        [HttpGet]
        public IActionResult ListarCategorias()
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                var list = _servicioCategoria.ListarCategorias();

                var categorias = list.Select(a => new CategoriaDto
                {
                    Id = a.Id,
                    Nombre = a.Nombre,
                });

                respuesta.Value = categorias;
                respuesta.isSucces = true;
            }
            catch (Exception ex)
            {
                respuesta.isSucces = false;
                respuesta.StatusMessage = ex.Message;
            }

            return Ok(respuesta);
        }
        [Route("[action]")]
        [HttpPost]
        public IActionResult CrearCategoria(ParamCrearCategoria param)
        {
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

                var categoria = _servicioCategoria.CrearCategoria(param.Nombre);


                respuesta.Value = categoria;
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
        public IActionResult ObtenerCategoriaPorId(int id)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                var categoria = _servicioCategoria.ObtenerCategoriaPorId(id);

                if (categoria == null)
                {
                    respuesta.isSucces = false;
                    respuesta.StatusMessage = "No se encontró ninguna categoría con ese ID.";
                    return Ok(respuesta); // Retornamos Ok con la bandera en false para seguir tu estándar
                }

                // Mapeamos al DTO igual que hiciste en ListarCategorias
                var categoriaDto = new CategoriaDto
                {
                    Id = categoria.Id,
                    Nombre = categoria.Nombre
                };

                respuesta.Value = categoriaDto;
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
        public IActionResult ModificarCategoria(int id, ParamCrearCategoria param)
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

                bool modificado = _servicioCategoria.ModificarCategoria(id, param.Nombre);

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