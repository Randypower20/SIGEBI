using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Application.Services.Catalogo
{
    public class AutorService : IAutorService
    {
        private readonly IAutorRepository _autorRepository;

        public AutorService(IAutorRepository autorRepository)
        {
            _autorRepository = autorRepository;
        }

        public async Task<OperationResult<List<AutorDto>>> GetAllAsync()
        {
            var autores = await _autorRepository.GetAllAsync();

            var result = autores.Select(autor => new AutorDto
            {
                Id = autor.Id,
                Nombre = autor.Nombre,
                Apellido = autor.Apellido
            }).ToList();

            return OperationResult<List<AutorDto>>.Ok(result, "Autores obtenidos correctamente.");
        }

        public async Task<OperationResult<AutorDto>> GetByIdAsync(int id)
        {
            var autor = await _autorRepository.GetEntityByIdAsync(id);

            if (autor is null)
            {
                return OperationResult<AutorDto>.Fail("El autor no existe.");
            }

            var result = new AutorDto
            {
                Id = autor.Id,
                Nombre = autor.Nombre,
                Apellido = autor.Apellido
            };

            return OperationResult<AutorDto>.Ok(result, "Autor obtenido correctamente.");
        }

        public async Task<OperationResult<AutorDto>> SaveAsync(AutorDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<AutorDto>.Fail("El nombre del autor es obligatorio.");
            }

            var exists = await _autorRepository.ExistsAsync(x =>
                x.Nombre == dto.Nombre &&
                x.Apellido == dto.Apellido);

            if (exists)
            {
                return OperationResult<AutorDto>.Fail("Ya existe un autor con ese nombre y apellido.");
            }

            var autor = new Autor
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido
            };

            await _autorRepository.SaveEntityAsync(autor);

            var result = new AutorDto
            {
                Id = autor.Id,
                Nombre = autor.Nombre,
                Apellido = autor.Apellido
            };

            return OperationResult<AutorDto>.Ok(result, "Autor registrado correctamente.");
        }

        public async Task<OperationResult<AutorDto>> UpdateAsync(AutorDto dto)
        {
            var autor = await _autorRepository.GetEntityByIdAsync(dto.Id);

            if (autor is null)
            {
                return OperationResult<AutorDto>.Fail("El autor no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<AutorDto>.Fail("El nombre del autor es obligatorio.");
            }

            var exists = await _autorRepository.ExistsAsync(x =>
                x.Nombre == dto.Nombre &&
                x.Apellido == dto.Apellido &&
                x.Id != dto.Id);

            if (exists)
            {
                return OperationResult<AutorDto>.Fail("Ya existe otro autor con ese nombre y apellido.");
            }

            autor.Nombre = dto.Nombre;
            autor.Apellido = dto.Apellido;

            await _autorRepository.UpdateEntityAsync(autor);

            var result = new AutorDto
            {
                Id = autor.Id,
                Nombre = autor.Nombre,
                Apellido = autor.Apellido
            };

            return OperationResult<AutorDto>.Ok(result, "Autor actualizado correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var autor = await _autorRepository.GetEntityByIdAsync(id);

            if (autor is null)
            {
                return OperationResult.Fail("El autor no existe.");
            }

            await _autorRepository.RemoveEntityAsync(autor);

            return OperationResult.Ok("Autor eliminado correctamente.");
        }
    }
}
