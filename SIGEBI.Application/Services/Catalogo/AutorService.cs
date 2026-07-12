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
                Apellido = autor.Apellido,
                CorreoElectronico = autor.CorreoElectronico,
                Especialidad = autor.Especialidad
            }).ToList();

            return OperationResult<List<AutorDto>>.Ok(result, "Autores obtenidos correctamente.");
        }

        public async Task<OperationResult<AutorDto>> GetByIdAsync(int id)
        {
            var autor = await _autorRepository.GetEntityByIdAsync(id);

            if (autor == null)
            {
                return OperationResult<AutorDto>.Fail("El autor no existe.");
            }
            

            var result = new AutorDto
            {
                Id = autor.Id,
                Nombre = autor.Nombre,
                Apellido = autor.Apellido,
                CorreoElectronico = autor.CorreoElectronico,
                Especialidad = autor.Especialidad
            };

            return OperationResult<AutorDto>.Ok(result, "Autor obtenido correctamente.");
        }

        public async Task<OperationResult<AutorDto>> SaveAsync(AutorDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<AutorDto>.Fail("El nombre del autor es obligatorio.");
            }

            dto.Nombre = dto.Nombre.Trim();
            dto.Apellido = string.IsNullOrWhiteSpace(dto.Apellido) ? null : dto.Apellido.Trim();
            dto.CorreoElectronico = string.IsNullOrWhiteSpace(dto.CorreoElectronico) ? null : dto.CorreoElectronico.Trim().ToLowerInvariant();
            dto.Especialidad = string.IsNullOrWhiteSpace(dto.Especialidad) ? null : dto.Especialidad.Trim();

            if (dto.Nombre.Length > 50)
            {
                return OperationResult<AutorDto>.Fail("El nombre del autor no puede tener más de 50 caracteres.");
            }
            if (dto.Nombre.Any(Char.IsDigit))
            {
                return OperationResult<AutorDto>.Fail("El nombre del Autor no puede contener Numeros");

            }
            if (!string.IsNullOrWhiteSpace(dto.Apellido) && dto.Apellido.Length > 50)
            {
                return OperationResult<AutorDto>.Fail("El apellido del Autor no puede tener mas de 50 caracteres");
            }
            if (!string.IsNullOrWhiteSpace(dto.Apellido) && dto.Apellido.Any(char.IsDigit))
            {
                return OperationResult<AutorDto>.Fail("El apellido del autor no puede contener números.");
            }
            if (!string.IsNullOrWhiteSpace(dto.CorreoElectronico) &&
                (!dto.CorreoElectronico.Contains('@') || !dto.CorreoElectronico.Contains('.')))
            {
                return OperationResult<AutorDto>.Fail("El correo electrónico del autor no tiene un formato válido.");
            }
            if (!string.IsNullOrWhiteSpace(dto.CorreoElectronico) && dto.CorreoElectronico.Length > 100)
            {
                return OperationResult<AutorDto>.Fail("El correo electrónico del autor no puede tener más de 100 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(dto.Especialidad) && dto.Especialidad.Length > 80)
            {
                return OperationResult<AutorDto>.Fail("La especialidad del autor no puede tener más de 80 caracteres.");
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
                Apellido = dto.Apellido,
                CorreoElectronico = dto.CorreoElectronico,
                Especialidad = dto.Especialidad
            };

            await _autorRepository.SaveEntityAsync(autor);

            var result = new AutorDto
            {
                Id = autor.Id,
                Nombre = autor.Nombre,
                Apellido = autor.Apellido,
                CorreoElectronico = autor.CorreoElectronico,
                Especialidad = autor.Especialidad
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

            dto.Nombre = dto.Nombre.Trim();
            dto.Apellido = string.IsNullOrWhiteSpace(dto.Apellido) ? null : dto.Apellido.Trim();
            dto.CorreoElectronico = string.IsNullOrWhiteSpace(dto.CorreoElectronico) ? null : dto.CorreoElectronico.Trim().ToLowerInvariant();
            dto.Especialidad = string.IsNullOrWhiteSpace(dto.Especialidad) ? null : dto.Especialidad.Trim();

            if (dto.Nombre.Length > 50)
            {
                return OperationResult<AutorDto>.Fail("El nombre del autor no puede tener más de 50 caracteres.");
            }
            if (dto.Nombre.Any(Char.IsDigit))
            {
                return OperationResult<AutorDto>.Fail("El nombre del Autor no puede contener Numeros");
            }
            if (!string.IsNullOrWhiteSpace(dto.Apellido) && dto.Apellido.Length > 50)
            {
                return OperationResult<AutorDto>.Fail("El apellido del Autor no puede tener mas de 50 caracteres");
            }
            if (!string.IsNullOrWhiteSpace(dto.Apellido) && dto.Apellido.Any(char.IsDigit))
            {
                return OperationResult<AutorDto>.Fail("El apellido del autor no puede contener números.");
            }
            if (!string.IsNullOrWhiteSpace(dto.CorreoElectronico) &&
                (!dto.CorreoElectronico.Contains('@') || !dto.CorreoElectronico.Contains('.')))
            {
                return OperationResult<AutorDto>.Fail("El correo electrónico del autor no tiene un formato válido.");
            }
            if (!string.IsNullOrWhiteSpace(dto.CorreoElectronico) && dto.CorreoElectronico.Length > 100)
            {
                return OperationResult<AutorDto>.Fail("El correo electrónico del autor no puede tener más de 100 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(dto.Especialidad) && dto.Especialidad.Length > 80)
            {
                return OperationResult<AutorDto>.Fail("La especialidad del autor no puede tener más de 80 caracteres.");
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
            autor.CorreoElectronico = dto.CorreoElectronico;
            autor.Especialidad = dto.Especialidad;

            await _autorRepository.UpdateEntityAsync(autor);

            var result = new AutorDto
            {
                Id = autor.Id,
                Nombre = autor.Nombre,
                Apellido = autor.Apellido,
                CorreoElectronico = autor.CorreoElectronico,
                Especialidad = autor.Especialidad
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
