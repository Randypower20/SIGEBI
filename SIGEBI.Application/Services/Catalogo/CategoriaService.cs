using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Application.Services.Catalogo
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<OperationResult<List<CategoriaDto>>> GetAllAsync()
        {
            var categorias = await _categoriaRepository.GetAllAsync();

            var result = categorias.Select(categoria => new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            }).ToList();

            return OperationResult<List<CategoriaDto>>.Ok(result, "Categorías obtenidas correctamente.");
        }

        public async Task<OperationResult<CategoriaDto>> GetByIdAsync(int id)
        {
            var categoria = await _categoriaRepository.GetEntityByIdAsync(id);

            if (categoria is null)
            {
                return OperationResult<CategoriaDto>.Fail("La categoría no existe.");
            }

            var result = new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };

            return OperationResult<CategoriaDto>.Ok(result, "Categoría obtenida correctamente.");
        }

        public async Task<OperationResult<CategoriaDto>> SaveAsync(CategoriaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<CategoriaDto>.Fail("El nombre de la categoría es obligatorio.");
            }

            var nombre = dto.Nombre.Trim();
            var descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();
            var errorValidacion = ValidarCampos(nombre, descripcion);

            if (errorValidacion is not null)
            {
                return OperationResult<CategoriaDto>.Fail(errorValidacion);
            }

            var exists = await _categoriaRepository.ExistsAsync(x => x.Nombre == nombre);

            if (exists)
            {
                return OperationResult<CategoriaDto>.Fail("Ya existe una categoría con ese nombre.");
            }

            var categoria = new Categoria
            {
                Nombre = nombre,
                Descripcion = descripcion
            };

            await _categoriaRepository.SaveEntityAsync(categoria);

            var result = new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };

            return OperationResult<CategoriaDto>.Ok(result, "Categoría registrada correctamente.");
        }

        public async Task<OperationResult<CategoriaDto>> UpdateAsync(CategoriaDto dto)
        {
            var categoria = await _categoriaRepository.GetEntityByIdAsync(dto.Id);

            if (categoria is null)
            {
                return OperationResult<CategoriaDto>.Fail("La categoría no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<CategoriaDto>.Fail("El nombre de la categoría es obligatorio.");
            }

            var nombre = dto.Nombre.Trim();
            var descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim();
            var errorValidacion = ValidarCampos(nombre, descripcion);

            if (errorValidacion is not null)
            {
                return OperationResult<CategoriaDto>.Fail(errorValidacion);
            }

            var exists = await _categoriaRepository.ExistsAsync(x =>
                x.Nombre == nombre &&
                x.Id != dto.Id);

            if (exists)
            {
                return OperationResult<CategoriaDto>.Fail("Ya existe otra categoría con ese nombre.");
            }

            categoria.Nombre = nombre;
            categoria.Descripcion = descripcion;

            await _categoriaRepository.UpdateEntityAsync(categoria);

            var result = new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };

            return OperationResult<CategoriaDto>.Ok(result, "Categoría actualizada correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var categoria = await _categoriaRepository.GetEntityByIdAsync(id);

            if (categoria is null)
            {
                return OperationResult.Fail("La categoría no existe.");
            }

            await _categoriaRepository.RemoveEntityAsync(categoria);

            return OperationResult.Ok("Categoría eliminada correctamente.");
        }

        private static string? ValidarCampos(string nombre, string? descripcion)
        {
            if (nombre.Length > 80)
            {
                return "El nombre de la categoría no puede tener más de 80 caracteres.";
            }

            if (descripcion?.Length > 300)
            {
                return "La descripción de la categoría no puede tener más de 300 caracteres.";
            }

            return null;
        }
    }
}
